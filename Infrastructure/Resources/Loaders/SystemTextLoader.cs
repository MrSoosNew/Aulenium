using Core.Resources.Loaders;

namespace Infrastructure.Resources.Loaders
{
    public class SystemTextLoader : ITextLoader
    {
        public string LoadText(string path)
        {
            var text = File.ReadAllText(path);

            return text;
        }
    }
}