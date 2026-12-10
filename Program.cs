using System.IO;
using Newtonsoft.Json;
using Serilog;

namespace TextAnalyzerApp
{
    /// <summary>
    /// Точка входа консольного приложения анализа текста.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Запускает конфигурацию логирования, анализ и сохранение JSON-отчёта.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            Log.Information("=== Запуск системы анализа текста с Serilog и JSON ===");
            LoggingHelper.Info("LoggingHelper активен");

            try
            {
                string sampleText =
                    "Hello world! Это тестовый текст для проверки работы нашей системы анализа. C# и .NET — отличный выбор!";

                var analyzers = new List<ITextAnalyzer>
                {
                    new WordCounter(),
                    new SentimentAnalyzer(),
                    new KeywordExtractor(),
                    new LanguageDetector(),
                };

                var service = new TextAnalysisService(analyzers);
                var results = service.ProcessAll(sampleText);

                string jsonOutput = JsonConvert.SerializeObject(results, Formatting.Indented);
                try
                {
                    File.WriteAllText("analyzers_report.json", jsonOutput);
                    Log.Information("Отчёт успешно сохранён в файл analyzers_report.json");
                }
                catch (IOException ex)
                {
                    Log.Error(ex, "Ошибка записи файла analyzers_report.json");
                }
                catch (UnauthorizedAccessException ex)
                {
                    Log.Error(ex, "Нет доступа для записи analyzers_report.json");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Произошла критическая ошибка во время выполнения программы");
            }
            finally
            {
                Log.CloseAndFlush();
            }

            if (Environment.UserInteractive)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }
}
