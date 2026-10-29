using Core.Content.ECS.Components;
using Core.ECS;
using Core.Host;
using Core.Math.Color;
using Core.Math.Quaternions;
using Core.Math.Vectors;
using Core.Resource.Environments;

namespace Framework.Host.Plugins;

public class PrimitivesPlugin : PluginBase
{
    internal PrimitivesPlugin(List<Action<IEngineConfigurator>> configActions) : base(configActions)
    {

    }

    public override string Name => "Primitives";

    public override IReadOnlyCollection<string> RequiredServiceKeys => [];
    public override IReadOnlyCollection<string> ProvidedServiceKeys => [];

    public override void Initialize(IEngineHost engine) { }
    public override void Shutdown() { }

    public EntityId CreateCube(World world, Vector3 position)
    {
        return CreateMeshRenderer(world, "cube.mesh", position);
    }

    public EntityId CreateSphere(World world, Vector3 position)
    {
        return CreateMeshRenderer(world, "sphere.mesh", position);
    }

    public EntityId CreatePlane(World world, Vector3 position)
    {
        return CreateMeshRenderer(world, "plane.mesh", position);
    }

    public EntityId CreateDirectionalLight(World world, Vector3 position, Vector3 direction)
    {
        return CreateDirectionalLight(world, position, direction, ColorHDR.White, 1f);
    }

    public EntityId CreateSpotLight(World world, Vector3 position, Vector3 direction)
    {
        return CreateSpotLight(world, position, direction, ColorHDR.White, 10f, 30f, 1f);
    }

    public EntityId CreatePointLight(World world, Vector3 position)
    {
        return CreatePointLight(world, position, ColorHDR.White, 1f);
    }

    public EntityId CreateAmbientLight(World world, Vector3 position)
    {
        return CreateAmbientLight(world, position, ColorHDR.White, 1f);
    }

    public EntityId CreateCamera(World world, Vector3 position)
    {
        return CreateCamera(world, position, 60f, 0.1f, 1000f);
    }

    public EntityId CreateActiveCamera(World world, Vector3 position)
    {
        return CreateActiveCamera(world, position, 60f, 0.1f, 1000f);
    }

    public EntityId CreatePanoramaBackground(
        World world,
        Vector3 position)
    {
        return CreatePanoramaBackground(world, position, 1000f);
    }

    public EntityId CreateGradientBackground(
        World world,
        Vector3 position)
    {
        return CreateGradientBackground(world, position, ColorHDR.White, ColorHDR.Black);
    }

    public EntityId CreateMeshRenderer(
        World world,
        string meshKey,
        Vector3 position,
        Quaternion rotation = default,
        Vector3 scale = default,
        string materialKey = "mesh_medium.mat",
        string shaderKey = "basic.shdr",
        bool castShadow = true)
    {
        if (rotation == default)
            rotation = Quaternion.Identity;

        if (scale == default)
            scale = Vector3.One;

        var entity = world.CreateEntityWithBuilder()
            .With(new Transform(position, rotation, scale))
            .With(new MeshRenderer(meshKey))
            .With(new MaterialRenderer(materialKey))
            .With(new ShaderRenderer(shaderKey))
            .Build();

        if (castShadow)
            world.Database.AddComponent(entity, new ShadowCaster());

        return entity;
    }

    public EntityId CreatePanoramaBackground(
        World world,
        Vector3 position,
        float range = 1000f,
        string materialKey = "background_panorama.mat",
        string shaderKey = "background_panorama.shdr")
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new MaterialRenderer(materialKey))
            .With(new BackgroundPanoramaRenderer(range))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreateGradientBackground(
        World world,
        Vector3 position,
        ColorHDR topColor,
        ColorHDR bottomColor,
        float range = 1000f,
        string shaderKey = "background_gradient.shdr",
        float smoothness = 0.5f,
        float offset = 0f)
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new BackgroundGradientRenderer(topColor, bottomColor, smoothness, offset, range))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreateDirectionalLight(
        World world,
        Vector3 position,
        Vector3 direction,
        ColorHDR color,
        float intensity = 1f,
        float range = 1000f,
        string shaderKey = "light_directional.shdr")
    {
        var rotation = Quaternion.CreateFromLookAt(direction.Normalized(), Vector3.Up);

        return world.CreateEntityWithBuilder()
            .With(new Transform(position, rotation, Vector3.One))
            .With(new DirectionalLight(color, intensity, range))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreateSpotLight(
        World world,
        Vector3 position,
        Vector3 direction,
        ColorHDR color,
        float innerAngle = 10f,
        float outerAngle = 30f,
        float intensity = 1f,
        float range = 1000f,
        string shaderKey = "light_spot.shdr")
    {
        var rotation = Quaternion.CreateFromLookAt(direction.Normalized(), Vector3.Up);

        return world.CreateEntityWithBuilder()
            .With(new Transform(position, rotation, Vector3.One))
            .With(new SpotLight(color, intensity, range, innerAngle, outerAngle))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreatePointLight(
        World world,
        Vector3 position,
        ColorHDR color,
        float intensity = 1f,
        float range = 1000f,
        string shaderKey = "light_point.shdr")
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new PointLight(color, intensity, range))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreateAmbientLight(
        World world,
        Vector3 position,
        ColorHDR color,
        float intensity = 1f,
        float range = 1000f,
        string shaderKey = "light_ambient.shdr")
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new AmbientLight(color, intensity, range))
            .With(new ShaderRenderer(shaderKey))
            .Build();
    }

    public EntityId CreateCamera(
        World world,
        Vector3 position,
        float fov = 60f,
        float nearPlane = 0.1f,
        float farPlane = 1000f)
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new Camera(fov, nearPlane, farPlane))
            .Build();
    }

    public EntityId CreateActiveCamera(
        World world,
        Vector3 position,
        float fov = 60f,
        float nearPlane = 0.1f,
        float farPlane = 1000f)
    {
        return world.CreateEntityWithBuilder()
            .With(new Transform(position, Quaternion.Identity, Vector3.One))
            .With(new Camera(fov, nearPlane, farPlane))
            .With(new ActiveCamera())
            .Build();
    }
}