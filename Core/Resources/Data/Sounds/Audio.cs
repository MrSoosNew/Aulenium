namespace Core.Resources.Data.Sounds
{
    public readonly record struct AudioData
    {
        public readonly byte[] Samples;
        public readonly int SampleRate;
        public readonly int Channels;
        public readonly float Duration;
    }

    public class Audio(string key, AudioData data) : IResource
    {
        public string Key => key;
        public AudioData Data => data;
    }
}