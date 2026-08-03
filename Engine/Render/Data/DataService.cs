using Core.Render.Data;
using Core.Render.Data.Buffers;
using Core.Render.Data.Materials;
using Core.Render.Data.Meshes;
using Core.Render.Data.Shaders;
using Core.Render.Data.Textures;
using Core.Render.Factories;
using Core.Resources;
using Core.Resources.Data.Geometries;
using Core.Resources.Data.Materials;
using Core.Resources.Data.Shaders;
using Core.Resources.Data.Textures;
using Core.Resources.Factories;
using Math.Color;

namespace Engine.Render.Data
{
    public class DataService : IDataService
    {
        private readonly IResourceService resourceService;
        private readonly IBufferFactory bufferFactory;
        private readonly ITextureFactory textureFactory;
        private readonly IMaterialFactory materialFactory;
        private readonly IShaderFactory shaderFactory;
        private readonly IMeshFactory meshFactory;
        private readonly string cacheDirectory;

        private IBuffer fullscreenTriangleBuffer;
        private ITexture defaultAlbedoTexture;
        private ITexture defaultNormalTexture;

        private readonly Dictionary<string, ITexture> textures = new();
        private readonly Dictionary<string, IMaterial> materials = new();
        private readonly Dictionary<string, IShader> shaders = new();
        private readonly Dictionary<string, IMesh> meshes = new();
        private readonly Dictionary<string, IShaderProgram> shaderPrograms = new();

        public DataService(
            IResourceService resourceService,
            IBufferFactory bufferFactory,
            ITextureFactory textureFactory,
            IMaterialFactory materialFactory,
            IShaderFactory shaderFactory,
            IMeshFactory meshFactory,
            string cacheDirectory)
        {
            this.resourceService = resourceService;
            this.bufferFactory = bufferFactory;
            this.textureFactory = textureFactory;
            this.materialFactory = materialFactory;
            this.shaderFactory = shaderFactory;
            this.meshFactory = meshFactory;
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
                var textureResource = resourceService.GetResource<Texture>(textureKey);
                texture = textureFactory.CreateTexture(textureResource.Data);
                textures[textureKey] = texture;
            }

            return texture;
        }

        public IShader GetShader(string shaderKey)
        {
            if (!shaders.TryGetValue(shaderKey, out var renderShader))
            {
                var shader = resourceService.GetResource<Shader>(shaderKey);
                var cachePath = Path.Combine(cacheDirectory, shaderKey + ".cso");
                renderShader = shaderFactory.CreateShader(shader, cachePath);
                shaders[shaderKey] = renderShader;
            }

            return renderShader;
        }

        public IShaderProgram GetShaderProgram(string programKey, string vertexShaderKey, string pixelShaderKey)
        {
            if (!shaderPrograms.TryGetValue(programKey, out var program))
            {
                var vs = GetShader(vertexShaderKey);
                var ps = GetShader(pixelShaderKey);

                program = shaderFactory.CreateShaderProgram(vs, ps, 256);
                shaderPrograms[programKey] = program;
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

                var programKey = $"{materialKey}_program";
                var shaderProgram = GetShaderProgram(programKey, data.VertexShaderKey, data.PixelShaderKey);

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
            foreach (var shader in shaders.Values) shader.Dispose();
            foreach (var program in shaderPrograms.Values) program.Dispose();
            foreach (var material in materials.Values) material.Dispose();
            foreach (var mesh in meshes.Values) mesh.Dispose();

            fullscreenTriangleBuffer?.Dispose();

            defaultAlbedoTexture?.Dispose();
            defaultNormalTexture?.Dispose();

            meshes.Clear();
            textures.Clear();
            materials.Clear();
            shaders.Clear();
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