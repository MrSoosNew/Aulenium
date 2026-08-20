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
    public class D3D11FactoryContext : IFactoryContext
    {
        public IBufferFactory Buffers { get; }
        public ITextureFactory Textures { get; }
        public IMaterialFactory Materials { get; }
        public IShaderProgramFactory Shaders { get; }
        public IMeshFactory Meshes { get; }
        public IRenderStateFactory RenderStates { get; }
        public ISamplerStateFactory SamplerStates { get; }

        public D3D11FactoryContext(D3D11Device device)
        {
            Buffers = device.BufferFactory;
            Textures = device.TextureFactory;
            Materials = device.MaterialFactory;
            Shaders = device.ShaderFactory;
            Meshes = device.MeshFactory;
            RenderStates = device.StateFactory;
            SamplerStates = device.SamplerFactory;
        }
    }
}