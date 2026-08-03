using App.Engine.Time;
using Engine.Events;
using System.Runtime.InteropServices;

namespace App
{
    public class GameLoop : IDisposable
    {
        private const uint TimerResolution = 1;              // Разрешение системного таймера (мс)
        private const int PauseSleepTime = 100;              // Время сна при паузе (мс)
        private const double ThreadSleepThreshold = 0.002;   // Минимальное время для Thread.Sleep (сек)
        private const int ThreadJoinTimeout = 1000;          // Таймаут остановки потока (мс)
        private const ThreadPriority LoopThreadPriority = ThreadPriority.AboveNormal;
        private const string LoopThreadName = "GameThread";

        private readonly Action<double> updateAction;
        private readonly Action renderAction;
        private readonly ITimeService timeService;
        private readonly FrameStatistics frameStats;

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

        public GameLoop(ITimeService timeService, Action<double> update, Action render)
        {
            if (timeService == null)
                throw new ArgumentNullException(nameof(timeService), "TimeService не может быть null");

            if (update == null)
                throw new ArgumentNullException(nameof(update), "Update action не может быть null");

            if (render == null)
                throw new ArgumentNullException(nameof(render), "Render action не может быть null");

            this.timeService = timeService;
            updateAction = update;
            renderAction = render;

            SyncTargets();
            frameStats = new FrameStatistics();
        }

        public void Start()
        {
            if (isRunning)
            {
                SystemEventService.Instance.Warning("Игровой цикл уже запущен", EventCategory.General, "GameLoop.Start");
                return;
            }

            try
            {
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

                SystemEventService.Instance.Message($"Игровой цикл запущен (FPS: {targetFps}, Update: {targetUpdateRate})", EventCategory.General, "GameLoop.Start");
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Не удалось запустить игровой цикл: {ex.Message}", EventCategory.General, "GameLoop.Start");
                throw;
            }
        }

        public void Stop()
        {
            if (!isRunning)
            {
                SystemEventService.Instance.Warning("Игровой цикл уже остановлен", EventCategory.General, "GameLoop.Stop");
                return;
            }

            SystemEventService.Instance.Message("Остановка игрового цикла", EventCategory.General, "GameLoop.Stop");

            timeService.Stop();
            isRunning = false;

            if (gameThread != null && gameThread.IsAlive)
            {
                if (!gameThread.Join(ThreadJoinTimeout))
                {
                    SystemEventService.Instance.Warning("Игровой поток не завершился вовремя", EventCategory.General, "GameLoop.Stop");
                }
            }
        }

        public void Pause()
        {
            if (!isRunning)
            {
                SystemEventService.Instance.Warning("Нельзя приостановить остановленный цикл", EventCategory.General, "GameLoop.Pause");
                return;
            }

            isPaused = true;
            SystemEventService.Instance.Message("Игровой цикл приостановлен", EventCategory.General, "GameLoop.Pause");
        }

        public void Resume()
        {
            if (!isRunning)
            {
                SystemEventService.Instance.Warning("Нельзя возобновить остановленный цикл", EventCategory.General, "GameLoop.Resume");
                return;
            }

            isPaused = false;
            SystemEventService.Instance.Message("Игровой цикл возобновлён", EventCategory.General, "GameLoop.Resume");
        }
        public void SetTargetFPS(int targetFps)
        {
            if (targetFps <= 0)
            {
                SystemEventService.Instance.Error($"Некорректный FPS: {targetFps}", EventCategory.General, "GameLoop.SetTargetFPS");
                throw new ArgumentException("Целевой FPS должен быть больше 0", nameof(targetFps));
            }

            if (this.targetFps != targetFps)
            {
                SystemEventService.Instance.Message($"Изменение целевого FPS: {this.targetFps} → {targetFps}", EventCategory.General, "GameLoop.SetTargetFPS");
                this.targetFps = targetFps;
                SyncTargets();
            }
        }

        public void SetTargetUpdateRate(int targetUpdateRate)
        {
            if (targetUpdateRate <= 0)
            {
                SystemEventService.Instance.Error($"Некорректный UpdateRate: {targetUpdateRate}", EventCategory.General, "GameLoop.SetTargetUpdateRate");
                throw new ArgumentException("Частота обновления должна быть больше 0", nameof(targetUpdateRate));
            }

            if (this.targetUpdateRate != targetUpdateRate)
            {
                SystemEventService.Instance.Message($"Изменение частоты обновления: {this.targetUpdateRate} → {targetUpdateRate}", EventCategory.General, "GameLoop.SetTargetUpdateRate");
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
                    {
                        SystemEventService.Instance.Warning($"Accumulator переполнен: {accumulator:F4}, сброс", EventCategory.General, "GameLoop.Run");
                        accumulator %= fixedStep;
                    }

                    while (accumulator >= fixedStep)
                    {
                        updateAction(fixedStep);
                        accumulator -= fixedStep;
                    }

                    renderAction();

                    frameStats.Update(timeService.GetTotalTime());

                    WaitForFrame();
                }
            }
            catch (Exception ex)
            {
                SystemEventService.Instance.Critical($"Критическая ошибка в игровом цикле: {ex.Message}", EventCategory.General, "GameLoop.Run");
                isRunning = false;
                throw;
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