@echo off
setlocal

@REM set clang_path=D:\JetBrains\CLion\bin\clang\win\x64\bin\clang-tidy.exe

if "%~1"=="" (
    echo Usage: preprocess_cl.bat input.cl [output.cl]
    exit /b 1
)

set INPUT=%~1

if "%~2"=="" (
    set OUTPUT=%~dpn1.pre.cl
) else (
    set OUTPUT=%~2
)

set TEMP_OUTPUT=%TEMP%\preprocess_cl_%RANDOM%_%RANDOM%.tmp

clang -E -P -x cl -cl-std=cl2.0 -I kernels "%INPUT%" > "%TEMP_OUTPUT%"

if errorlevel 1 (
    echo Preprocessing failed!
    if exist "%TEMP_OUTPUT%" del "%TEMP_OUTPUT%"
    exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "$lines = Get-Content -LiteralPath '%TEMP_OUTPUT%';" ^
    "$pragmaLine = '#pragma OPENCL EXTENSION all : disable';" ^
    "$startIndex = 0;" ^
    "for ($i = 0; $i -lt $lines.Length; $i++) { if ($lines[$i].Trim() -eq $pragmaLine) { $startIndex = $i + 1; break } }" ^
    "$filtered = if ($startIndex -lt $lines.Length) { $lines[$startIndex..($lines.Length - 1)] } else { @() };" ^
    "Set-Content -LiteralPath '%OUTPUT%' -Value $filtered"

if errorlevel 1 (
    echo Postprocessing failed!
    if exist "%TEMP_OUTPUT%" del "%TEMP_OUTPUT%"
    exit /b 1
)

if exist "%TEMP_OUTPUT%" del "%TEMP_OUTPUT%"

echo Preprocessed: %OUTPUT%
endlocal
