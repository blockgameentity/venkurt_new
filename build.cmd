@echo off

echo Checking if Go is installed...
go version >nul 2>&1
if %ERRORLEVEL% equ 0 (
	echo Go is installed! Building builder...
	goto :build
)

echo Checking if Scoop is installed...
where scoop >nul 2>&1
if %ERRORLEVEL% neq 0 (
	echo Scoop is not installed. Installing Scoop...
	powershell -Command "Set-ExecutionPolicy RemoteSigned -Scope CurrentUser -Force; iex (New-Object System.Net.WebClient).DownloadString('https://get.scoop.sh')"
    	if %ERRORLEVEL% neq 0 (
       	 	echo Failed to install Scoop. Exiting.
        	goto :end
    	)
    	echo Scoop installed successfully.
)

echo Installing Go with Scoop...
scoop install go
if %ERRORLEVEL% neq 0 (
    echo Failed to install Go. Exiting.
    goto :end
)

echo Refreshing environment variables...
powershell -Command "[System.Environment]::SetEnvironmentVariable('PATH', $env:PATH + ';' + (scoop which go).Replace('go.exe', ''), 'User')"

go version >nul 2>&1
if %ERRORLEVEL% equ 0 (
    echo Go installed successfully!
    goto :build
) else (
    echo Go installation failed.
)

:end
pause

:build
cd builder
go build
cd ..
.\builder\builder.exe