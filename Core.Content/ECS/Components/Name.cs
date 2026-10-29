using Core.ECS;

namespace Core.Content.ECS.Components
{
    public struct Name(string name) : IComponent
    {
        public string EntityName = name;
    }
}