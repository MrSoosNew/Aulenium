namespace Core.Render.Frame
{
    public class FrameStorage
    {
        public List<GeometryCommand> GeometryCommands { get; }

        public List<SpotLightCommand> SpotLightCommands { get; }
        public List<PointLightCommand> PointLightCommands { get; }
        public List<AmbientLightCommand> AmbientLightCommands { get; }
        public List<DirectionalLightCommand> DirectionalLightCommands { get; }

        public List<BackgroundGradientCommand> BackgroundGradientCommands { get; }
        public List<BackgroundPanoramaCommand> BackgroundCubemapCommands { get; }

        public List<DebugCommand> DebugCommands { get; }

        public FrameStorage(
            int initialGeometryCapacity = 512,
            int initialLightCapacity = 64,
            int initialBackgroundCapacity = 16,
            int initialDebugCapacity = 16)
        {
            GeometryCommands = new List<GeometryCommand>(initialGeometryCapacity);

            SpotLightCommands = new List<SpotLightCommand>(initialLightCapacity);
            PointLightCommands = new List<PointLightCommand>(initialLightCapacity);
            AmbientLightCommands = new List<AmbientLightCommand>(initialLightCapacity);
            DirectionalLightCommands = new List<DirectionalLightCommand>(initialLightCapacity);

            BackgroundGradientCommands = new List<BackgroundGradientCommand>(initialBackgroundCapacity);
            BackgroundCubemapCommands = new List<BackgroundPanoramaCommand>(initialBackgroundCapacity);

            DebugCommands = new List<DebugCommand>(initialDebugCapacity);
        }

        public void Clear()
        {
            GeometryCommands.Clear();

            SpotLightCommands.Clear();
            PointLightCommands.Clear();
            AmbientLightCommands.Clear();
            DirectionalLightCommands.Clear();

            BackgroundGradientCommands.Clear();
            BackgroundCubemapCommands.Clear();

            DebugCommands.Clear();
        }
    }
}