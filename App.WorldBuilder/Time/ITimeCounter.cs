namespace App.WorldEditor.Time
{
    public interface ITimeCounter
    {
        public void Start();
        public void Stop();
        public void Update();
        public double GetElapsedTime();
        public double GetDeltaTime();
        public double GetTotalTime();
    }
}