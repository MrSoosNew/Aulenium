using Core.Resources.Loaders;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Resources.Loaders
{
    public class SystemJsonLoader : IJsonLoader
    {
        private readonly JsonSerializerOptions options;

        public SystemJsonLoader()
        {
            options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        public T LoadText<T>(string path)
        {
            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<T>(json, options);
        }
    }
}