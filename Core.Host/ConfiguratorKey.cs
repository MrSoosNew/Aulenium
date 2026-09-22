namespace Core.Host
{
    public readonly record struct ConfiguratorKey<T>(string Key)
    {
        public override string ToString() => Key;
    }
}