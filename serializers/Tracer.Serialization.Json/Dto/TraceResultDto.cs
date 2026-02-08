using Tracer.Core.Models;

namespace Tracer.Serialization.Json.Dto;

internal sealed class TraceResultDto
{
    public List<ThreadDto> Threads { get; init; } = [];

    public static TraceResultDto From(TraceResult result) =>
        new()
        {
            Threads = result.Threads.Select(ThreadDto.From).ToList()
        };
}

internal sealed class ThreadDto
{
    public int Id { get; init; }
    public string Time { get; init; } = "";
    public List<MethodDto> Methods { get; init; } = [];

    public static ThreadDto From(ThreadTrace thread) =>
        new()
        {
            Id = thread.Id,
            Time = $"{thread.TimeMs}ms",
            Methods = thread.Methods.Select(MethodDto.From).ToList()
        };
}

internal sealed class MethodDto
{
    public string Name { get; init; } = "";
    public string Class { get; init; } = "";
    public string Time { get; init; } = "";
    public List<MethodDto> Methods { get; init; } = [];

    public static MethodDto From(MethodTrace method) =>
        new()
        {
            Name = method.Name,
            Class = method.Class,
            Time = $"{method.TimeMs}ms",
            Methods = method.Methods.Select(From).ToList()
        };
}
