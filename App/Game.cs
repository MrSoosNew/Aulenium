using App.Engine.ECS.Systems;
using App.Engine.Inputs;
using App.Engine.Time;
using Core.Host;
using Engine.ECS.Systems;
using Framework.Host;
using Framework.Host.Plugins;
using Framework.Host.Extensions;

namespace App
{
    public class Game : IDisposable
    {
        private readonly GameLoop gameLoop;
        private readonly InputService inputService = new();
        private readonly TimeService timeService = new();
        private readonly IEngineHost engine;
        private readonly WorldPlugin worldPlugin;
        private readonly RenderPlugin renderPlugin;

        public Game(nint windowHandle, int width, int height)
        {
            try
            {
                gameLoop = new GameLoop(timeService, Update, Render);
                gameLoop.SetTargetFPS(500);
                gameLoop.SetTargetUpdateRate(60);

                engine = new EngineBuilder()
                    // Загрузчики
                    .UseDefaultLoaders()

                    // Ресурсы
                    .UseResourcePlugin()
                    .WithDefaultPaths()
                    .WithDefaultProviders()

                    // Миры
                    .UseWorldPlugin()
                    .WithDefaultDatabase()

                    // Рендер
                    .UseRenderPlugin()
                    .WithDirectX11()
                    .WithDefaultCollectors()
                    .WithDefaultRenderGraph()
                    .WithWindow(windowHandle, width, height)
                    .WithShaderCachePath("Resources/Data/Shaders/Cache")
                    .WithVSync(false)

                    .Build();

                worldPlugin = engine.GetPlugin<WorldPlugin>();
                renderPlugin = engine.GetPlugin<RenderPlugin>();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Initialize()
        {
            var world = worldPlugin.LoadWorld("main.wld");

            world.AddSystem(new FreeCameraControlSystem(inputService, priority: 1));
            world.AddSystem(new TransformSystem(priority: 2));
            world.AddSystem(new HierarchySystem(priority: 3));
            world.AddSystem(new CameraSystem(priority: 4));

            worldPlugin.SetActiveWorld("main.wld");
        }

        public void Start() => gameLoop.Start();
        public void Stop() => gameLoop.Stop();

        public void Resize(int width, int height)
        {
            renderPlugin.Resize(width, height);
        }

        private void Update(double deltaTime)
        {
            inputService.Update();

            worldPlugin.Update((float)deltaTime);

            if (worldPlugin.ActiveWorld != null)
                renderPlugin.Update(worldPlugin.ActiveWorld.Database);
        }

        private void Render()
        {
            renderPlugin.Render();
        }

        public void Dispose()
        {
            gameLoop?.Dispose();
            engine?.Dispose();
        }

        //private EntityId CreateCamera(Vector3 position, float fov = 90f, float nearPlane = 0.1f, float farPlane = 100f)
        //{
        //    return worldManager.ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new Camera(fov, nearPlane, farPlane))
        //        .With(new ActiveCamera())
        //        .With(new CameraController(0, 0, 0.005f, 5f, 2f, 89f))
        //        .With(new FreeCamera())
        //        .Build();
        //}

        //public EntityId CreatePanoramaBackground(string materialKey, string shaderKey, Vector3 position, float range = 10)
        //{
        //    return worldManager.ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new MaterialRenderer(materialKey))
        //        .With(new ShaderRenderer(shaderKey))
        //        .With(new BackgroundPanoramaRenderer(range))
        //        .Build();
        //}

        //public EntityId CreateDebug(
        //    string shaderKey,
        //    DebugMode mode = DebugMode.Depth)
        //{
        //    return worldManager.ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Debug(mode))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();
        //}

        //public EntityId CreateMeshRenderer(
        //    string meshKey,
        //    string materialKey,
        //    string shaderKey,
        //    Vector3 position,
        //    Quaternion rotation,
        //    Vector3 scale,
        //    bool castShadow = true)
        //{
        //    var entity = worldManager.ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, rotation, scale))
        //        .With(new MeshRenderer(meshKey))
        //        .With(new MaterialRenderer(materialKey))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();

        //    if (castShadow)
        //        worldManager.ActiveWorld.Database.AddComponent(entity, new ShadowCaster());

        //    return entity;
        //}

        //public EntityId CreateCamera(
        //    Vector3 position,
        //    float fov = 90f,
        //    float nearPlane = 0.1f,
        //    float farPlane = 100f)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new Camera(fov, nearPlane, farPlane))
        //        .With(new CameraState(position, Matrix4x4.Identity, Matrix4x4.Identity, Matrix4x4.Identity))
        //        .With(new ActiveCamera())
        //        .With(new CameraController(0, 0, 0.005f, 5f, 2f, 89f))
        //        .With(new FreeCamera())
        //        .Build();
        //}

        //public EntityId CreateAmbientLight(
        //    string shaderKey,
        //    Vector3 position,
        //    ColorHDR color,
        //    float intensity = 0.1f,
        //    float range = 10)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new AmbientLight(color, intensity, range))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();
        //}

        //public EntityId CreatePointLight(
        //    string shaderKey,
        //    Vector3 position,
        //    ColorHDR color,
        //    float intensity = 1,
        //    float range = 10)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new PointLight(color, intensity, range))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();
        //}

        //public EntityId CreateSpotLight(
        //    string shaderKey,
        //    Vector3 position,
        //    ColorHDR color,
        //    Vector3 direction,
        //    float intensity = 1,
        //    float range = 10,
        //    float innerAngle = 30,
        //    float outerAngle = 75)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.CreateFromLookAt(direction, Vector3.Up), Vector3.One))
        //        .With(new SpotLight(color, intensity, range, innerAngle, outerAngle))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();
        //}

        //public EntityId CreateDirectionalLight(
        //    string shaderKey,
        //    Vector3 position,
        //    Vector3 direction,
        //    ColorHDR color,
        //    float intensity = 1,
        //    float range = 10)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.CreateFromLookAt(direction, Vector3.Up), Vector3.One))
        //        .With(new DirectionalLight(color, intensity, range))
        //        .With(new ShaderRenderer(shaderKey))
        //        .Build();
        //}

        //public EntityId CreateGradientBackground(
        //    string shaderKey,
        //    Vector3 position,
        //    ColorHDR bottomColor,
        //    ColorHDR topColor,
        //    float smoothness = 1,
        //    float offset = 0,
        //    float range = 10)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new ShaderRenderer(shaderKey))
        //        .With(new BackgroundGradientRenderer(topColor, bottomColor, smoothness, offset, range))
        //        .Build();
        //}

        //public EntityId CreatePanoramaBackground(
        //    string materialKey,
        //    string shaderKey,
        //    Vector3 position,
        //    float range = 10)
        //{
        //    return ActiveWorld.CreateEntityWithBuilder()
        //        .With(new Transform(position, Quaternion.Identity, Vector3.One))
        //        .With(new MaterialRenderer(materialKey))
        //        .With(new ShaderRenderer(shaderKey))
        //        .With(new BackgroundPanoramaRenderer(range))
        //        .Build();
        //}

        public void HandleKeyDown(EngineKey key) => inputService.SetKeyState(key, true);
        public void HandleKeyUp(EngineKey key) => inputService.SetKeyState(key, false);
        public void HandleMouseMove(float dx, float dy) => inputService.AddMouseDelta(dx, dy);
        public void HandleMouseScroll(float delta) => inputService.AddScrollDelta(delta);

        public IInputWriter InputWriter => inputService;
        public IInputReader InputReader => inputService;
        public FrameStatistics Statistics => gameLoop.Statistics;
    }
}