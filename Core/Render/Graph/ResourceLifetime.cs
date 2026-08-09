namespace Core.Render.Graph
{
    public readonly record struct ResourceLifetime
    {
        public readonly int FirstPass;
        public readonly int LastPass;
        public readonly int FirstWritePass;

        public ResourceLifetime(int firstPass, int lastPass, int firstWritePass)
        {
            FirstPass = firstPass;
            LastPass = lastPass;
            FirstWritePass = firstWritePass;
        }
    }
}