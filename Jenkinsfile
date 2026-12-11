pipeline {
    agent any
    environment {
        PROJECT_NAME = 'TextAnalyzerApp'
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
        DOTNET_CLI_UI_LANGUAGE = 'en'
    }
    stages {
        stage('Checkout') {
            steps {
                echo "Клонирование проекта ${env.PROJECT_NAME}..."
                checkout scm
            }
        }
        stage('Setup') {
            steps {
                echo 'Установка зависимостей...'
                bat 'dotnet --version'
                bat 'dotnet restore TextAnalyzerApp.Tests\\TextAnalyzerApp.Tests.csproj'
            }
        }
        stage('Lint') {
            steps {
                echo 'Static analysis (StyleCop / Sonar / SecurityCodeScan via dotnet build)...'
                bat 'dotnet build TextAnalyzerApp.csproj --no-incremental --configuration Release --verbosity normal > analysis_ci.txt 2>&1'
            }
            post {
                always {
                    archiveArtifacts artifacts: 'analysis_ci.txt', allowEmptyArchive: true
                }
            }
        }
        stage('Test') {
            steps {
                echo 'Запуск тестов...'
                bat 'dotnet test TextAnalyzerApp.Tests\\TextAnalyzerApp.Tests.csproj --configuration Release --verbosity normal'
            }
        }
        stage('Observability Smoke') {
            steps {
                echo 'Проверка Prometheus API и targets (up == 1)...'
                bat 'powershell -NoProfile -ExecutionPolicy Bypass -File scripts\\check_prometheus.ps1'
            }
        }
        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                bat '''
                    if not exist artifacts mkdir artifacts
                    echo Build %BUILD_NUMBER% > artifacts\\build.txt
                '''
                archiveArtifacts artifacts: 'artifacts/**', allowEmptyArchive: true
            }
        }
    }
    post {
        always {
            echo "Pipeline завершён. Номер сборки: ${env.BUILD_NUMBER}"
        }
        success {
            echo 'Все этапы прошли успешно!'
        }
        failure {
            echo 'Один из этапов завершился с ошибкой'
        }
    }
}
