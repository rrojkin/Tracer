using System.Collections.Concurrent;
using System.Diagnostics;
using Tracer.Core.Abstractions;
using Tracer.Core.Models;

namespace Tracer.Core.Tracing;

public sealed class Tracer : ITracer
{
    private sealed class MethodNode
    {
        public string Name { get; }
        public string Class { get; }
        public Stopwatch Stopwatch { get; } = Stopwatch.StartNew();
        public List<MethodNode> Children { get; } = new();

        public MethodNode(string name, string @class)
        {
            Name = name;
            Class = @class;
        }
    }

    private sealed class ThreadState
    {
        public Stack<MethodNode> Stack { get; } = new();
        public List<MethodNode> Roots { get; } = new();
        public long RootsTimeMs { get; set; }
    }

    private readonly ConcurrentDictionary<int, ThreadState> _states = new();

    public void StartTrace()
    {
        int threadId = Environment.CurrentManagedThreadId;
        var state = _states.GetOrAdd(threadId, _ => new ThreadState());

        var st = new StackTrace(skipFrames: 1, fNeedFileInfo: false);
        var frame = st.GetFrame(0);
        var method = frame?.GetMethod();

        string methodName = method?.Name ?? "UnknownMethod";
        string className = method?.DeclaringType?.Name ?? "UnknownClass";

        var node = new MethodNode(methodName, className);

        lock (state)
        {
            if (state.Stack.Count > 0)
                state.Stack.Peek().Children.Add(node);

            state.Stack.Push(node);
        }
    }

    public void StopTrace()
    {
        int threadId = Environment.CurrentManagedThreadId;
        if (!_states.TryGetValue(threadId, out var state))
            return;

        MethodNode finished;

        lock (state)
        {
            if (state.Stack.Count == 0)
                return;

            finished = state.Stack.Pop();
            finished.Stopwatch.Stop();

            if (state.Stack.Count == 0)
            {
                state.Roots.Add(finished);
                state.RootsTimeMs += finished.Stopwatch.ElapsedMilliseconds;
            }
        }
    }

    public TraceResult GetTraceResult()
    {
        var threads = new List<ThreadTrace>();

        foreach (var kv in _states)
        {
            int threadId = kv.Key;
            var state = kv.Value;

            ThreadTrace snapshot;

            lock (state)
            {
                var methods = state.Roots
                    .Select(Freeze)
                    .ToList()
                    .AsReadOnly();

                snapshot = new ThreadTrace(threadId, state.RootsTimeMs, methods);
            }

            threads.Add(snapshot);
        }

        threads.Sort((a, b) => a.Id.CompareTo(b.Id));
        return new TraceResult(threads.AsReadOnly());
    }

    private static MethodTrace Freeze(MethodNode node)
    {
        var children = node.Children
            .Select(Freeze)
            .ToList()
            .AsReadOnly();

        return new MethodTrace(
            node.Name,
            node.Class,
            node.Stopwatch.ElapsedMilliseconds,
            children
        );
    }
}
