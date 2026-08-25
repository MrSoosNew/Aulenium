using App.Engine.ECS.Components;
using App.Engine.ECS.Systems;
using App.Engine.Inputs;
using App.Engine.Time;
using Content.ECS.Components;
using Core.ECS.Entities;
using Core.ECS.Worlds;
using Core.Host;
using Core.Render.Frame;
using Engine.ECS.Systems;
using Engine.Events;
using Framework.Host;
using Framework.Render.Extensions;
using Framework.Resources.Extensions;
using Math.Color;
using Math.Matrix;
using Math.Quaternions;
using Math.Utilities;
using Math.Vectors;

namespace App
{
    public class Game : IDisposable
    {
        private readonly GameLoop gameLoop;
        private readonly InputService inputService;
        private readonly ITimeService timeService;
        private readonly IEngineHost engineHost;

        public Game(nint windowHandle, int width, int height)
        {
            inputService = new InputService();
            timeService = new TimeService();

            gameLoop = new GameLoop(timeService, Update, Render);
            gameLoop.SetTargetFPS(500);
            gameLoop.SetTargetUpdateRate(60);

            engineHost = new EngineHostBuilder()
                .ConfigureResources(resources =>
                {
                    resources
                        .UseDefaultPaths()
                        .UseDefaultProviders();
                })
                .ConfigureRender(render =>
                {
                    render
                        .UseDirectX11()
                        .UseDefaultCollectors()
                        .UseDefaultRenderGraph()
                        .ConfigureOptions(options =>
                        {
                            options.WindowHandle = windowHandle;
                            options.Width = width;
                            options.Height = height;
                            options.VSync = false;
                        });
                })
                .ConfigureWorld(world =>
                {
                    world
                        .CreateWorld("Тестовый мир", activeWorld =>
                        {
                            activeWorld.AddSystem(new FreeCameraControlSystem(inputService, priority: 1));
                            activeWorld.AddSystem(new TransformSystem(priority: 2));
                            activeWorld.AddSystem(new CameraSystem(priority: 3));
                        })
                        .SetActiveWorld("Тестовый мир");
                })
                .Build();
        }

        public void Initialize()
        {
            try
            {
                engineHost.Initialize();

                CreateScene();
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка инициализации: {ex.Message}", EventCategory.General, "Game.Initialize");
                throw;
            }
        }

        public void Start() => gameLoop.Start();
        public void Stop() => gameLoop.Stop();

        public void Resize(int width, int height)
        {
            try
            {
                engineHost.Resize(width, height);
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка изменения размеров: {ex.Message}", EventCategory.General, "Game.Resize");
                throw;
            }
        }

        private void Update(double deltaTime)
        {
            try
            {
                inputService.Update();
                engineHost.Update((float)deltaTime);
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка обновления: {ex.Message}", EventCategory.General, "Game.Update");
                throw;
            }
        }

        private void Render()
        {
            try
            {
                engineHost.Render();
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Ошибка отрисовки: {ex.Message}", EventCategory.General, "Game.Render");
                throw;
            }
        }

        public void Dispose()
        {
            gameLoop?.Dispose();
            engineHost?.Dispose();
        }

        private IWorld ActiveWorld => engineHost.WorldManager.ActiveWorld;

        private void CreateScene()
        {
            CreateCamera(new Vector3(0, 0, -3));

            CreateMeshRenderer("cube.json", "mesh_rough_material.json", "basic.json", new Vector3(4, 0, -4), new Vector3(0.5f, 10, 0.5f));
            CreateMeshRenderer("cube.json", "mesh_semirough_material.json", "basic.json", new Vector3(-4, 0, -4), new Vector3(0.5f, 10, 0.5f));
            CreateMeshRenderer("cube.json", "mesh_semimetal_material.json", "basic.json", new Vector3(-4, 0, 4), new Vector3(0.5f, 10, 0.5f));
            CreateMeshRenderer("cube.json", "mesh_metal_material.json", "basic.json", new Vector3(4, 0, 4), new Vector3(0.5f, 10, 0.5f));

            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(0, -10, 0), new Vector3(10, 0.5f, 10));
            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(0, 10, 0), new Vector3(10, 0.5f, 10));
            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(-10, 0, 0), new Vector3(0.5f, 10, 10));
            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(10, 0, 0), new Vector3(0.5f, 10, 10));
            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(0, 0, -10), new Vector3(10, 10, 0.5f));
            CreateMeshRenderer("cube.json", "mesh_medium_material.json", "basic.json", new Vector3(0, 0, 10), new Vector3(10, 10, 0.5f));

            //CreatePointLight("light_point.json", new Vector3(0, -4, -2), ColorHDR.Yellow, 1, 40);
            //CreatePointLight("light_point.json", new Vector3(0, -4, 2), ColorHDR.Purple, 1, 40);
            //CreatePointLight("light_point.json", new Vector3(-2, -4, 0), ColorHDR.Green, 1, 40);
            //CreatePointLight("light_point.json", new Vector3(2, -4, 0), ColorHDR.Blue, 1, 40);

            CreateSpotLight("light_spot.json", new Vector3(0, 0, 0), ColorHDR.White, 5, 40);

            CreateAmbientLight("light_ambient.json", ColorHDR.White, 0.05f, 20);

            //CreateGradientBackground("background_gradient.json", Vector3.Zero, ColorHDR.Black, ColorHDR.White, 0.25f, 0, 20);
            CreatePanoramaBackground("background_panorama_material.json", "background_panorama.json", Vector3.Zero, 20);
            
            //CreateDebug("debug.json", DebugMode.Normal);
        }

        public EntityId CreateCamera(
            Vector3 position,
            float fov = 90f,
            float nearPlane = 0.1f,
            float farPlane = 100f)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new Camera(fov, nearPlane, farPlane))
                .With(new CameraState(position, Matrix4x4.Identity, Matrix4x4.Identity, Matrix4x4.Identity))
                .With(new ActiveCamera())
                .With(new CameraController(0, 0, 0.005f, 5f, 2f, 89f))
                .With(new FreeCamera())
                .Build();
        }

        public EntityId CreateMeshRenderer(
            string meshKey,
            string materialKey,
            string shaderKey,
            Vector3 position,
            Vector3 scale,
            bool castShadow = true)
        {
            var entity = ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, scale))
                .With(new WorldTransform(Matrix4x4.Identity))
                .With(new MeshRenderer(meshKey))
                .With(new MaterialRenderer(materialKey))
                .With(new ShaderRenderer(shaderKey))
                .Build();

            if (castShadow)
                ActiveWorld.Database.AddComponent(entity, new ShadowCaster());

            return entity;
        }

        public EntityId CreateAmbientLight(
            string shaderKey,
            ColorHDR color,
            float intensity = 0.1f,
            float range = 10)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(Vector3.Zero, Quaternion.Identity, Vector3.One))
                .With(new AmbientLight(color, intensity, range))
                .With(new ShaderRenderer(shaderKey))
                .Build();
        }

        public EntityId CreatePointLight(
            string shaderKey,
            Vector3 position,
            ColorHDR color,
            float intensity = 1,
            float range = 10)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new PointLight(color, intensity, range))
                .With(new ShaderRenderer(shaderKey))
                .Build();
        }

        public EntityId CreateSpotLight(
            string shaderKey,
            Vector3 position,
            ColorHDR color,
            float intensity = 1,
            float range = 10,
            float innerAngle = 30,
            float outerAngle = 75)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.CreateFromYawPitchRoll(180 * MathUtils.DegToRad, -90 * MathUtils.DegToRad, 0), Vector3.One))
                .With(new SpotLight(color, intensity, range, innerAngle, outerAngle))
                .With(new ShaderRenderer(shaderKey))
                .Build();
        }

        public EntityId CreateGradientBackground(
            string shaderKey,
            Vector3 position,
            ColorHDR bottomColor,
            ColorHDR topColor,
            float smoothness = 1,
            float offset = 0,
            float range = 10)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new ShaderRenderer(shaderKey))
                .With(new BackgroundGradientRenderer(topColor, bottomColor, smoothness, offset, range))
                .Build();
        }

        public EntityId CreatePanoramaBackground(
            string materialKey,
            string shaderKey,
            Vector3 position,
            float range = 10)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Transform(position, Quaternion.Identity, Vector3.One))
                .With(new MaterialRenderer(materialKey))
                .With(new ShaderRenderer(shaderKey))
                .With(new BackgroundPanoramaRenderer(range))
                .Build();
        }

        public EntityId CreateDebug(
            string shaderKey,
            DebugMode mode = DebugMode.Depth)
        {
            return ActiveWorld.CreateEntityWithBuilder()
                .With(new Debug(mode))
                .With(new ShaderRenderer(shaderKey))
                .Build();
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