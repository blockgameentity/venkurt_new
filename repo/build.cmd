@echo off
setlocal enabledelayedexpansion

:: Check if winget is installed
call :check_command winget
if %errorlevel%==0 (
    echo winget is not installed. Please install it from https://github.com/microsoft/winget-cli/releases
    exit /b 1
) else (
    echo winget is installed.
)

:: Check if .NET SDK is installed
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo .NET SDK is not installed. Installing .NET SDK...
    winget install -e --id Microsoft.DotNet.SDK.9
    if %errorlevel% neq 0 (
        echo Failed to install .NET SDK. Exiting.
        exit /b 1
    )
) else (
    echo .NET SDK is installed.
)

:: Check if dotnet-script is installed
dotnet-script --version >nul 2>&1
if %errorlevel% neq 0 (
    echo dotnet-script is not installed. Installing dotnet-script...
    dotnet tool install -g dotnet-script
    if %errorlevel% neq 0 (
        echo Failed to install dotnet-script. Exiting.
        exit /b 1
    )
) else (
    echo dotnet-script is installed.
)

echo All required components are installed.

echo Running build script...

cd venkurt
dotnet publish -r win-x64 -c Release

exit /b 0

:: Function to check if a command exists
:check_command
for /f "delims=" %%A in ('where %1 2^>nul') do set cmd_path=%%A
if defined cmd_path (
    exit /b 1
) else (
    exit /b 0
)