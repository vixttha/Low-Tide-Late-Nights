using LowTide.Core.Events;
using Xunit;

namespace LowTide.Core.Tests.Events;

public sealed class EventBusTests
{
    [Fact]
    public void DispatchesByPriorityAndKeepsRegistrationOrderForTies()
    {
        var bus = new EventBus();
        var calls = new List<string>();

        bus.Subscribe<Ping>(new object(), _ => calls.Add("normal-first"), priority: 10);
        bus.Subscribe<Ping>(new object(), _ => calls.Add("low"), priority: -5);
        bus.Subscribe<Ping>(new object(), _ => calls.Add("high"), priority: 50);
        bus.Subscribe<Ping>(new object(), _ => calls.Add("normal-second"), priority: 10);

        bus.Publish(new Ping());

        Assert.Equal(
            new[] { "high", "normal-first", "normal-second", "low" },
            calls);
    }

    [Fact]
    public void CancellableEventStopsAfterTheHandlerCancelsIt()
    {
        var bus = new EventBus();
        var calls = new List<string>();

        bus.Subscribe<CancellablePing>(new object(), message =>
        {
            calls.Add("cancel");
            message.Cancel();
        }, priority: 20);

        bus.Subscribe<CancellablePing>(new object(), _ => calls.Add("later"), priority: 10);

        bus.Publish(new CancellablePing());

        Assert.Equal(new[] { "cancel" }, calls);
    }

    [Fact]
    public void OwnerUnsubscribeDetachesAllOwnedHandlers()
    {
        var bus = new EventBus();
        var owner = new object();
        var calls = 0;

        _ = bus.Subscribe<Ping>(owner, _ => calls++);
        _ = bus.Subscribe<Ping>(owner, _ => calls++);

        Assert.Equal(2, bus.UnsubscribeOwner(owner));

        bus.Publish(new Ping());

        Assert.Equal(0, calls);
    }

    [Fact]
    public void DisposingSubscriptionLeaseDetachesHandler()
    {
        var bus = new EventBus();
        var calls = 0;
        var lease = bus.Subscribe<Ping>(new object(), _ => calls++);

        lease.Dispose();
        lease.Dispose();
        bus.Publish(new Ping());

        Assert.Equal(0, calls);
    }

    private sealed record Ping();

    private sealed class CancellablePing : ICancellableEvent
    {
        public bool IsCancelled { get; private set; }

        public void Cancel() => IsCancelled = true;
    }
}
