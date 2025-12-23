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

clang -E -P -x cl -cl-std=cl2.0 -I kernels "%INPUT%" > "%OUTPUT%"

if errorlevel 1 (
    echo Preprocessing failed!
    exit /b 1
)

echo Preprocessed: %OUTPUT%
endlocal
