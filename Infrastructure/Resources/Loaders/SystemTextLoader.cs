using Core.Resources.Loaders;

namespace Infrastructure.Resources.Loaders
{
    public class SystemTextLoader : ITextLoader
    {
        public string LoadText(string path)
        {
            return File.ReadAllText(path);
        }

        public void SaveText(string path, string text)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(path, text);
        }

        public void AppendText(string path, string text)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.AppendAllText(path, text);
        }

        public bool Exists(string path)
        {
            return File.Exists(path);
        }

        public byte[] LoadBytes(string path)
        {
            return File.ReadAllBytes(path);
        }

        public void SaveBytes(string path, byte[] data)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllBytes(path, data);
        }
    }
}