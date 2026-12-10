namespace TextAnalyzerApp
{
    /// <summary>
    /// Контракт модуля анализа текста.
    /// </summary>
    public interface ITextAnalyzer
    {
        /// <summary>
        /// Выполняет анализ переданного текста.
        /// </summary>
        /// <param name="text">Исходный текст для анализа.</param>
        /// <returns>Строковый результат работы модуля.</returns>
        string Analyze(string text);
    }
}
