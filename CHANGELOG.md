# История изменений

## [0.2.0] - 2026-12-10
### Добавлено
- Jenkinsfile с Declarative Pipeline (Checkout, Setup, Lint, Test, Archive)
- CI в Jenkins: сборка .NET, `dotnet test`, артефакт `artifacts/build.txt`
- Интеграция с GitHub webhook (автозапуск pipeline при push)

## [0.1.0] - 2026-11-13
### Добавлено
- Инициализация проекта (TextAnalyzerApp)
- Модули анализа текста через ITextAnalyzer
- Функция логирования (Serilog / LoggingHelper)
- Unit-тесты (xUnit)
