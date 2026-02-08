using System;
using System.IO;
using System.Threading;
using Tracer.Core;
using Tracer.Core.Abstractions;
using Tracer.Serialization.PluginLoading;

class Program
{
    private static readonly ITracer tracer = new Tracer.Core.Tracing.Tracer();

    static void Main()
    {
        Thread t1 = new Thread(Worker1);
        Thread t2 = new Thread(Worker2);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        var result = tracer.GetTraceResult();

        var serializers = PluginLoader.Load("plugins");

        foreach (var serializer in serializers)
        {
            using var fs = File.Create($"result.{serializer.Format}");
            serializer.Serialize(result, fs);
        }

        Console.WriteLine("Tracing finished. Files generated.");
    }

    static void Worker1()
    {
        tracer.StartTrace();
        MethodA();
        tracer.StopTrace();
    }

    static void Worker2()
    {
        tracer.StartTrace();
        MethodB();
        tracer.StopTrace();
    }

    static void MethodA()
    {
        tracer.StartTrace();
        Thread.Sleep(100);
        MethodC();
        tracer.StopTrace();
    }

    static void MethodB()
    {
        tracer.StartTrace();
        Thread.Sleep(50);
        tracer.StopTrace();
    }

    static void MethodC()
    {
        tracer.StartTrace();
        Thread.Sleep(30);
        tracer.StopTrace();
    }
}
