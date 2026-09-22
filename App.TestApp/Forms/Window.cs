using App.TestApp;
using App.TestApp.Adapters;
using App.TestApp.Errors;
using System.Diagnostics;

using Timer = System.Windows.Forms.Timer;

namespace App
{
    public enum AppMode
    {
        Gameplay, // Курсор скрыт, закреплен в центре, управление камерой
        Editor    // Курсор виден, свободное перемещение, управление UI
    }

    public partial class Window : Form
    {
        private Game game;
        private Timer statsTimer;
        private bool isGameInitialized;
        private Error errorWindow;
        private bool isErrorShowing;

        private AppMode currentMode = AppMode.Editor;

        public Window()
        {
            InitializeComponent();

            CrashHandler.RegisterDisplayAction(DisplayError);

            Application.ThreadException += (s, e) =>
            {
                CrashHandler.Report("UI.ThreadException", e.Exception);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                CrashHandler.Report("AppDomain.UnhandledException", e.ExceptionObject);
            };


            Initialize();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                if (!isGameInitialized)
                {
                    game = new Game(Handle, ClientSize.Width, ClientSize.Height);
                    game.Initialize();
                    game.Start();

                    isGameInitialized = true;
                    statsTimer.Start();

                    SetMode(AppMode.Editor);
                }
            }
            catch (Exception ex)
            {
                CrashHandler.Report("Window.OnLoad", ex);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (game == null) 
                return;

            if (e.KeyCode == Keys.Escape)
            {
                SetMode(currentMode == AppMode.Gameplay ? AppMode.Editor : AppMode.Gameplay);
                e.Handled = true;
                return;
            }

            if (currentMode == AppMode.Editor) 
                return;

            var engineKey = FormKeysAdapter.MapKey(e.KeyCode);
            if (engineKey.HasValue)
            {
                game.HandleKeyDown(engineKey.Value);
                e.Handled = true;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (game == null || currentMode == AppMode.Editor) 
                return;

            var engineKey = FormKeysAdapter.MapKey(e.KeyCode);
            if (engineKey.HasValue)
            {
                game.HandleKeyUp(engineKey.Value);
                e.Handled = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (game == null || currentMode != AppMode.Gameplay) 
                return;

            int centerX = ClientSize.Width / 2;
            int centerY = ClientSize.Height / 2;

            if (e.X == centerX && e.Y == centerY) 
                return;

            int dx = e.X - centerX;
            int dy = e.Y - centerY;

            if (dx != 0 || dy != 0)
            {
                game.HandleMouseMove(dx, dy);
                Cursor.Position = PointToScreen(new Point(centerX, centerY));
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (game == null || currentMode != AppMode.Gameplay) 
                return;

            var delta = e.Delta;
            game.HandleMouseScroll(delta);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (game == null || currentMode != AppMode.Gameplay) 
                return;

            var engineKey = FormKeysAdapter.MapMouseButton(e.Button);
            if (engineKey.HasValue)
                game.HandleKeyDown(engineKey.Value);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (game == null || currentMode != AppMode.Gameplay) 
                return;

            var engineKey = FormKeysAdapter.MapMouseButton(e.Button);
            if (engineKey.HasValue)
                game.HandleKeyUp(engineKey.Value);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            try
            {
                game?.Resize(ClientSize.Width, ClientSize.Height);

                if (currentMode == AppMode.Gameplay)
                {
                    int centerX = ClientSize.Width / 2;
                    int centerY = ClientSize.Height / 2;
                    Cursor.Position = PointToScreen(new Point(centerX, centerY));
                }
            }
            catch (Exception ex)
            {
                CrashHandler.Report("Window.OnResize", ex);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                statsTimer?.Stop();
                statsTimer?.Dispose();

                game?.Stop();
                game?.Dispose();

                Cursor.Show();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка при закрытии: {ex.Message}");
            }

            base.OnFormClosing(e);
        }

        private void Initialize()
        {
            try
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);

                BackColor = Color.Black;
                Text = "Aulenium Engine V1.1";
                Width = 1280;
                Height = 720;
                StartPosition = FormStartPosition.CenterScreen;
                KeyPreview = true;

                richTextBox_stats.Clear();

                statsTimer = new Timer { Interval = 250 };
                statsTimer.Tick += (s, e) => UpdateStats();
            }
            catch (Exception ex)
            {
                CrashHandler.Report("Window.Initialize", ex);
            }
        }

        private void OnGameError(Exception ex)
        {
            if (InvokeRequired)
                Invoke(new Action(() => CrashHandler.Report("GameLoop", ex)));
            else
                CrashHandler.Report("GameLoop", ex);
        }

        private void DisplayError(string source, Exception ex)
        {
            if (isErrorShowing)
                return;

            isErrorShowing = true;

            string detailedMessage = $"CRASH in {source}\n{ex.GetType().Name}: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";

            if (ex.InnerException != null)
                detailedMessage += $"\n\nInner Exception:\n{ex.InnerException.Message}";

            errorWindow ??= new Error();
            errorWindow.SetErrorData(detailedMessage);
            errorWindow.ShowDialog(this);
        }

        private void SetMode(AppMode mode)
        {
            if (currentMode == mode)
                return;

            currentMode = mode;

            if (currentMode == AppMode.Gameplay)
            {
                Cursor.Hide();
                int centerX = ClientSize.Width / 2;
                int centerY = ClientSize.Height / 2;
                Cursor.Position = PointToScreen(new Point(centerX, centerY));
            }
            else
                Cursor.Show();
        }

        private void UpdateStats()
        {
            if (game == null) return;

            var stats = game.Statistics.GetStatistics();

            string statsText =
                 "----[Global]----\n" +
                $"Frames: {stats.TotalFrames}\n" +
                $"Time: {stats.TotalTimeSec:F1}с\n" +
                $"FPS: {stats.GlobalFps:F1}\n" +
                 "----[Frame]-----\n" +
                $"FMin: {stats.FrameTimeMinMs:F2}ms\n" +
                $"FMax: {stats.FrameTimeMaxMs:F2}ms\n" +
                $"FAvg: {stats.FrameTimeAvgMs:F2}ms\n" +
                 "----[Update]----\n" +
                $"UpdMin: {stats.UpdateTimeMinMs:F2}ms\n" +
                $"UpdMax: {stats.UpdateTimeMaxMs:F2}ms\n" +
                $"UpdAvg: {stats.UpdateTimeAvgMs:F2}ms\n" +
                 "----[Render]----\n" +
                $"RnrMin: {stats.RenderTimeMinMs:F2}ms\n" +
                $"RnrMax: {stats.RenderTimeMaxMs:F2}ms\n" +
                $"RnrAng: {stats.RenderTimeAvgMs:F2}ms\n" +
                 "----[Slide]-----\n" +
                $"SldFPS: {stats.SlidingFps:F1}\n" +
                $"SldFMin: {stats.SlidingFrameTimeMinMs:F2}ms\n" +
                $"SldFMax: {stats.SlidingFrameTimeMaxMs:F2}ms\n" +
                $"SldFAng: {stats.SlidingFrameTimeAvgMs:F2}ms\n";

            richTextBox_stats.Text = statsText;
        }
    }
}