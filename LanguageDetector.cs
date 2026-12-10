namespace TextAnalyzerApp
{
    /// <summary>
    /// Определяет предполагаемый язык текста (кириллица / латиница).
    /// </summary>
    public class LanguageDetector : ITextAnalyzer
    {
        /// <inheritdoc />
        public string Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "[LanguageDetector] Текст пуст.";
            }

            bool hasCyrillic = text.Any(character => character >= 'А' && character <= 'я');
            bool hasLatin = text.Any(character =>
                (character >= 'A' && character <= 'Z') || (character >= 'a' && character <= 'z'));

            string language = "Неизвестно";
            if (hasCyrillic && hasLatin)
            {
                language = "Смешанный (Русский / Английский)";
            }
            else if (hasCyrillic)
            {
                language = "Русский";
            }
            else if (hasLatin)
            {
                language = "Английский";
            }

            return $"[LanguageDetector] Предполагаемый язык: {language}";
        }
    }
}
