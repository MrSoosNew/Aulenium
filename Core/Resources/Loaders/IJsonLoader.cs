namespace Core.Resources.Loaders
{
    public interface IJsonLoader
    {
        T LoadText<T>(string path);
    }
}