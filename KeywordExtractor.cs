using System.Text.RegularExpressions;

namespace TextAnalyzerApp
{
    /// <summary>
    /// Извлекает ключевые слова длиной от 6 символов.
    /// </summary>
    public class KeywordExtractor : ITextAnalyzer
    {
        private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

        /// <inheritdoc />
        public string Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "[KeywordExtractor] Текст пуст.";
            }

            var words = Regex.Matches(text, @"\b[а-яёa-z]{6,}\b", RegexOptions.IgnoreCase, RegexTimeout)
                .Cast<Match>()
                .Select(match => match.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(5);

            string keywords = string.Join(", ", words);
            return $"[KeywordExtractor] Ключевые слова: {(string.IsNullOrEmpty(keywords) ? "не найдены" : keywords)}";
        }
    }
}
