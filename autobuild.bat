@echo off
title AutoBuild - SaxoniaTech
color 0A
echo ========================================
echo   AUTO BUILD - SAXONIA TECH APP
echo ========================================
echo.
echo O script vai recompilar automaticamente
echo Pressione CTRL+C para parar
echo.

:loop
echo [%time%] - Compilando e instalando...
dotnet build -t:Run -f net8.0-android > nul
echo [%time%] - Aguardando 5 segundos...
timeout /t 5 /nobreak > nul
goto loop