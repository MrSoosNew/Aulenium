using Core.Resource.Loaders;
using Newtonsoft.Json;

namespace Platform.Resource.NewtonsoftJson.Loaders
{
    public class NewtonsoftJsonLoader : IJsonLoader
    {
        private readonly JsonSerializerSettings settings;

        public NewtonsoftJsonLoader()
        {
            settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            };
        }

        public T LoadText<T>(string path)
        {
            var json = File.ReadAllText(path);

            return JsonConvert.DeserializeObject<T>(json, settings);
        }

        public void SaveText<T>(string path, T data)
        {
            var json = JsonConvert.SerializeObject(data, settings);

            File.WriteAllText(path, json);
        }

        public string Serialize(object data)
        {
            return JsonConvert.SerializeObject(data, settings);
        }

        public T Deserialize<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json, settings);
        }

        public object Deserialize(string json, Type type)
        {
            return JsonConvert.DeserializeObject(json, type, settings);
        }
    }
}