using App.TestApp.ECS.Components;
using App.TestApp.ECS.Systems;
using App.TestApp.Inputs;
using App.TestApp.Time;
using Core.ECS.Components;
using Core.ECS.Entities;
using Core.Host;
using Core.Math.Color;
using Core.Math.Quaternions;
using Core.Math.Vectors;
using Engine.ECS.Systems;
using Framework.Host;
using Framework.Host.Extensions;
using Framework.Host.Plugins;

namespace App.TestApp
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
            if (worldPlugin.TryGetWorld("main.wld", out var existingWorld))
            {
                existingWorld.AddSystem(new FreeCameraControlSystem(inputService, priority: 1));
                existingWorld.AddSystem(new TransformSystem(priority: 2));
                existingWorld.AddSystem(new HierarchySystem(priority: 3));
                existingWorld.AddSystem(new CameraSystem(priority: 4));

                worldPlugin.SetActiveWorld("main.wld");
            }
            else
            {
                var world = worldPlugin.CreateWorld("main.wld", "Main");

                worldPlugin.SetActiveWorld("main.wld");

                world.AddSystem(new FreeCameraControlSystem(inputService, priority: 1));
                world.AddSystem(new TransformSystem(priority: 2));
                world.AddSystem(new HierarchySystem(priority: 3));
                world.AddSystem(new CameraSystem(priority: 4));

                CreateCamera(new Vector3(0, 0, 2));

                CreateMeshRenderer(
                    "cube.mesh",
                    "mesh_medium.mat",
                    "basic.shdr",
                    Vector3.Zero,
                    Quaternion.Identity,
                    Vector3.One);

                CreatePanoramaBackground(
                    "background_panorama.mat",
                    "background_panorama.shdr",
                    Vector3.Zero,
                    100);

                CreateAmbientLight(
                    "light_ambient.shdr",
                    Vector3.Zero,
                    ColorHDR.White,
                    1,
                    100);

                worldPlugin.SaveWorld("main.wld", world);
            }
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

        private EntityId CreateCamera(Vector3 position, float fov = 90f, float nearPlane = 0.1f, float farPlane = 100f)
        {
            return worldPlugin.ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new Camera(fov, nearPlane, farPlane))
                .With(new ActiveCamera())
                .With(new CameraController(0, 0, 0.005f, 5f, 2f, 89f))
                .With(new FreeCamera())
                .Build();
        }

        public EntityId CreatePanoramaBackground(string materialKey, string shaderKey, Vector3 position, float range = 10)
        {
            return worldPlugin.ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new MaterialRenderer(materialKey))
                .With(new ShaderRenderer(shaderKey))
                .With(new BackgroundPanoramaRenderer(range))
                .Build();
        }

        public EntityId CreateMeshRenderer(
            string meshKey,
            string materialKey,
            string shaderKey,
            Vector3 position,
            Quaternion rotation,
            Vector3 scale,
            bool castShadow = true)
        {
            var entity = worldPlugin.ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, rotation, scale))
                .With(new MeshRenderer(meshKey))
                .With(new MaterialRenderer(materialKey))
                .With(new ShaderRenderer(shaderKey))
                .Build();

            if (castShadow)
                worldPlugin.ActiveWorld.Database.AddComponent(entity, new ShadowCaster());

            return entity;
        }

        public EntityId CreateAmbientLight(
            string shaderKey,
            Vector3 position,
            ColorHDR color,
            float intensity = 10,
            float range = 10)
        {
            var entity = worldPlugin.ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new ShaderRenderer(shaderKey))
                .With(new AmbientLight(color, intensity, range))
                .Build();

            return entity;
        }

        public void HandleKeyDown(EngineKey key) => inputService.SetKeyState(key, true);
        public void HandleKeyUp(EngineKey key) => inputService.SetKeyState(key, false);
        public void HandleMouseMove(float dx, float dy) => inputService.AddMouseDelta(dx, dy);
        public void HandleMouseScroll(float delta) => inputService.AddScrollDelta(delta);

        public IInputWriter InputWriter => inputService;
        public IInputReader InputReader => inputService;
        public FrameStatistics Statistics => gameLoop.Statistics;
    }
}