namespace LowTide.Core.Kernel;

/// <summary>
/// A lifecycle-managed engine-independent system.
/// Implementations should make ShutdownAsync safe after partial initialization.
/// </summary>
public interface ISystemModule
{
    /// <summary>Lower values initialize earlier; equal values preserve registration order.</summary>
    int LoadOrder { get; }

    ValueTask InitializeAsync(IKernelContext context, CancellationToken cancellationToken);

    ValueTask ShutdownAsync(CancellationToken cancellationToken);
}
