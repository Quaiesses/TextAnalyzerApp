namespace TextAnalyzerApp
{
    /// <summary>
    /// Подсчитывает количество слов в тексте.
    /// </summary>
    public class WordCounter : ITextAnalyzer
    {
        /// <inheritdoc />
        public string Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "[WordCounter] Текст пуст.";
            }

            int wordCount = text.Split(
                    new[] { ' ', '\n', '\r', '\t', '.', ',', '!', '?' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Length;

            return $"[WordCounter] Количество слов в тексте: {wordCount}";
        }
    }
}
