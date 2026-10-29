namespace App.WorldEditor.Editor.Models
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public struct LogModel(DateTime timestamp, LogLevel level, string message)
    {
        public DateTime Timestamp = timestamp;
        public LogLevel Level = level;
        public string Message = message;
    }
}