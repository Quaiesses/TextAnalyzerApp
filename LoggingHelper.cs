using Serilog;

namespace TextAnalyzerApp
{
    /// <summary>
    /// Вспомогательная обёртка над Serilog для простых INFO/ERROR сообщений.
    /// </summary>
    public static class LoggingHelper
    {
        /// <summary>
        /// Пишет информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Info(string message) => Log.Information(message);

        /// <summary>
        /// Пишет сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void Error(string message) => Log.Error(message);
    }
}
