using Core.ECS.Components;

namespace Core.ECS.Components.Types
{
    public struct Name : IComponent
    {
        public string EntityName;

        public Name(string name)
        {
            EntityName = name;
        }

        public static Name Default()
        {
            return new Name("default");
        }
    }
}