using Tracer.Core.Models;

namespace Tracer.Core.Abstractions;

public interface ITracer
{
    void StartTrace();
    void StopTrace();
    TraceResult GetTraceResult();
}
