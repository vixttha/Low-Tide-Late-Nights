using LowTide.Core.Events;
using LowTide.Core.Randomness;

namespace LowTide.Core.Kernel;

/// <summary>Default immutable implementation of the kernel service context.</summary>
public sealed class KernelContext : IKernelContext
{
    public KernelContext(IEventBus eventBus, IRandomService random)
    {
        EventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        Random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public IEventBus EventBus { get; }

    public IRandomService Random { get; }
}
