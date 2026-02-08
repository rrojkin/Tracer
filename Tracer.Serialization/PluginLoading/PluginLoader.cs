using System.Reflection;
using Tracer.Serialization.Abstractions;

namespace Tracer.Serialization.PluginLoading;

public static class PluginLoader
{
    public static IReadOnlyList<ITraceResultSerializer> Load(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            throw new ArgumentException("Folder path is empty.", nameof(folderPath));

        if (!Directory.Exists(folderPath))
            return Array.Empty<ITraceResultSerializer>();

        var serializers = new List<ITraceResultSerializer>();

        foreach (var dllPath in Directory.EnumerateFiles(folderPath, "*.dll"))
        {
            Assembly assembly;
            try
            {
                assembly = Assembly.LoadFrom(dllPath);
            }
            catch
            {
                continue; 
            }

            foreach (var type in SafeGetTypes(assembly))
            {
                if (type is null) continue;
                if (type.IsAbstract || type.IsInterface) continue;

                if (!typeof(ITraceResultSerializer).IsAssignableFrom(type))
                    continue;

                try
                {
                    if (Activator.CreateInstance(type) is ITraceResultSerializer serializer)
                        serializers.Add(serializer);
                }
                catch
                { /* просто пропускаем */ }
            }
        }

        return serializers.AsReadOnly();
    }

    private static IEnumerable<Type?> SafeGetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types;
        }
    }
}
