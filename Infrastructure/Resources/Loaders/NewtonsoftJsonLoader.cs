using Core.Resources.Loaders;
using Engine.Events;
using Newtonsoft.Json;

namespace Infrastructure.Resources.Loaders
{
    public class NewtonsoftJsonLoader : IJsonLoader
    {
        private readonly JsonSerializerSettings settings;

        public NewtonsoftJsonLoader()
        {
            settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };
        }

        public T LoadText<T>(string path)
        {
            var json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<T>(json, settings);
        }
    }
}