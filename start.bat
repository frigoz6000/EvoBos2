@echo off
echo Starting EvoBos2 EPOS...
echo.
echo Website: http://localhost:5000
echo API:     http://localhost:5000/swagger
echo.

start "EvoBos2 EPOS" cmd /k "cd /d "%~dp0src\ForecourtEPOS.API" && dotnet run --urls http://0.0.0.0:5000"
timeout /t 3 /nobreak >nul
start "" http://localhost:5000
