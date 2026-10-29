using Core.Resource;

namespace Engine.Resource.Providers
{
    public abstract class BaseSaveableRemovableResourceProvider<T>(string basePath) : BaseResourceProvider<T>(basePath), ISaveableResourceProvider<T>, IRemovableResourceProvider<T> where T : class, IResource
    {
        protected abstract void SaveToSource(string key, T resource);
        protected abstract void DeleteFromSource(string key);

        public void SaveResource(string key, T resource)
        {
            if (!IsValidKey(key))
                return;

            ArgumentNullException.ThrowIfNull(resource);

            SaveToSource(key, resource);
            cache[key] = resource;
        }

        public bool TrySaveResource(string key, T resource)
        {
            if (!IsValidKey(key))
                return false;

            if (resource == null)
                return false;

            try
            {
                SaveResource(key, resource);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void DeleteResource(string key)
        {
            if (!IsValidKey(key))
                return;

            DeleteFromSource(key);
            cache.Remove(key);
        }

        public bool TryDeleteResource(string key)
        {
            if (!IsValidKey(key))
                return false;

            try
            {
                DeleteFromSource(key);
                return cache.Remove(key);
            }
            catch
            {
                return false;
            }
        }
    }
}
