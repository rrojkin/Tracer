namespace Tracer.Core.Models;

public sealed class MethodTrace
{
    public string Name { get; }
    public string Class { get; }
    public long TimeMs { get; }
    public IReadOnlyList<MethodTrace> Methods { get; }

    public MethodTrace(string name, string @class, long timeMs, IReadOnlyList<MethodTrace> methods)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Class = @class ?? throw new ArgumentNullException(nameof(@class));
        TimeMs = timeMs;
        Methods = methods ?? throw new ArgumentNullException(nameof(methods));
    }
}
