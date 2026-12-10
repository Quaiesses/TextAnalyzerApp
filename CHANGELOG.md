# История изменений

## [0.3.0] - 2026-12-10
### Добавлено
- Статический анализ: StyleCop.Analyzers, SonarAnalyzer.CSharp, SecurityCodeScan
- XML-документация публичных API, разделение типов по файлам
- Усиленное логирование Serilog (INFO/DEBUG/WARN/ERROR) и обработка исключений
- CI Lint сохраняет `analysis_ci.txt` в артефактах Jenkins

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
