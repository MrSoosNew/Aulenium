using Core.Render;
using Core.Render.Buffers;
using Core.Render.Materials;
using Core.Render.Meshes;
using Core.Render.Shaders;
using Core.Render.Textures;
using Core.Resource;
using Core.Resource.Geometries;
using Core.Resource.Materials;
using Core.Resource.Shaders;
using Core.Resource.Textures;
using Core.Math.Color;

namespace Engine.Render
{
    public class RenderDataCache(
        IResourceRegistry resourceService,
        IFactoryContext factoryContext,
        string cacheDirectory = "Resources/Data/Shaders/Cache") : IRenderDataCache
    {
        private IBuffer fullscreenTriangleBuffer;
        private ITexture defaultAlbedoTexture;
        private ITexture defaultNormalTexture;

        private readonly Dictionary<string, ITexture> textures = [];
        private readonly Dictionary<string, IMaterial> materials = [];
        private readonly Dictionary<string, IMesh> meshes = [];
        private readonly Dictionary<string, IShaderProgram> shaderPrograms = [];

        public IMesh GetMesh(string meshKey)
        {
            if (!meshes.TryGetValue(meshKey, out var renderMesh))
            {
                var meshResource = resourceService.GetResource<Mesh>(meshKey);
                renderMesh = CreateMesh(meshResource);
                meshes[meshKey] = renderMesh;
            }

            return renderMesh;
        }

        public bool TryGetMesh(string meshKey, out IMesh mesh)
        {
            if (meshes.TryGetValue(meshKey, out mesh))
                return true;

            if (!resourceService.TryGetResource<Mesh>(meshKey, out var meshResource))
            {
                mesh = null;
                return false;
            }

            mesh = CreateMesh(meshResource);
            meshes[meshKey] = mesh;
            return true;
        }

        public IShaderProgram GetShaderProgram(string shaderProgramKey)
        {
            if (!shaderPrograms.TryGetValue(shaderProgramKey, out var program))
            {
                var programResource = resourceService.GetResource<ShaderProgram>(shaderProgramKey);
                program = CreateShaderProgram(programResource);
                shaderPrograms[shaderProgramKey] = program;
            }

            return program;
        }

        public bool TryGetShaderProgram(string shaderProgramKey, out IShaderProgram shaderProgram)
        {
            if (shaderPrograms.TryGetValue(shaderProgramKey, out shaderProgram))
                return true;

            if (!resourceService.TryGetResource<ShaderProgram>(shaderProgramKey, out var programResource))
            {
                shaderProgram = null;
                return false;
            }

            shaderProgram = CreateShaderProgram(programResource);
            shaderPrograms[shaderProgramKey] = shaderProgram;
            return true;
        }

        public IMaterial GetMaterial(string materialKey)
        {
            if (!materials.TryGetValue(materialKey, out var material))
            {
                var materialResource = resourceService.GetResource<Material>(materialKey);
                material = CreateMaterial(materialResource);
                materials[materialKey] = material;
            }

            return material;
        }

        public bool TryGetMaterial(string materialKey, out IMaterial material)
        {
            if (materials.TryGetValue(materialKey, out material))
                return true;

            if (!resourceService.TryGetResource<Material>(materialKey, out var materialResource))
            {
                material = null;
                return false;
            }

            material = CreateMaterial(materialResource);
            materials[materialKey] = material;
            return true;
        }

        public string GetValidMeshKey(string requestedKey, string defaultKey)
        {
            return resourceService.HasResource<Mesh>(requestedKey) ? requestedKey : defaultKey;
        }

        public string GetValidMaterialKey(string requestedKey, string defaultKey)
        {
            return resourceService.HasResource<Material>(requestedKey) ? requestedKey : defaultKey;
        }

        public string GetValidShaderKey(string requestedKey, string defaultKey)
        {
            return resourceService.HasResource<ShaderProgram>(requestedKey) ? requestedKey : defaultKey;
        }

        public IBuffer GetFullscreenTriangleBuffer()
        {
            fullscreenTriangleBuffer ??= factoryContext.Buffers.CreateFullscreenTriangleBuffer();

            return fullscreenTriangleBuffer;
        }

        public void Dispose()
        {
            foreach (var texture in textures.Values)
                texture.Dispose();
            foreach (var program in shaderPrograms.Values)
                program.Dispose();
            foreach (var material in materials.Values)
                material.Dispose();
            foreach (var mesh in meshes.Values)
                mesh.Dispose();

            fullscreenTriangleBuffer?.Dispose();

            defaultAlbedoTexture?.Dispose();
            defaultNormalTexture?.Dispose();

            meshes.Clear();
            textures.Clear();
            materials.Clear();
            shaderPrograms.Clear();
        }

        private IMesh CreateMesh(Mesh meshResource)
        {
            var vb = factoryContext.Buffers.CreateVertexBuffer(meshResource.Data.Vertices);
            var ib = factoryContext.Buffers.CreateIndexBuffer(meshResource.Data.Indices);
            return factoryContext.Meshes.CreateRenderMesh(vb, ib, meshResource.MetaData.Topology);
        }

        private IShaderProgram CreateShaderProgram(ShaderProgram programResource)
        {
            return factoryContext.Shaders.CreateShaderProgram(programResource, cacheDirectory);
        }

        private IMaterial CreateMaterial(Material materialResource)
        {
            var data = materialResource.Data;

            var albedo = !string.IsNullOrEmpty(data.AlbedoTextureKey)
                ? GetTexture(data.AlbedoTextureKey)
                : GetDefaultWhiteTexture();

            var normal = !string.IsNullOrEmpty(data.NormalMapKey)
                ? GetTexture(data.NormalMapKey)
                : GetDefaultNormalTexture();

            return factoryContext.Materials.CreateRenderMaterial(data, albedo, normal);
        }

        private ITexture GetTexture(string textureKey)
        {
            if (!textures.TryGetValue(textureKey, out var texture))
            {
                var resource = resourceService.GetResource<Texture>(textureKey);

                var sizeDescription = TextureSize.Absolute(resource.Data.Width, resource.Data.Height);

                var desc = new TextureDescription(
                    sizeDescription, 1, 1,
                    TextureClear.None,
                    resource.MetaData.Format,
                    resource.MetaData.Dimension,
                    TextureBindFlags.ShaderResource | TextureBindFlags.RenderTarget,
                    resource.MetaData.MipLevels);

                texture = factoryContext.Textures.CreateTexture(desc, resource.Data.Pixels);
                textures[textureKey] = texture;
            }

            return texture;
        }

        private ITexture GetDefaultWhiteTexture()
        {
            return defaultAlbedoTexture ??= factoryContext.Textures.CreateSolidColorTexture(Color32.White);
        }

        private ITexture GetDefaultNormalTexture()
        {
            return defaultNormalTexture ??= factoryContext.Textures.CreateSolidColorTexture(new Color32(128, 128, 255, 255));
        }
    }
}