namespace TextAnalyzerApp
{
    /// <summary>
    /// Определяет тональность текста по ключевым словам.
    /// </summary>
    public class SentimentAnalyzer : ITextAnalyzer
    {
        /// <inheritdoc />
        public string Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "[SentimentAnalyzer] Текст пуст.";
            }

            string lowerText = text.ToLowerInvariant();
            bool isPositive = lowerText.Contains("отличн")
                || lowerText.Contains("хорош")
                || lowerText.Contains("рад")
                || lowerText.Contains("лучш");
            bool isNegative = lowerText.Contains("плох")
                || lowerText.Contains("ужас")
                || lowerText.Contains("проблем");
            int positiveScore = isPositive ? 1 : 0;
            int negativeScore = isNegative ? 1 : 0;

            string sentiment = "Нейтральная";
            if (positiveScore > negativeScore)
            {
                sentiment = "Позитивная";
            }
            else if (negativeScore > positiveScore)
            {
                sentiment = "Негативная";
            }

            return $"[SentimentAnalyzer] Тональность текста: {sentiment}";
        }
    }
}
