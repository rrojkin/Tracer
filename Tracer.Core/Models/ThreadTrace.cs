namespace Tracer.Core.Models;

public sealed class ThreadTrace
{
    public int Id { get; }
    public long TimeMs { get; }
    public IReadOnlyList<MethodTrace> Methods { get; }

    public ThreadTrace(int id, long timeMs, IReadOnlyList<MethodTrace> methods)
    {
        Id = id;
        TimeMs = timeMs;
        Methods = methods ?? throw new ArgumentNullException(nameof(methods));
    }
}