namespace Tracer.Core.Models;

public sealed class TraceResult
{
    public IReadOnlyList<ThreadTrace> Threads { get; }

    public TraceResult(IReadOnlyList<ThreadTrace> threads)
    {
        Threads = threads ?? throw new ArgumentNullException(nameof(threads));
    }
}
