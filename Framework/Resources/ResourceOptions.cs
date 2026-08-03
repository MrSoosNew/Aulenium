using Core.Resources;

namespace Framework.Resources
{
    public class ResourceOptions
    {
        private readonly Dictionary<Type, string> typePaths = new();

        public string RootPath { get; set; } = "Resources/";

        public ResourceOptions SetPath<T>(string relativePath) where T : class, IResource
        {
            typePaths[typeof(T)] = relativePath;

            return this;
        }

        public string GetPath<T>() where T : class, IResource
        {
            if (typePaths.TryGetValue(typeof(T), out var relativePath))
            {
                return Path.Combine(RootPath, relativePath);
            }

            return Path.Combine(RootPath, typeof(T).Name + "/");
        }
    }
}