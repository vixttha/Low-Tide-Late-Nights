namespace LowTide.Core.Events;

/// <summary>
/// Implement on reference-type events whose dispatch may be stopped by a handler.
/// A handler cancels the event by setting IsCancelled to true.
/// </summary>
public interface ICancellableEvent
{
    bool IsCancelled { get; }
}
