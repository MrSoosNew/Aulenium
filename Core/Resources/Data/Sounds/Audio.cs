namespace Core.Resources.Data.Sounds
{
    public class Audio
    {
        public string Key { get; set; }
        public byte[] Samples { get; set; }
        public int SampleRate { get; set; }
        public int Channels { get; set; }
        public float Duration { get; set; }
    }
}