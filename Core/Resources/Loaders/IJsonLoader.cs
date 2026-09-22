namespace Core.Resources.Loaders
{
    public interface IJsonLoader
    {
        T LoadText<T>(string path);
        void SaveText<T>(string path, T data);
        string Serialize(object data);
        T Deserialize<T>(string json);
        object Deserialize(string json, Type type);
    }
}