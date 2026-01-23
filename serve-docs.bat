@echo off
REM Batch script to generate and serve documentation
REM Usage: serve-docs.bat [port] [solution]

setlocal enabledelayedexpansion

REM Default values
set PORT=8000
set SOLUTION=IgdrasilEngine.sln

REM Parse arguments
if not "%1"=="" (set PORT=%1)
if not "%2"=="" (set SOLUTION=%2)

REM Check if solution exists
if not exist "%SOLUTION%" (
    echo.
    echo ERROR: Solution file not found: %SOLUTION%
    echo.
    echo Usage: serve-docs.bat [port] [solution]
    echo   port     - Port number (default: 8000^)
    echo   solution - Path to .sln file (default: IgdrasilEngine.sln^)
    echo.
    echo Examples:
    echo   serve-docs.bat
    echo   serve-docs.bat 3000
    echo   serve-docs.bat 8080 MyProject.sln
    echo.
    exit /b 1
)

echo.
echo Generating documentation and starting server...
echo.

dotnet run --project GuidingTurtle -- "%SOLUTION%" --serve --port %PORT%

if errorlevel 1 (
    echo.
    echo ERROR: Documentation generation failed
    echo.
    exit /b 1
)

endlocal
