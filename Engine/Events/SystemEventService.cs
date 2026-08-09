using Math.Utilities;
using System.Collections.Concurrent;

namespace Engine.Events
{
    public enum EventSeverity
    {
        Message,
        Warning,
        Error,
        Critical
    }

    public enum EventCategory
    {
        General,
        Rendering,
        ECS,
        Input,
        Resources,
        Physics
    }

    public readonly record struct SystemEvent
    {
        public readonly EventSeverity Severity;
        public readonly EventCategory Category;
        public readonly string Message;
        public readonly DateTime Timestamp;
        public readonly string Source;

        public SystemEvent(EventSeverity severity, EventCategory category, string message, DateTime timestamp, string source)
        {
            Severity = severity;
            Category = category; 
            Message = message;
            Timestamp = timestamp;
            Source = source;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss.ff}] [{Severity}] [{Category}] [{Source}] {Message}";
        }
    }

    public sealed class SystemEventService
    {
        private static readonly Lazy<SystemEventService> lazyInstance = new(() => new SystemEventService());
        private readonly ConcurrentQueue<SystemEvent> events = new();
        private readonly List<SystemEvent> eventHistory = [];
        private readonly Lock historyLock = new();
        private readonly int maxHistory;
        private volatile bool hasError = false;
        private volatile bool hasCritical = false;

        public event Action<SystemEvent> OnEvent;
        public bool HasError => hasError;
        public bool HasCritical => hasCritical;
        public static SystemEventService Instance => lazyInstance.Value;

        private SystemEventService(int maxHistory = 1024)
        {
            this.maxHistory = maxHistory;
        }

        public void Message(string message, EventCategory category = EventCategory.General, string source = null)
            => Raise(EventSeverity.Message, message, category, source);

        public void Warning(string message, EventCategory category = EventCategory.General, string source = null)
            => Raise(EventSeverity.Warning, message, category, source);

        public void Error(string message, EventCategory category = EventCategory.General, string source = null)
            => Raise(EventSeverity.Error, message, category, source);

        public void Critical(string message, EventCategory category = EventCategory.General, string source = null)
            => Raise(EventSeverity.Critical, message, category, source);

        public void ProcessQueue()
        {
            while (events.TryDequeue(out var evt))
            {
                lock (historyLock)
                {
                    eventHistory.Add(evt);
                    if (eventHistory.Count > maxHistory)
                        eventHistory.RemoveAt(0);
                }
            }
        }

        public List<SystemEvent> GetAllEvents()
        {
            lock (historyLock)
            {
                return [.. eventHistory];
            }
        }

        public List<SystemEvent> GetEventsBySeverity(EventSeverity severity)
        {
            lock (historyLock)
            {
                return [.. eventHistory.Where(e => e.Severity == severity)];
            }
        }

        public List<SystemEvent> GetRecentEvents(int count)
        {
            lock (historyLock)
            {
                return [.. eventHistory.TakeLast((int)MathUtils.Min(count, eventHistory.Count))];
            }
        }

        public void Clear()
        {
            lock (historyLock)
            {
                eventHistory.Clear();
            }
            hasError = false;
            hasCritical = false;
        }

        private void Raise(
            EventSeverity severity, 
            string message,
            EventCategory category,
            string source = null)
        {
            var evt = new SystemEvent(severity, category, message, DateTime.Now, source ?? "Unknown");

            if (severity == EventSeverity.Error) hasError = true;
            if (severity == EventSeverity.Critical) hasCritical = true;

            events.Enqueue(evt);
            OnEvent?.Invoke(evt);
        }
    }
}