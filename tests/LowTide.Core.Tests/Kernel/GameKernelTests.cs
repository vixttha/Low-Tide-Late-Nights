using LowTide.Core.Events;
using LowTide.Core.Kernel;
using LowTide.Core.Randomness;
using Xunit;

namespace LowTide.Core.Tests.Kernel;

public sealed class GameKernelTests
{
    [Fact]
    public async Task InitializesAscendingAndShutsDownInReverseOrder()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var calls = new List<string>();
        var kernel = CreateKernel();

        kernel.RegisterModule(new RecordingModule("late", 20, calls));
        kernel.RegisterModule(new RecordingModule("early", 0, calls));
        kernel.RegisterModule(new RecordingModule("middle", 10, calls));

        await kernel.InitializeAsync(cancellationToken);

        Assert.Equal(GameKernelState.Initialized, kernel.State);
        Assert.Equal(
            new[] { "init:early", "init:middle", "init:late" },
            calls);

        await kernel.ShutdownAsync(cancellationToken);

        Assert.Equal(GameKernelState.Stopped, kernel.State);
        Assert.Equal(
            new[]
            {
                "init:early",
                "init:middle",
                "init:late",
                "shutdown:late",
                "shutdown:middle",
                "shutdown:early"
            },
            calls);
    }

    [Fact]
    public async Task ShutdownDetachesModuleOwnedEventSubscriptions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var bus = new EventBus();
        var calls = 0;
        var kernel = new GameKernel(new KernelContext(bus, new Pcg32RandomService(7)));
        kernel.RegisterModule(new SubscribingModule(() => calls++));

        await kernel.InitializeAsync(cancellationToken);
        bus.Publish(new Ping());
        Assert.Equal(1, calls);

        await kernel.ShutdownAsync(cancellationToken);
        bus.Publish(new Ping());

        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task FailedInitializationRollsBackAndDetachesFailingModule()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var bus = new EventBus();
        var calls = new List<string>();
        var failedHandlerCalls = 0;
        var kernel = new GameKernel(new KernelContext(bus, new Pcg32RandomService(11)));

        kernel.RegisterModule(new RecordingModule("ready", 0, calls));
        kernel.RegisterModule(new FailingModule(calls, () => failedHandlerCalls++));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => kernel.InitializeAsync(cancellationToken).AsTask());

        bus.Publish(new Ping());

        Assert.Equal(GameKernelState.Faulted, kernel.State);
        Assert.Equal(0, failedHandlerCalls);
        Assert.Equal(
            new[] { "init:ready", "init:failing", "shutdown:failing", "shutdown:ready" },
            calls);
    }

    [Fact]
    public async Task CannotRegisterModulesAfterInitialization()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var kernel = CreateKernel();
        kernel.RegisterModule(new RecordingModule("one", 0, []));

        var initialize = kernel.InitializeAsync(cancellationToken);

        Assert.Throws<InvalidOperationException>(
            () => kernel.RegisterModule(new RecordingModule("two", 1, [])));

        await initialize;
    }

    private static GameKernel CreateKernel() =>
        new(new KernelContext(new EventBus(), new Pcg32RandomService(1)));

    private sealed record Ping();

    private sealed class RecordingModule(string name, int loadOrder, List<string> calls) : ISystemModule
    {
        public int LoadOrder { get; } = loadOrder;

        public ValueTask InitializeAsync(IKernelContext context, CancellationToken cancellationToken)
        {
            calls.Add($"init:{name}");
            return ValueTask.CompletedTask;
        }

        public ValueTask ShutdownAsync(CancellationToken cancellationToken)
        {
            calls.Add($"shutdown:{name}");
            return ValueTask.CompletedTask;
        }
    }

    private sealed class SubscribingModule(Action onPing) : ISystemModule
    {
        public int LoadOrder => 0;

        public ValueTask InitializeAsync(IKernelContext context, CancellationToken cancellationToken)
        {
            _ = context.EventBus.Subscribe<Ping>(this, _ => onPing());
            return ValueTask.CompletedTask;
        }

        public ValueTask ShutdownAsync(CancellationToken cancellationToken) => ValueTask.CompletedTask;
    }

    private sealed class FailingModule(List<string> calls, Action onPing) : ISystemModule
    {
        public int LoadOrder => 1;

        public ValueTask InitializeAsync(IKernelContext context, CancellationToken cancellationToken)
        {
            calls.Add("init:failing");
            _ = context.EventBus.Subscribe<Ping>(this, _ => onPing());

            throw new InvalidOperationException("Expected module initialization failure.");
        }

        public ValueTask ShutdownAsync(CancellationToken cancellationToken)
        {
            calls.Add("shutdown:failing");
            return ValueTask.CompletedTask;
        }
    }
}
