using App.TestApp.Time;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace App.TestApp
{
    public class GameLoop : IDisposable
    {
        private const uint TimerResolution = 1;
        private const int PauseSleepTime = 100;
        private const double ThreadSleepThreshold = 0.002;
        private const int ThreadJoinTimeout = 1000;
        private const ThreadPriority LoopThreadPriority = ThreadPriority.AboveNormal;
        private const string LoopThreadName = "GameThread";

        private readonly Action<double> updateAction;
        private readonly Action renderAction;
        private readonly Action<Exception> errorCallback;
        private readonly ITimeService timeService;
        private readonly FrameStatistics frameStats;
        private readonly Stopwatch updateStopwatch = new();
        private readonly Stopwatch renderStopwatch = new();

        private double fixedStep;
        private double targetFrameTime;
        private double accumulatorThreshold;
        private Thread gameThread;
        private bool isRunning;
        private bool isPaused;
        private bool timerInitialized;
        private double accumulator;
        private int targetFps = 60;
        private int targetUpdateRate = 60;

        public FrameStatistics Statistics => frameStats;

        public GameLoop(
            ITimeService timeService,
            Action<double> update,
            Action render,
            Action<Exception> onError = null,
            int slidingWindowSize = 120)
        {
            this.timeService = timeService ?? throw new ArgumentNullException(nameof(timeService));
            updateAction = update ?? throw new ArgumentNullException(nameof(update));
            renderAction = render ?? throw new ArgumentNullException(nameof(render));
            errorCallback = onError;

            SyncTargets();
            frameStats = new FrameStatistics(slidingWindowSize);
        }

        public void Start()
        {
            if (isRunning)
                return;

            SetTimerPeriod(TimerResolution);
            timeService.Start();
            isRunning = true;

            gameThread = new Thread(Run)
            {
                Name = LoopThreadName,
                IsBackground = true,
                Priority = LoopThreadPriority
            };
            gameThread.Start();
        }

        public void Stop()
        {
            if (!isRunning)
                return;

            timeService.Stop();
            isRunning = false;

            gameThread?.Join(ThreadJoinTimeout);
        }

        public void Pause()
        {
            if (!isRunning)
                return;

            isPaused = true;
        }

        public void Resume()
        {
            if (!isRunning)
                return;

            isPaused = false;
        }

        public void SetTargetFPS(int targetFps)
        {
            if (targetFps <= 0)
                throw new ArgumentException("Целевой FPS должен быть больше 0", nameof(targetFps));

            if (this.targetFps != targetFps)
            {
                this.targetFps = targetFps;
                SyncTargets();
            }
        }

        public void SetTargetUpdateRate(int targetUpdateRate)
        {
            if (targetUpdateRate <= 0)
                throw new ArgumentException("Частота обновления должна быть больше 0", nameof(targetUpdateRate));

            if (this.targetUpdateRate != targetUpdateRate)
            {
                this.targetUpdateRate = targetUpdateRate;
                SyncTargets();
            }
        }

        public void Dispose()
        {
            Stop();
            ResetTimerPeriod(TimerResolution);
        }

        private void SyncTargets()
        {
            fixedStep = 1.0 / targetUpdateRate;
            targetFrameTime = 1.0 / targetFps;
            accumulatorThreshold = fixedStep * 4;
        }

        private void Run()
        {
            try
            {
                while (isRunning)
                {
                    if (isPaused)
                    {
                        Thread.Sleep(PauseSleepTime);
                        continue;
                    }

                    timeService.Update();
                    accumulator += timeService.GetDeltaTime();

                    if (accumulator > accumulatorThreshold)
                        accumulator %= fixedStep;

                    updateStopwatch.Restart();
                    while (accumulator >= fixedStep)
                    {
                        updateAction(fixedStep);
                        accumulator -= fixedStep;
                    }
                    updateStopwatch.Stop();

                    renderStopwatch.Restart();
                    renderAction();
                    renderStopwatch.Stop();

                    double frameTime = timeService.GetDeltaTime();
                    double updateTime = updateStopwatch.Elapsed.TotalSeconds;
                    double renderTime = renderStopwatch.Elapsed.TotalSeconds;

                    frameStats.Update(frameTime, updateTime, renderTime);

                    WaitForFrame();
                }
            }
            catch (Exception ex)
            {
                isRunning = false;
                errorCallback?.Invoke(ex);
            }
        }

        private void WaitForFrame()
        {
            double frameEndTime = timeService.GetTotalTime() + targetFrameTime;

            while (true)
            {
                double currentTime = timeService.GetElapsedTime();

                if (currentTime >= frameEndTime)
                    break;

                double remaining = frameEndTime - currentTime;

                if (remaining > ThreadSleepThreshold)
                {
                    int sleepMs = (int)(remaining * 1000) - 1;
                    if (sleepMs > 0)
                        Thread.Sleep(sleepMs);
                }
                else
                {
                    Thread.SpinWait(1);
                }
            }
        }

        private void SetTimerPeriod(uint period)
        {
            timeBeginPeriod(period);
            timerInitialized = true;
        }

        private void ResetTimerPeriod(uint period)
        {
            if (timerInitialized)
            {
                timeEndPeriod(period);
                timerInitialized = false;
            }
        }

        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint uPeriod);
        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint uPeriod);
    }
}