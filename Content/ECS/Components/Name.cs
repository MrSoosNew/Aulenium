using Core.ECS.Components;

namespace Content.ECS.Components
{
    public struct Name(string name) : IComponent
    {
        public string EntityName = name;
    }
}