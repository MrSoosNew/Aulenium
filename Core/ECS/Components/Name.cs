namespace Core.ECS.Components
{
    public struct Name(string name) : IComponent
    {
        public string EntityName = name;
    }
}