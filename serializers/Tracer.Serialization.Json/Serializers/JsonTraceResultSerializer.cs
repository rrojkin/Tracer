using System.Text.Json;
using System.Text.Json.Serialization;
using Tracer.Core.Models;
using Tracer.Serialization.Abstractions;
using Tracer.Serialization.Json.Dto;

namespace Tracer.Serialization.Json.Serializers;

public sealed class JsonTraceResultSerializer : ITraceResultSerializer
{
    public string Format => "json";

    public void Serialize(TraceResult traceResult, Stream to)
    {
        var dto = TraceResultDto.From(traceResult);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        JsonSerializer.Serialize(to, dto, options);
    }
}
