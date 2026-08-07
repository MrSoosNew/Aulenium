using Core.Render.Data;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;
using Core.Resources.Data.Textures;
using Math.Color;

namespace Engine.Render.Data
{
    public class DataService : IDataService
    {
        private readonly IResourceService resourceService;
        private readonly IBufferFactory bufferFactory;
        private readonly ITextureFactory textureFactory;
        private readonly IMaterialFactory materialFactory;
        private readonly IShaderProgramFactory shaderFactory;
        private readonly IMeshFactory meshFactory;
        private readonly string cacheDirectory;

        private IBuffer fullscreenTriangleBuffer;
        private ITexture defaultAlbedoTexture;
        private ITexture defaultNormalTexture;

        private readonly Dictionary<string, ITexture> textures = new();
        private readonly Dictionary<string, IMaterial> materials = new();
        private readonly Dictionary<string, IMesh> meshes = new();
        private readonly Dictionary<string, IShaderProgram> shaderPrograms = new();

        public DataService(
            IResourceService resourceService,
            IBufferFactory bufferFactory,
            ITextureFactory textureFactory,
            IMaterialFactory materialFactory,
            IShaderProgramFactory shaderFactory,
            IMeshFactory meshFactory,
            string cacheDirectory)
        {
            this.resourceService = resourceService;
            this.bufferFactory = bufferFactory;
            this.textureFactory = textureFactory;
            this.materialFactory = materialFactory;
            this.meshFactory = meshFactory;
            this.shaderFactory = shaderFactory;
            this.cacheDirectory = cacheDirectory;
        }

        public IMesh GetRenderMesh(string meshKey)
        {
            if (!meshes.TryGetValue(meshKey, out var renderMesh))
            {
                var rawMesh = resourceService.GetResource<Mesh>(meshKey);

                var processedData = meshFactory.ProcessMeshData(rawMesh.Data);

                var vb = bufferFactory.CreateVertexBuffer(processedData.Vertices);
                var ib = bufferFactory.CreateIndexBuffer(processedData.Indices);

                renderMesh = meshFactory.CreateRenderMesh(vb, ib);
                meshes[meshKey] = renderMesh;
            }

            return renderMesh;
        }

        public ITexture GetTexture(string textureKey)
        {
            if (!textures.TryGetValue(textureKey, out var texture))
            {
                var resource = resourceService.GetResource<Texture>(textureKey);

                var desc = new TextureDescription(
                    Width: resource.Data.Width,
                    Height: resource.Data.Height,
                    Format: resource.MetaData.Format,
                    Dimension: resource.MetaData.Dimension,
                    BindFlags: TextureBindFlags.ShaderResource,
                    MipLevels: resource.MetaData.MipLevels
                );

                texture = textureFactory.CreateTexture(desc, resource.Data.Pixels);
                textures[textureKey] = texture;
            }

            return texture;
        }

        public IShaderProgram GetShaderProgram(string shaderProgramKey)
        {
            if (!shaderPrograms.TryGetValue(shaderProgramKey, out var program))
            {
                var programResource = resourceService.GetResource<ShaderProgram>(shaderProgramKey);

                program = shaderFactory.CreateShaderProgram(programResource, cacheDirectory);
                shaderPrograms[shaderProgramKey] = program;
            }

            return program;
        }

        public IMaterial GetMaterial(string materialKey)
        {
            if (!materials.TryGetValue(materialKey, out var material))
            {
                var materialResource = resourceService.GetResource<Material>(materialKey);
                var data = materialResource.Data;

                var albedo = !string.IsNullOrEmpty(data.AlbedoTextureKey)
                    ? GetTexture(data.AlbedoTextureKey)
                    : GetDefaultWhiteTexture();

                var normal = !string.IsNullOrEmpty(data.NormalMapKey)
                    ? GetTexture(data.NormalMapKey)
                    : GetDefaultNormalTexture();

                var shaderProgram = GetShaderProgram(data.ShaderProgramKey);

                material = materialFactory.CreateRenderMaterial(data, shaderProgram, albedo, normal);
                materials[materialKey] = material;
            }

            return material;
        }

        public IBuffer GetFullscreenTriangleBuffer()
        {
            fullscreenTriangleBuffer ??= bufferFactory.CreateFullscreenTriangleBuffer();

            return fullscreenTriangleBuffer;
        }

        public void Dispose()
        {
            foreach (var texture in textures.Values) texture.Dispose();
            foreach (var program in shaderPrograms.Values) program.Dispose();
            foreach (var material in materials.Values) material.Dispose();
            foreach (var mesh in meshes.Values) mesh.Dispose();

            fullscreenTriangleBuffer?.Dispose();

            defaultAlbedoTexture?.Dispose();
            defaultNormalTexture?.Dispose();

            meshes.Clear();
            textures.Clear();
            materials.Clear();
            shaderPrograms.Clear();
        }

        private ITexture GetDefaultWhiteTexture()
        {
            return defaultAlbedoTexture ??= textureFactory.CreateSolidColorTexture(Color32.White);
        }

        private ITexture GetDefaultNormalTexture()
        {
            return defaultNormalTexture ??= textureFactory.CreateSolidColorTexture(new Color32(128, 128, 255, 255));
        }
    }
}