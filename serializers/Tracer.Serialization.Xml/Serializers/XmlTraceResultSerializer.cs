using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Tracer.Core.Models;
using Tracer.Serialization.Abstractions;
using Tracer.Serialization.Xml.Dto;

namespace Tracer.Serialization.Xml.Serializers;

public sealed class XmlTraceResultSerializer : ITraceResultSerializer
{
    public string Format => "xml";

    public void Serialize(TraceResult traceResult, Stream to)
    {
        var dto = TraceResultXmlDto.From(traceResult);

        var serializer = new XmlSerializer(typeof(TraceResultXmlDto));

        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true,
            OmitXmlDeclaration = false
        };

        using var writer = XmlWriter.Create(to, settings);
        serializer.Serialize(writer, dto);
    }
}
