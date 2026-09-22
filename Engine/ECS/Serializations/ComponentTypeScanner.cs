using System.Reflection;
using Core.ECS.Components;
using Core.ECS.Types;

namespace Engine.ECS.Serializations
{
    public static class ComponentTypeScanner
    {
        public static void ScanInto(ComponentTypeRegistry registry)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                ScanAssembly(registry, assembly);

            ScanAssemblyFiles(registry);
        }

        private static void ScanAssemblyFiles(ComponentTypeRegistry registry)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] dllFiles = Directory.GetFiles(baseDir, "*.dll");

            foreach (var dllFile in dllFiles)
            {
                try
                {
                    var assemblyName = AssemblyName.GetAssemblyName(dllFile);
                    var assembly = Assembly.Load(assemblyName);

                    ScanAssembly(registry, assembly);
                }
                catch { }
            }
        }

        private static void ScanAssembly(ComponentTypeRegistry registry, Assembly assembly)
        {
            if (!IsValidAssembly(assembly))
                return;

            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
            }

            foreach (var type in types)
            {
                if (!IsComponentType(type) || !IsValueType(type))
                    continue;

                registry.Register(type);
            }
        }

        private static bool IsValidAssembly(Assembly assembly)
        {
            string name = assembly.GetName().Name;
            bool isSystemAssemblyName = name.StartsWith("System") || name.StartsWith("Microsoft");

            return !isSystemAssemblyName;

        }

        private static bool IsValueType(Type type)
        {
            return type.IsValueType;
        }

        private static bool IsComponentType(Type type)
        {
            return typeof(IComponent).IsAssignableFrom(type);
        }
    }
}