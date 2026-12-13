namespace LowTide.Core.Kernel;

/// <summary>
/// Owns system-module startup and shutdown order.
/// A kernel instance is single-use: modules are registered before initialization,
/// initialized once, and then shut down once.
/// </summary>
public sealed class GameKernel
{
    private readonly object _gate = new();
    private readonly IKernelContext _context;
    private readonly List<ISystemModule> _modules = [];
    private readonly List<ISystemModule> _initializedModules = [];
    private int _state = (int)GameKernelState.Created;

    public GameKernel(IKernelContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public GameKernelState State => (GameKernelState)Volatile.Read(ref _state);

    /// <summary>Registers a module before initialization.</summary>
    public void RegisterModule(ISystemModule module)
    {
        ArgumentNullException.ThrowIfNull(module);

        lock (_gate)
        {
            if (State != GameKernelState.Created)
            {
                throw new InvalidOperationException("Modules can only be registered before kernel initialization.");
            }

            if (_modules.Any(existing => ReferenceEquals(existing, module)))
            {
                throw new ArgumentException("The same module instance cannot be registered more than once.", nameof(module));
            }

            _modules.Add(module);
        }
    }

    /// <summary>
    /// Initializes modules in ascending LoadOrder. If a module fails, the failing
    /// module and all previously initialized modules are shut down in reverse order.
    /// </summary>
    public async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        List<ISystemModule> orderedModules;

        lock (_gate)
        {
            if (State != GameKernelState.Created)
            {
                throw new InvalidOperationException($"Cannot initialize a kernel in state {State}.");
            }

            Volatile.Write(ref _state, (int)GameKernelState.Initializing);
            orderedModules = _modules.OrderBy(module => module.LoadOrder).ToList();
        }

        var initialized = new List<ISystemModule>();
        ISystemModule? currentlyInitializing = null;

        try
        {
            foreach (var module in orderedModules)
            {
                cancellationToken.ThrowIfCancellationRequested();
                currentlyInitializing = module;
                await module.InitializeAsync(_context, cancellationToken).ConfigureAwait(false);
                initialized.Add(module);
                currentlyInitializing = null;
            }

            lock (_gate)
            {
                _initializedModules.Clear();
                _initializedModules.AddRange(initialized);
                Volatile.Write(ref _state, (int)GameKernelState.Initialized);
            }
        }
        catch (Exception initializationError)
        {
            Volatile.Write(ref _state, (int)GameKernelState.Faulted);
            var cleanupErrors = new List<Exception>();

            if (currentlyInitializing is not null)
            {
                await TryShutdownAndDetachAsync(currentlyInitializing, cleanupErrors).ConfigureAwait(false);
            }

            for (var index = initialized.Count - 1; index >= 0; index--)
            {
                await TryShutdownAndDetachAsync(initialized[index], cleanupErrors).ConfigureAwait(false);
            }

            if (cleanupErrors.Count > 0)
            {
                cleanupErrors.Insert(0, initializationError);
                throw new AggregateException(
                    "Kernel initialization failed and one or more modules also failed during rollback.",
                    cleanupErrors);
            }

            throw;
        }
    }

    /// <summary>Shuts down initialized modules in reverse order and detaches their event subscriptions.</summary>
    public async ValueTask ShutdownAsync(CancellationToken cancellationToken = default)
    {
        List<ISystemModule> modulesToStop;

        lock (_gate)
        {
            switch (State)
            {
                case GameKernelState.Created:
                case GameKernelState.Faulted:
                    Volatile.Write(ref _state, (int)GameKernelState.Stopped);
                    return;

                case GameKernelState.Stopped:
                    return;

                case GameKernelState.Initialized:
                    Volatile.Write(ref _state, (int)GameKernelState.Stopping);
                    modulesToStop = _initializedModules.AsEnumerable().Reverse().ToList();
                    break;

                default:
                    throw new InvalidOperationException($"Cannot shut down a kernel in state {State}.");
            }
        }

        var shutdownErrors = new List<Exception>();
        foreach (var module in modulesToStop)
        {
            await TryShutdownAndDetachAsync(module, shutdownErrors, cancellationToken).ConfigureAwait(false);
        }

        lock (_gate)
        {
            _initializedModules.Clear();
            Volatile.Write(ref _state, (int)GameKernelState.Stopped);
        }

        if (shutdownErrors.Count > 0)
        {
            throw new AggregateException("One or more modules failed during kernel shutdown.", shutdownErrors);
        }
    }

    private async ValueTask TryShutdownAndDetachAsync(
        ISystemModule module,
        ICollection<Exception> errors,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await module.ShutdownAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception error)
        {
            errors.Add(error);
        }
        finally
        {
            _context.EventBus.UnsubscribeOwner(module);
        }
    }
}
