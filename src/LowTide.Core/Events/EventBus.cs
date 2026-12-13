namespace LowTide.Core.Events;

/// <summary>Thread-safe registration and deterministic synchronous event dispatch.</summary>
public sealed class EventBus : IEventBus
{
    private readonly object _gate = new();
    private readonly Dictionary<Type, List<EventSubscription>> _subscriptions = [];
    private long _nextSequence;

    public IDisposable Subscribe<TEvent>(object owner, Action<TEvent> handler, int priority = 0)
        where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(handler);

        EventSubscription subscription;
        lock (_gate)
        {
            subscription = new TypedEventSubscription<TEvent>(
                owner,
                handler,
                priority,
                ++_nextSequence);

            var eventType = typeof(TEvent);
            if (!_subscriptions.TryGetValue(eventType, out var handlers))
            {
                handlers = [];
                _subscriptions.Add(eventType, handlers);
            }

            handlers.Add(subscription);
        }

        return new SubscriptionLease(() => RemoveSubscription(subscription));
    }

    public void Publish<TEvent>(TEvent eventData)
        where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(eventData);

        EventSubscription[] snapshot;
        lock (_gate)
        {
            if (!_subscriptions.TryGetValue(typeof(TEvent), out var handlers) || handlers.Count == 0)
            {
                return;
            }

            snapshot = handlers
                .OrderByDescending(subscription => subscription.Priority)
                .ThenBy(subscription => subscription.Sequence)
                .ToArray();
        }

        if (eventData is ICancellableEvent { IsCancelled: true })
        {
            return;
        }

        foreach (var subscription in snapshot)
        {
            // A previous handler may have disposed this lease or its owner.
            if (!subscription.IsActive)
            {
                continue;
            }

            subscription.Invoke(eventData);

            if (eventData is ICancellableEvent { IsCancelled: true })
            {
                break;
            }
        }
    }

    public int UnsubscribeOwner(object owner)
    {
        ArgumentNullException.ThrowIfNull(owner);

        var removed = 0;
        lock (_gate)
        {
            foreach (var pair in _subscriptions.ToArray())
            {
                for (var index = pair.Value.Count - 1; index >= 0; index--)
                {
                    var subscription = pair.Value[index];
                    if (!ReferenceEquals(subscription.Owner, owner))
                    {
                        continue;
                    }

                    subscription.Deactivate();
                    pair.Value.RemoveAt(index);
                    removed++;
                }

                if (pair.Value.Count == 0)
                {
                    _subscriptions.Remove(pair.Key);
                }
            }
        }

        return removed;
    }

    private void RemoveSubscription(EventSubscription subscription)
    {
        lock (_gate)
        {
            subscription.Deactivate();

            if (!_subscriptions.TryGetValue(subscription.EventType, out var handlers))
            {
                return;
            }

            handlers.Remove(subscription);
            if (handlers.Count == 0)
            {
                _subscriptions.Remove(subscription.EventType);
            }
        }
    }

    private abstract class EventSubscription(
        object owner,
        Type eventType,
        int priority,
        long sequence)
    {
        private int _isActive = 1;

        public object Owner { get; } = owner;

        public Type EventType { get; } = eventType;

        public int Priority { get; } = priority;

        public long Sequence { get; } = sequence;

        public bool IsActive => Volatile.Read(ref _isActive) == 1;

        public void Deactivate() => Interlocked.Exchange(ref _isActive, 0);

        public abstract void Invoke(object eventData);
    }

    private sealed class TypedEventSubscription<TEvent>(
        object owner,
        Action<TEvent> handler,
        int priority,
        long sequence)
        : EventSubscription(owner, typeof(TEvent), priority, sequence)
        where TEvent : class
    {
        public override void Invoke(object eventData) => handler((TEvent)eventData);
    }

    private sealed class SubscriptionLease(Action dispose) : IDisposable
    {
        private Action? _dispose = dispose;

        public void Dispose()
        {
            Interlocked.Exchange(ref _dispose, null)?.Invoke();
        }
    }
}
