using Core.ECS;
using System.Reflection;

namespace Engine.ECS.Serializations
{
    public static class ComponentNameScanner
    {
        public static IReadOnlyList<Type> Scan()
        {
            var result = new List<Type>();
            var seenTypes = new HashSet<Type>();
            var seenAssemblies = new HashSet<string>(StringComparer.Ordinal);

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                Collect(assembly, result, seenTypes, seenAssemblies);

            foreach (var file in Directory.EnumerateFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll"))
            {
                try
                {
                    var name = AssemblyName.GetAssemblyName(file);

                    if (seenAssemblies.Contains(name.FullName))
                        continue;

                    Collect(Assembly.Load(name), result, seenTypes, seenAssemblies);
                }
                catch
                {
                }
            }

            return result;
        }

        private static void Collect(
            Assembly assembly,
            List<Type> result,
            HashSet<Type> seenTypes,
            HashSet<string> seenAssemblies)
        {
            var fullName = assembly.FullName;

            if (fullName is null || !seenAssemblies.Add(fullName))
                return;

            if (!IsValidAssembly(assembly))
                return;

            Type[] types;

            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t is not null).Cast<Type>().ToArray();
            }

            foreach (var type in types)
            {
                if (!ShouldRegister(type))
                    continue;

                if (seenTypes.Add(type))
                    result.Add(type);
            }
        }

        private static bool ShouldRegister(Type type)
        {
            return type.IsValueType
                && typeof(IComponent).IsAssignableFrom(type)
                && !typeof(IRuntimeComponent).IsAssignableFrom(type);
        }

        private static bool IsValidAssembly(Assembly assembly)
        {
            var name = assembly.GetName().Name;

            if (string.IsNullOrEmpty(name))
                return false;

            return !name.StartsWith("System")
                && !name.StartsWith("Microsoft");
        }
    }
}