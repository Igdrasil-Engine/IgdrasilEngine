#!/usr/bin/env pwsh

<#
.SYNOPSIS
Запускает статический сервер для просмотра документации

.DESCRIPTION
Простой скрипт для запуска встроенного статического сервера GuidingTurtle
для просмотра сгенерированной документации

.PARAMETER Path
Путь к папке с документацией (по умолчанию ./docs/generated)

.PARAMETER Port
Порт для запуска сервера (по умолчанию 8000)

.PARAMETER Generate
Генерирует документацию перед запуском сервера

.EXAMPLE
./serve-docs.ps1
Запускает сервер на localhost:8000 с документацией из ./docs/generated

.EXAMPLE
./serve-docs.ps1 -Path ./docs/test -Port 3000
Запускает сервер на localhost:3000 с документацией из ./docs/test

.EXAMPLE
./serve-docs.ps1 -Generate
Генерирует документацию и запускает сервер
#>

param(
    [string]$Path = "docs/generated",
    [int]$Port = 8000,
    [switch]$Generate,
    [string]$Config = "guidingturtle.yml",
    [switch]$Clean
)

$ErrorActionPreference = "Stop"

# Проверяем, существует ли папка с документацией
if (-not (Test-Path $Path)) {
    if (-not $Generate) {
        Write-Host "❌ Documentation directory not found: $Path" -ForegroundColor Red
        Write-Host ""
        Write-Host "Use -Generate flag to generate documentation first:" -ForegroundColor Yellow
        Write-Host "  ./serve-docs.ps1 -Generate" -ForegroundColor Green
        exit 1
    }
}

# Генерируем документацию если требуется
if ($Generate) {
    Write-Host "📋 Generating documentation..." -ForegroundColor Cyan
    Write-Host ""
    
    $slnFile = Get-Item "*.sln" -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $slnFile) {
        Write-Host "❌ No .sln file found in current directory" -ForegroundColor Red
        exit 1
    }
    
    $args = @($slnFile.FullName)
    
    if (Test-Path $Config) {
        $args += @("-c", $Config)
    }
    
    $args += @("-o", $Path)
    
    if ($Clean) {
        $args += "--clean"
    }
    
    dotnet run --project GuidingTurtle -- @args
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Documentation generation failed" -ForegroundColor Red
        exit 1
    }
    
    Write-Host ""
}

# Проверяем окончательно что папка существует
if (-not (Test-Path $Path)) {
    Write-Host "❌ Documentation directory not found: $Path" -ForegroundColor Red
    exit 1
}

Write-Host "🌐 Starting documentation server..." -ForegroundColor Cyan
Write-Host ""

# Запускаем сервер
$serverUrl = "http://localhost:$Port"
Write-Host "📖 Open your browser: $serverUrl" -ForegroundColor Green
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""

# Пытаемся открыть браузер
try {
    Start-Process $serverUrl
} catch {
    # Игнорируем ошибки
}

# Запускаем встроенный сервер Python
python -m http.server $Port --directory $Path
