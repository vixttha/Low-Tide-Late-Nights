namespace LowTide.Core.Kernel;

/// <summary>Lifecycle state of a GameKernel instance.</summary>
public enum GameKernelState
{
    Created,
    Initializing,
    Initialized,
    Stopping,
    Stopped,
    Faulted
}
