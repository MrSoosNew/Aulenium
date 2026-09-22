namespace Core.Host
{
    public interface IEnginePlugin
    {
        string Name { get; }
        IReadOnlyCollection<string> RequiredServiceKeys { get; }
        IReadOnlyCollection<string> ProvidedServiceKeys { get; }

        void Configure(IEngineConfigurator config);
        void Initialize(IEngineHost engine);
        void Shutdown();
    }
}