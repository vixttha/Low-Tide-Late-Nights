using LowTide.Core.Events;
using LowTide.Core.Randomness;

namespace LowTide.Core.Kernel;

/// <summary>Services shared by engine-independent system modules.</summary>
public interface IKernelContext
{
    IEventBus EventBus { get; }

    IRandomService Random { get; }
}
