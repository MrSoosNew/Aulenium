namespace Core.ECS.Types
{
    public static class ComponentTypeCounter
    {
        private static int counter;

        public static int GetNextId() => Interlocked.Increment(ref counter) - 1;
    }
}