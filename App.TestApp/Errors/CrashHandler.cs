namespace App.TestApp.Errors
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
            TryInvoke(source, ex);
        }

        public static void Report(string source, object exceptionObject)
        {
            if (exceptionObject is Exception ex)
            {
                TryInvoke(source, ex);
            }
            else
            {
                var fallback = new InvalidOperationException($"Неизвестный тип исключения: {exceptionObject?.GetType()?.Name ?? "null"}");

                TryInvoke(source, fallback);
            }
        }

        private static void TryInvoke(string source, Exception ex)
        {
            if (isHandling)
                return;

            isHandling = true;

            try
            {
                displayAction?.Invoke(source, ex);
            }
            catch
            {

            }
            finally
            {
                isHandling = false;
            }
        }
    }
}