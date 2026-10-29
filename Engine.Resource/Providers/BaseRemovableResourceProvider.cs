using Core.Resource;

namespace Engine.Resource.Providers
{
    public abstract class BaseRemovableResourceProvider<T>(string basePath) : BaseResourceProvider<T>(basePath), IRemovableResourceProvider<T> where T : class, IResource
    {
        protected abstract void DeleteFromSource(string key);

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