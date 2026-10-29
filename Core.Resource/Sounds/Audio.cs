namespace Core.Resource.Sounds
{
    public readonly record struct AudioData
    {
        public readonly byte[] Samples;
        public readonly int SampleRate;
        public readonly int Channels;
        public readonly float Duration;
    }

    public class Audio(string key, AudioData data, string fullPath = "") : IResource
    {
        public string Key => key;
        public string FullPath => fullPath;
        public AudioData Data => data;
    }
}