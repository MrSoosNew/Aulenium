using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;

namespace Core.Render.Data
{
    public interface IFactoryContext
    {
        IBufferFactory Buffers { get; }
        ITextureFactory Textures { get; }
        IMaterialFactory Materials { get; }
        IShaderProgramFactory Shaders { get; }
        IMeshFactory Meshes { get; }
        IRenderStateFactory RenderStates { get; }
        ISamplerStateFactory SamplerStates { get; }
    }
}