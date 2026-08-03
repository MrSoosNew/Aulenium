namespace Core.Resources.Data.Shaders
{
    public struct ShaderData
    {
        public ShaderType Type { get; set; }
        public string EntryPoint { get; set; }
    }

    public enum ShaderType
    {
        Compute, 
        Vertex, 
        Pixel, 
        Geometry, 
        Hull, 
        Domain
    }

    public class Shader : IResource
    {
        public string Key { get; set; }
        public string Source { get; set; }
        public ShaderData Data { get; set; }
    }
}