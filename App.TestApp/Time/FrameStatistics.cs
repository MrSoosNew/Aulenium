namespace App.TestApp.Time
{
    public struct StatisticsData
    {
        public long TotalFrames { get; set; }
        public double TotalTimeSec { get; set; }
        public float GlobalFps { get; set; }

        public float FrameTimeMinMs { get; set; }
        public float FrameTimeMaxMs { get; set; }
        public float FrameTimeAvgMs { get; set; }

        public float UpdateTimeMinMs { get; set; }
        public float UpdateTimeMaxMs { get; set; }
        public float UpdateTimeAvgMs { get; set; }

        public float RenderTimeMinMs { get; set; }
        public float RenderTimeMaxMs { get; set; }
        public float RenderTimeAvgMs { get; set; }

        public float SlidingFps { get; set; }
        public float SlidingFrameTimeAvgMs { get; set; }
        public float SlidingFrameTimeMinMs { get; set; }
        public float SlidingFrameTimeMaxMs { get; set; }
    }

    public class FrameStatistics(int slidingWindowSize = 120)
    {
        private readonly object syncLock = new();
        private readonly Queue<double> slidingFrameTimes = new();

        private long totalFrames;
        private double totalTimeSec;

        private double frameTimeMean;
        private double updateTimeMean;
        private double renderTimeMean;

        private double frameTimeMin = double.MaxValue;
        private double frameTimeMax = double.MinValue;
        private double updateTimeMin = double.MaxValue;
        private double updateTimeMax = double.MinValue;
        private double renderTimeMin = double.MaxValue;
        private double renderTimeMax = double.MinValue;

        public void Update(double frameTimeSec, double updateTimeSec, double renderTimeSec)
        {
            lock (syncLock)
            {
                totalFrames++;
                totalTimeSec += frameTimeSec;

                if (frameTimeSec < frameTimeMin) frameTimeMin = frameTimeSec;
                if (frameTimeSec > frameTimeMax) frameTimeMax = frameTimeSec;

                if (updateTimeSec < updateTimeMin) updateTimeMin = updateTimeSec;
                if (updateTimeSec > updateTimeMax) updateTimeMax = updateTimeSec;

                if (renderTimeSec < renderTimeMin) renderTimeMin = renderTimeSec;
                if (renderTimeSec > renderTimeMax) renderTimeMax = renderTimeSec;

                frameTimeMean += (frameTimeSec - frameTimeMean) / totalFrames;
                updateTimeMean += (updateTimeSec - updateTimeMean) / totalFrames;
                renderTimeMean += (renderTimeSec - renderTimeMean) / totalFrames;

                slidingFrameTimes.Enqueue(frameTimeSec);
                if (slidingFrameTimes.Count > slidingWindowSize)
                    slidingFrameTimes.Dequeue();
            }
        }

        public StatisticsData GetStatistics()
        {
            lock (syncLock)
            {
                // Snapshot коллекции внутри lock
                var snapshot = slidingFrameTimes.ToArray();
                long currentTotalFrames = totalFrames;
                double currentTotalTimeSec = totalTimeSec;
                double currentFrameTimeMean = frameTimeMean;
                double currentUpdateTimeMean = updateTimeMean;
                double currentRenderTimeMean = renderTimeMean;
                double currentFrameTimeMin = frameTimeMin;
                double currentFrameTimeMax = frameTimeMax;
                double currentUpdateTimeMin = updateTimeMin;
                double currentUpdateTimeMax = updateTimeMax;
                double currentRenderTimeMin = renderTimeMin;
                double currentRenderTimeMax = renderTimeMax;

                // Работаем со snapshot вне lock
                double slidingSum = 0;
                double slidingMin = double.MaxValue;
                double slidingMax = double.MinValue;

                foreach (var t in snapshot)
                {
                    slidingSum += t;
                    if (t < slidingMin) slidingMin = t;
                    if (t > slidingMax) slidingMax = t;
                }

                int slidingCount = snapshot.Length;
                double slidingAvg = slidingCount > 0 ? slidingSum / slidingCount : 0;
                float slidingFps = slidingAvg > 0 ? (float)(1.0 / slidingAvg) : 0;

                return new StatisticsData
                {
                    TotalFrames = currentTotalFrames,
                    TotalTimeSec = currentTotalTimeSec,
                    GlobalFps = currentTotalTimeSec > 0 ? (float)(currentTotalFrames / currentTotalTimeSec) : 0,

                    FrameTimeMinMs = (float)(currentFrameTimeMin * 1000.0),
                    FrameTimeMaxMs = (float)(currentFrameTimeMax * 1000.0),
                    FrameTimeAvgMs = (float)(currentFrameTimeMean * 1000.0),

                    UpdateTimeMinMs = (float)(currentUpdateTimeMin * 1000.0),
                    UpdateTimeMaxMs = (float)(currentUpdateTimeMax * 1000.0),
                    UpdateTimeAvgMs = (float)(currentUpdateTimeMean * 1000.0),

                    RenderTimeMinMs = (float)(currentRenderTimeMin * 1000.0),
                    RenderTimeMaxMs = (float)(currentRenderTimeMax * 1000.0),
                    RenderTimeAvgMs = (float)(currentRenderTimeMean * 1000.0),

                    SlidingFps = slidingFps,
                    SlidingFrameTimeAvgMs = (float)(slidingAvg * 1000.0),
                    SlidingFrameTimeMinMs = (float)(slidingMin * 1000.0),
                    SlidingFrameTimeMaxMs = (float)(slidingMax * 1000.0),
                };
            }
        }

        public void Reset()
        {
            lock (syncLock)
            {
                totalFrames = 0;
                totalTimeSec = 0;

                frameTimeMean = 0;
                updateTimeMean = 0;
                renderTimeMean = 0;

                frameTimeMin = double.MaxValue;
                frameTimeMax = double.MinValue;
                updateTimeMin = double.MaxValue;
                updateTimeMax = double.MinValue;
                renderTimeMin = double.MaxValue;
                renderTimeMax = double.MinValue;

                slidingFrameTimes.Clear();
            }
        }
    }
}