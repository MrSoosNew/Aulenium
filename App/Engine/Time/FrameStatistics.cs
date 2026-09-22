namespace App.Engine.Time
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

        public StatisticsData GetStatistics()
        {
            double slidingSum = 0;
            double slidingMin = double.MaxValue;
            double slidingMax = double.MinValue;

            foreach (var t in slidingFrameTimes)
            {
                slidingSum += t;

                if (t < slidingMin) 
                    slidingMin = t;

                if (t > slidingMax) 
                    slidingMax = t;
            }

            int slidingCount = slidingFrameTimes.Count;
            double slidingAvg = slidingCount > 0 ? slidingSum / slidingCount : 0;
            float slidingFps = slidingAvg > 0 ? (float)(1.0 / slidingAvg) : 0;

            return new StatisticsData
            {
                TotalFrames = totalFrames,
                TotalTimeSec = totalTimeSec,
                GlobalFps = totalTimeSec > 0 ? (float)(totalFrames / totalTimeSec) : 0,

                FrameTimeMinMs = (float)(frameTimeMin * 1000.0),
                FrameTimeMaxMs = (float)(frameTimeMax * 1000.0),
                FrameTimeAvgMs = (float)(frameTimeMean * 1000.0),

                UpdateTimeMinMs = (float)(updateTimeMin * 1000.0),
                UpdateTimeMaxMs = (float)(updateTimeMax * 1000.0),
                UpdateTimeAvgMs = (float)(updateTimeMean * 1000.0),

                RenderTimeMinMs = (float)(renderTimeMin * 1000.0),
                RenderTimeMaxMs = (float)(renderTimeMax * 1000.0),
                RenderTimeAvgMs = (float)(renderTimeMean * 1000.0),

                SlidingFps = slidingFps,
                SlidingFrameTimeAvgMs = (float)(slidingAvg * 1000.0),
                SlidingFrameTimeMinMs = (float)(slidingMin * 1000.0),
                SlidingFrameTimeMaxMs = (float)(slidingMax * 1000.0),
            };
        }

        public void Reset()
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