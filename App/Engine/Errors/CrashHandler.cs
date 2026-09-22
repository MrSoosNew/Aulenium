namespace App.Engine.Errors
{
    public static class CrashHandler
    {
        private static Action<string, Exception> displayAction;
        private static bool isHandling;

        public static void RegisterDisplayAction(Action<string, Exception> action)
        {
            displayAction = action;
        }

        public static void Report(string source, Exception ex)
        {
            if (isHandling)
                return;

            isHandling = true;

            try
            {
                displayAction?.Invoke(source, ex);
            }
            finally
            {
                isHandling = false;
            }
        }
    }
}