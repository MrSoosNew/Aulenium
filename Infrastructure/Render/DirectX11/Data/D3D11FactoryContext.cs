using Core.Render.Data;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;

namespace Infrastructure.Render.DirectX11.Data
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