using System.Diagnostics;

namespace App.WorldEditor.Time
{
    public class StopwatchTimeCounter : ITimeCounter
    {
        private readonly Stopwatch stopwatch = new();
        private double lastTime;
        private double deltaTime;
        private double totalTime;

        public void Start()
        {
            stopwatch.Start();
            lastTime = stopwatch.Elapsed.TotalSeconds;
        }

        public void Stop()
        {
            stopwatch.Reset();
            lastTime = stopwatch.Elapsed.TotalSeconds;
        }

        public void Update()
        {
            double now = stopwatch.Elapsed.TotalSeconds;
            deltaTime = now - lastTime;
            lastTime = now;
            totalTime = now;
        }

        public double GetDeltaTime() => deltaTime;
        public double GetTotalTime() => totalTime;
        public double GetElapsedTime() => stopwatch.Elapsed.TotalSeconds;
    }
}