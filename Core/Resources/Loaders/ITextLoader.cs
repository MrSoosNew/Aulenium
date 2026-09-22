namespace Core.Resources.Loaders
{
    public interface ITextLoader
    {
        string LoadText(string path);
        void SaveText(string path, string text);
        void AppendText(string path, string text);
        bool Exists(string path);
        byte[] LoadBytes(string path);
        void SaveBytes(string path, byte[] data);
    }
}