using System.Xml.Serialization;
using Tracer.Core.Models;

namespace Tracer.Serialization.Xml.Dto;

[XmlRoot("root")]
public sealed class TraceResultXmlDto
{
    [XmlElement("threads")]
    public ThreadsContainer ThreadsContainer { get; set; } = new();

    public static TraceResultXmlDto From(TraceResult result) => new()
    {
        ThreadsContainer = new ThreadsContainer
        {
            Threads = result.Threads.Select(ThreadXmlDto.From).ToList()
        }
    };
}

public sealed class ThreadsContainer
{
    [XmlElement("thread")]
    public List<ThreadXmlDto> Threads { get; set; } = new();
}

public sealed class ThreadXmlDto
{
    [XmlAttribute("id")]
    public int Id { get; set; }

    [XmlAttribute("time")]
    public string Time { get; set; } = "0ms";

    [XmlElement("methods")]
    public MethodsContainer MethodsContainer { get; set; } = new();

    public static ThreadXmlDto From(ThreadTrace thread) => new()
    {
        Id = thread.Id,
        Time = $"{thread.TimeMs}ms",
        MethodsContainer = new MethodsContainer
        {
            Methods = thread.Methods.Select(MethodXmlDto.From).ToList()
        }
    };
}

public sealed class MethodsContainer
{
    [XmlElement("method")]
    public List<MethodXmlDto> Methods { get; set; } = new();
}

public sealed class MethodXmlDto
{
    [XmlAttribute("name")]
    public string Name { get; set; } = "";

    [XmlAttribute("class")]
    public string Class { get; set; } = "";

    [XmlAttribute("time")]
    public string Time { get; set; } = "0ms";

    [XmlElement("methods")]
    public MethodsContainer MethodsContainer { get; set; } = new();

    public static MethodXmlDto From(MethodTrace method) => new()
    {
        Name = method.Name,
        Class = method.Class,
        Time = $"{method.TimeMs}ms",
        MethodsContainer = new MethodsContainer
        {
            Methods = method.Methods.Select(From).ToList()
        }
    };
}
