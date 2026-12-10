using Serilog;

namespace TextAnalyzerApp
{
    /// <summary>
    /// Оркестрирует запуск всех модулей анализа текста.
    /// </summary>
    public class TextAnalysisService
    {
        private readonly IEnumerable<ITextAnalyzer> _analyzers;

        /// <summary>
        /// Initializes a new instance of the <see cref="TextAnalysisService"/> class.
        /// </summary>
        /// <param name="analyzers">Коллекция анализаторов.</param>
        /// <exception cref="ArgumentNullException">Если коллекция не задана.</exception>
        public TextAnalysisService(IEnumerable<ITextAnalyzer> analyzers)
        {
            _analyzers = analyzers ?? throw new ArgumentNullException(nameof(analyzers));
        }

        /// <summary>
        /// Запускает все анализаторы и возвращает их результаты.
        /// </summary>
        /// <param name="text">Текст для анализа.</param>
        /// <returns>Список строковых результатов.</returns>
        public List<string> ProcessAll(string text)
        {
            string safeText = text ?? string.Empty;
            Log.Information("Начало анализа текста, длина={Length}", safeText.Length);

            if (string.IsNullOrWhiteSpace(safeText))
            {
                Log.Warning("Передан пустой или пробельный текст");
            }

            var results = new List<string>();
            foreach (var analyzer in _analyzers)
            {
                string analyzerName = analyzer.GetType().Name;
                Log.Debug("Запуск анализатора {Analyzer}", analyzerName);

                try
                {
                    string result = analyzer.Analyze(safeText);
                    results.Add(result);
                    Log.Information(
                        "Анализатор {Analyzer} завершён. Результат: {Result}",
                        analyzerName,
                        result);
                }
                catch (ArgumentException ex)
                {
                    Log.Error(ex, "Некорректный аргумент в анализаторе {Analyzer}", analyzerName);
                    results.Add($"[{analyzerName}] Ошибка аргумента: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Log.Error(ex, "Ошибка выполнения анализатора {Analyzer}", analyzerName);
                    results.Add($"[{analyzerName}] Ошибка выполнения: {ex.Message}");
                }
            }

            Log.Information("Анализ завершён, модулей обработано: {Count}", results.Count);
            return results;
        }
    }
}
