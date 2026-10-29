using Core.Resource;

namespace Engine.Resource.Providers
{
    public abstract class BaseSaveableResourceProvider<T>(string basePath) : BaseResourceProvider<T>(basePath), ISaveableResourceProvider<T> where T : class, IResource
    {
        protected abstract void SaveToSource(string key, T resource);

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
    }
}
