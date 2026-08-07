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

    public struct ShaderMetaData
    {
        public string ShaderKey { get; set; }
        public Dictionary<ShaderType, string> EntryPoints { get; set; }
    }

    public struct ShaderData
    {
        public string SourceCode { get; set; }
    }

    public class ShaderProgram : IResource
    {
        public string Key { get; set; }
        public ShaderData Data { get; set; }
        public ShaderMetaData MetaData { get; set; }
    }
}