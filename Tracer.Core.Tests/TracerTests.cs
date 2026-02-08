using System.Linq;
using System.Threading;
using Tracer.Core.Abstractions;
using Xunit;

namespace Tracer.Core.Tests;

public sealed class TracerTests
{
    [Fact]
    public void NestedMethods_ArePlacedInTree()
    {
        ITracer tracer = new Tracer.Core.Tracing.Tracer();

        Outer(tracer);

        var result = tracer.GetTraceResult();
        var thread = result.Threads.Single(t => t.Id == Environment.CurrentManagedThreadId);

        Assert.Single(thread.Methods);
        var outer = thread.Methods[0];

        Assert.Equal(nameof(Outer), outer.Name);
        Assert.Single(outer.Methods);

        var inner = outer.Methods[0];
        Assert.Equal(nameof(Inner), inner.Name);
    }

    [Fact]
    public void TwoRootMethods_InSameThread_AppearOnSameLevel()
    {
        ITracer tracer = new Tracer.Core.Tracing.Tracer();

        Root1(tracer);
        Root2(tracer);

        var result = tracer.GetTraceResult();
        var thread = result.Threads.Single(t => t.Id == Environment.CurrentManagedThreadId);

        Assert.Equal(2, thread.Methods.Count);
        Assert.Contains(thread.Methods, m => m.Name == nameof(Root1));
        Assert.Contains(thread.Methods, m => m.Name == nameof(Root2));
    }

    [Fact]
    public void MultiThreadTracing_ProducesSeparateThreadResults()
    {
        ITracer tracer = new Tracer.Core.Tracing.Tracer();

        var t1 = new Thread(() => Root1(tracer));
        var t2 = new Thread(() => Root2(tracer));

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();

        var result = tracer.GetTraceResult();

        Assert.True(result.Threads.Count >= 2);

        var threadIds = result.Threads.Select(t => t.Id).ToHashSet();
        Assert.Contains(t1.ManagedThreadId, threadIds);
        Assert.Contains(t2.ManagedThreadId, threadIds);
    }

    [Fact]
    public void Time_IsMeasured_AndNotNegative()
    {
        ITracer tracer = new Tracer.Core.Tracing.Tracer();

        RootWithSleep(tracer);

        var result = tracer.GetTraceResult();
        var thread = result.Threads.Single(t => t.Id == Environment.CurrentManagedThreadId);

        var root = thread.Methods.Single(m => m.Name == nameof(RootWithSleep));

        Assert.True(root.TimeMs >= 0);
        Assert.True(thread.TimeMs >= root.TimeMs);
    }

    private static void Outer(ITracer tracer)
    {
        tracer.StartTrace();
        Thread.Sleep(10);
        Inner(tracer);
        Thread.Sleep(5);
        tracer.StopTrace();
    }

    private static void Inner(ITracer tracer)
    {
        tracer.StartTrace();
        Thread.Sleep(10);
        tracer.StopTrace();
    }

    private static void Root1(ITracer tracer)
    {
        tracer.StartTrace();
        Thread.Sleep(5);
        tracer.StopTrace();
    }

    private static void Root2(ITracer tracer)
    {
        tracer.StartTrace();
        Thread.Sleep(5);
        tracer.StopTrace();
    }

    private static void RootWithSleep(ITracer tracer)
    {
        tracer.StartTrace();
        Thread.Sleep(15);
        tracer.StopTrace();
    }
}
