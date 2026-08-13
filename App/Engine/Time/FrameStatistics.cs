namespace App.Engine.Time
{
    public struct StatisticsData
    {
        public float FPS { get; set; }
        public float FrameTimeMs { get; set; }
        public float AverageFrameTimeMs { get; set; }
        public float MinFrameTimeMs { get; set; }
        public float MaxFrameTimeMs { get; set; }

        public override readonly string ToString()
        {
            return $"FPS: {FPS:F1} | Frame: {FrameTimeMs:F2}ms | " +
                   $"Avg: {AverageFrameTimeMs:F2}ms | " +
                   $"Min: {MinFrameTimeMs:F2}ms | Max: {MaxFrameTimeMs:F2}ms";
        }
    }
    public class FrameStatistics
    {
        private readonly Queue<double> frameTimes = new();
        private const int MaxSamples = 60;

        private double lastFrameTime;
        private double currentFrameTime;

        private float fps;
        private float frameTimeMs;
        private float averageFrameTimeMs;
        private float minFrameTimeMs;
        private float maxFrameTimeMs;

        public void Update(double currentTime)
        {
            if (lastFrameTime == 0)
            {
                lastFrameTime = currentTime;
                return;
            }

            currentFrameTime = currentTime - lastFrameTime;
            lastFrameTime = currentTime;

            frameTimes.Enqueue(currentFrameTime);
            if (frameTimes.Count > MaxSamples)
                frameTimes.Dequeue();

            double sum = 0;
            double min = double.MaxValue;
            double max = double.MinValue;

            foreach (var t in frameTimes)
            {
                sum += t;
                if (t < min) min = t;
                if (t > max) max = t;
            }
            averageFrameTimeMs = (float)((sum / frameTimes.Count) * 1000.0);
            minFrameTimeMs = (float)(min * 1000.0);
            maxFrameTimeMs = (float)(max * 1000.0);
            frameTimeMs = (float)(currentFrameTime * 1000.0);
            fps = frameTimes.Count > 0 ? (float)(1.0 / (sum / frameTimes.Count)) : 0;
        }

        public StatisticsData GetStatistics()
        {
            return new StatisticsData
            {
                AverageFrameTimeMs = averageFrameTimeMs,
                MinFrameTimeMs = minFrameTimeMs,
                MaxFrameTimeMs = maxFrameTimeMs,
                FrameTimeMs = frameTimeMs,
                FPS = fps,
            };
        }
    }
}