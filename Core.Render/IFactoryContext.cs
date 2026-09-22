using Core.Render.Buffers;
using Core.Render.Materials;
using Core.Render.Meshes;
using Core.Render.Shaders;
using Core.Render.States.RenderStates;
using Core.Render.States.SamplerStates;
using Core.Render.Textures;

namespace Core.Render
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