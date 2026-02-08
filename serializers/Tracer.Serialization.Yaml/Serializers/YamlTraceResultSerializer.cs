using System.Text;
using Tracer.Core.Models;
using Tracer.Serialization.Abstractions;
using Tracer.Serialization.Yaml.Dto;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Tracer.Serialization.Yaml.Serializers;

public sealed class YamlTraceResultSerializer : ITraceResultSerializer
{
    public string Format => "yaml";

    public void Serialize(TraceResult traceResult, Stream to)
    {
        var dto = TraceResultYamlDto.From(traceResult);

        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance) 
            .Build();

        using var writer = new StreamWriter(to, new UTF8Encoding(false), leaveOpen: true);
        serializer.Serialize(writer, dto);
        writer.Flush();
    }
}
