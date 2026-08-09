namespace Core.Resources.Data.Shaders
{
    public enum ShaderType
    {
        Vertex,
        Pixel,
        Compute,
        Geometry,
        Hull,
        Domain
    }

    public readonly record struct ShaderMetaData
    {
        public readonly string ShaderKey;
        public readonly Dictionary<ShaderType, string> EntryPoints;

        public ShaderMetaData(string shaderKey, Dictionary<ShaderType, string> entryPoints)
        {
            ShaderKey = shaderKey;
            EntryPoints = entryPoints;
        }
    }

    public readonly record struct ShaderData
    {
        public readonly string ShaderProgramKey;

        public ShaderData(string shaderProgramKey)
        {
            ShaderProgramKey = shaderProgramKey;
        }
    }

    public class ShaderProgram(string key, ShaderData data, ShaderMetaData metaData) : IResource
    {
        public string Key { get; set; } = key;
        public ShaderData Data { get; set; } = data;
        public ShaderMetaData MetaData { get; set; } = metaData;
    }
}