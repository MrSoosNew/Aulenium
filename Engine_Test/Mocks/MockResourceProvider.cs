using Core.Resources.Contract;

namespace Engine_Test.Mocks
{
    public class MockResourceProvider<T> : IResourceProvider<T> where T : class, IResource
    {
        public int LoadCount { get; private set; }
        public int UnloadCount { get; private set; }
        public int HasCount { get; private set; }
        public int UnloadAllCount { get; private set; }

        public string LastLoadedKey { get; private set; }
        public string LastUnloadedKey { get; private set; }
        public string LastCheckedKey { get; private set; }

        private readonly T resourceToReturn;
        private readonly HashSet<string> loadedResources = new();

        public MockResourceProvider(T resourceToReturn)
        {
            this.resourceToReturn = resourceToReturn;
        }

        public T LoadResource(string key)
        {
            LoadCount++;
            LastLoadedKey = key;
            loadedResources.Add(key);

            return resourceToReturn;
        }

        public void UnloadResource(string key)
        {
            UnloadCount++;
            LastUnloadedKey = key;
            loadedResources.Remove(key);
        }

        public bool HasResource(string key)
        {
            HasCount++;
            LastCheckedKey = key;

            return loadedResources.Contains(key);
        }

        public void UnloadResources()
        {
            UnloadAllCount++;
            loadedResources.Clear();
        }
    }
}