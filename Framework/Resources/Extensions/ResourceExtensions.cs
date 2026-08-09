using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;
using Core.Resources.Data.Textures;
using Engine.Resources.Providers;
using Infrastructure.Resources.Loaders;

namespace Framework.Resources.Extensions
{
    public static class ResourceExtensions
    {
        public static ResourceManagerBuilder UseDefaultPaths(this ResourceManagerBuilder builder)
        {
            return builder
                .SetRootPath("Resources/Data")
                .SetPathFor<Mesh>("Meshes/")
                .SetPathFor<Texture>("Textures/")
                .SetPathFor<Material>("Materials/")
                .SetPathFor<ShaderProgram>("Shaders/");
        }

        public static ResourceManagerBuilder UseDefaultProviders(this ResourceManagerBuilder builder)
        {
            var modelLoader = new ObjModelLoader();
            var jsonLoader = new NewtonsoftJsonLoader();
            var imageLoader = new ImageSharpLoader();
            var textLoader = new SystemTextLoader();

            return builder
                .AddProvider(path => new MeshProvider(modelLoader, jsonLoader, path))
                .AddProvider(path => new TextureProvider(imageLoader, jsonLoader, path))
                .AddProvider(path => new MaterialProvider(jsonLoader, path))
                .AddProvider(path => new ShaderProgramProvider(textLoader, jsonLoader, path));
        }
    }
}