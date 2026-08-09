using App.Engine.Inputs;
using Engine.Events;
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
        private bool initialized;

        private Error errorWindow;
        private bool isErrorShowing = false;

        private AppMode currentMode = AppMode.Editor;

        public Window()
        {
            InitializeComponent();
            Initialize();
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

                richTextBox_log.Clear();
                richTextBox_stats.Clear();

                statsTimer = new Timer { Interval = 250 };
                statsTimer.Tick += (s, e) => UpdateStats();

                SystemEventService.Instance.OnEvent += OnSystemEventServiceEvent;
            }
            catch (Exception ex)
            {
                HandleFatalException("Window.Initialize", ex);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                if (!initialized)
                {
                    game = new Game(Handle, ClientSize.Width, ClientSize.Height);
                    game.Initialize();
                    game.Start();

                    initialized = true;
                    statsTimer.Start();

                    SetMode(AppMode.Editor);
                }
            }
            catch (Exception ex)
            {
                HandleFatalException("Window.OnLoad", ex);
            }
        }

        private void OnSystemEventServiceEvent(SystemEvent systemEvent)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
                BeginInvoke(new Action(() => ProcessSystemEventUI(systemEvent)));
            else
                ProcessSystemEventUI(systemEvent);
        }

        private void ProcessSystemEventUI(SystemEvent systemEvent)
        {
            AppendLogEvent(systemEvent);

            if (systemEvent.Severity == EventSeverity.Critical && !isErrorShowing)
            {
                isErrorShowing = true;

                try { game?.Stop(); } catch { }

                ShowErrorWindowSafe();
            }
        }

        private void ShowErrorWindowSafe()
        {
            if (errorWindow == null || errorWindow.IsDisposed)
                errorWindow = new Error();

            SystemEventService.Instance.ProcessQueue();
            var criticalEvents = SystemEventService.Instance.GetEventsBySeverity(EventSeverity.Critical);

            foreach (var criticalEvent in criticalEvents)
                errorWindow.AddErrorData(criticalEvent);

            errorWindow.FormClosed -= ErrorWindow_FormClosed;
            errorWindow.FormClosed += ErrorWindow_FormClosed;

            errorWindow.Show(this);
            errorWindow.BringToFront();
            errorWindow.Activate();
        }

        private static void HandleFatalException(string source, Exception ex)
        {
            string detailedMessage = $"[CRASH in {source}]\n{ex.GetType().Name}: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}";

            if (ex.InnerException != null)
                detailedMessage += $"\n\nInner Exception:\n{ex.InnerException.Message}";

            SystemEventService.Instance.Critical(detailedMessage, EventCategory.General, source);
        }


        private void SetMode(AppMode mode)
        {
            if (currentMode == mode) return;
            currentMode = mode;

            if (currentMode == AppMode.Gameplay)
            {
                Cursor.Hide();
                int centerX = ClientSize.Width / 2;
                int centerY = ClientSize.Height / 2;
                Cursor.Position = PointToScreen(new Point(centerX, centerY));

                SystemEventService.Instance.Message("Режим: Gameplay (курсор заблокирован)", EventCategory.Input, "Window.SetMode");
            }
            else
            {
                Cursor.Show();
                SystemEventService.Instance.Message("Режим: Editor (курсор свободен)", EventCategory.Input, "Window.SetMode");
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (game == null) return;

            if (e.KeyCode == Keys.Escape)
            {
                SetMode(currentMode == AppMode.Gameplay ? AppMode.Editor : AppMode.Gameplay);
                e.Handled = true;
                return;
            }

            if (currentMode == AppMode.Editor) return;

            var engineKey = MapKey(e.KeyCode);
            if (engineKey.HasValue)
            {
                game.HandleKeyDown(engineKey.Value);
                e.Handled = true;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (game == null || currentMode == AppMode.Editor) return;

            var engineKey = MapKey(e.KeyCode);
            if (engineKey.HasValue)
            {
                game.HandleKeyUp(engineKey.Value);
                e.Handled = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (game == null || currentMode != AppMode.Gameplay) return;

            int centerX = ClientSize.Width / 2;
            int centerY = ClientSize.Height / 2;

            if (e.X == centerX && e.Y == centerY) return;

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
            if (game == null || currentMode != AppMode.Gameplay) return;

            var delta = e.Delta / 120f;
            game.HandleMouseScroll(delta);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (game == null || currentMode != AppMode.Gameplay) return;

            var engineKey = MapMouseButton(e.Button);
            if (engineKey.HasValue)
                game.HandleKeyDown(engineKey.Value);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (game == null || currentMode != AppMode.Gameplay) return;

            var engineKey = MapMouseButton(e.Button);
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
                HandleFatalException("Window.OnResize", ex);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                statsTimer?.Stop();
                statsTimer?.Dispose();

                SystemEventService.Instance.OnEvent -= OnSystemEventServiceEvent;

                game?.Stop();
                game?.Dispose();

                Cursor.Show();
            }
            catch (Exception ex)
            {
                HandleFatalException("Window.OnFormClosing", ex);
            }

            base.OnFormClosing(e);
        }

        private static EngineKey? MapKey(Keys key)
        {
            return key switch
            {
                Keys.W => EngineKey.W,
                Keys.S => EngineKey.S,
                Keys.A => EngineKey.A,
                Keys.D => EngineKey.D,
                Keys.Space => EngineKey.Space,
                Keys.ControlKey => EngineKey.LeftControl,
                Keys.ShiftKey => EngineKey.LeftShift,
                Keys.E => EngineKey.E,
                _ => null
            };
        }

        private static EngineKey? MapMouseButton(MouseButtons button)
        {
            return button switch
            {
                MouseButtons.Left => EngineKey.LMB,
                MouseButtons.Right => EngineKey.RMB,
                MouseButtons.Middle => EngineKey.CMB,
                _ => null
            };
        }

        private void UpdateStats()
        {
            if (game == null || game.Statistics == null) return;
            var stats = game.Statistics.GetStatistics();

            richTextBox_stats.Text = $"FPS: {stats.FPS:F1} | Frame: {stats.FrameTimeMs:F2}ms \n" +
                                     $"Avg: {stats.AverageFrameTimeMs:F2}ms \n" +
                                     $"Min: {stats.MinFrameTimeMs:F2}ms | Max: {stats.MaxFrameTimeMs:F2}ms";
        }

        private void AppendLogEvent(SystemEvent systemEvent) => AppendLog(systemEvent.ToString(), systemEvent.Severity, systemEvent.Category);

        private void AppendLog(string message, EventSeverity severity, EventCategory category)
        {
            if (richTextBox_log == null || richTextBox_log.IsDisposed) return;

            Color color = SeverityColor(severity);

            richTextBox_log.SelectionStart = richTextBox_log.TextLength;
            richTextBox_log.SelectionLength = 0;
            richTextBox_log.SelectionColor = color;
            richTextBox_log.AppendText(message + Environment.NewLine);

            if (richTextBox_log.Lines.Length > 200)
            {
                int linesToRemove = richTextBox_log.Lines.Length - 200;
                richTextBox_log.Text = string.Join(Environment.NewLine, richTextBox_log.Lines.Skip(linesToRemove));
            }

            richTextBox_log.ScrollToCaret();
        }

        private static Color SeverityColor(EventSeverity severity)
        {
            return severity switch
            {
                EventSeverity.Message => Color.White,
                EventSeverity.Warning => Color.Yellow,
                EventSeverity.Error => Color.Red,
                EventSeverity.Critical => Color.DarkRed,
                _ => Color.White
            };
        }

        private void ErrorWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            isErrorShowing = false;

            if (!IsDisposed)
            {
                Activate();
                Close();
            }
        }
    }
}