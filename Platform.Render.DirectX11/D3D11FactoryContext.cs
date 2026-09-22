using Core.Render;
using Core.Render.Buffers;
using Core.Render.Materials;
using Core.Render.Meshes;
using Core.Render.Shaders;
using Core.Render.Textures;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;

namespace Platform.Render.DirectX11
{
    public class D3D11FactoryContext(D3D11Device device) : IFactoryContext
    {
        public IBufferFactory Buffers { get; } = device.BufferFactory;
        public ITextureFactory Textures { get; } = device.TextureFactory;
        public IMaterialFactory Materials { get; } = device.MaterialFactory;
        public IShaderProgramFactory Shaders { get; } = device.ShaderFactory;
        public IMeshFactory Meshes { get; } = device.MeshFactory;
        public IRenderStateFactory RenderStates { get; } = device.StateFactory;
        public ISamplerStateFactory SamplerStates { get; } = device.SamplerFactory;
    }
}