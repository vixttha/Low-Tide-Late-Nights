namespace LowTide.Core.Events;

/// <summary>Synchronous event dispatch with deterministic priority ordering.</summary>
public interface IEventBus
{
    /// <summary>
    /// Subscribes an owner-scoped handler. Higher priorities run first; equal
    /// priorities run in registration order. Dispose the returned lease to detach it.
    /// </summary>
    IDisposable Subscribe<TEvent>(object owner, Action<TEvent> handler, int priority = 0)
        where TEvent : class;

    /// <summary>Publishes an event to subscribers of its exact runtime generic type.</summary>
    void Publish<TEvent>(TEvent eventData)
        where TEvent : class;

    /// <summary>Detaches every subscription registered with the exact owner instance.</summary>
    int UnsubscribeOwner(object owner);
}
