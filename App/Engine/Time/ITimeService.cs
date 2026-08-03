namespace App.Engine.Time
{
    public interface ITimeService
    {
        public void Start();
        public void Stop();
        public void Update();
        public double GetElapsedTime();
        public double GetDeltaTime();
        public double GetTotalTime();
    }
}