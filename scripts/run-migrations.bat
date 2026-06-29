@echo off
REM Script para executar migrations do Fluxo de Caixa (Windows)
REM Uso: run-migrations.bat [lancamento|consolidado|all]

setlocal enabledelayedexpansion

echo ==========================================
echo Fluxo de Caixa - Database Migrations
echo ==========================================
echo.

set MIGRATION_TYPE=%1
if "%MIGRATION_TYPE%"=="" set MIGRATION_TYPE=all

:main
if "%MIGRATION_TYPE%"=="lancamento" goto run_lancamento
if "%MIGRATION_TYPE%"=="consolidado" goto run_consolidado
if "%MIGRATION_TYPE%"=="all" goto run_all
goto usage

:run_lancamento
echo.
echo [^>] Executando migrations para: Lancamento API
dotnet ef database update --project "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj"
if errorlevel 1 goto error
echo [OK] Lancamento API migrations concluídas com sucesso!
goto success

:run_consolidado
echo.
echo [^>] Executando migrations para: ConsolidadoDiario Infra
dotnet ef database update --project "ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj"
if errorlevel 1 goto error
echo [OK] ConsolidadoDiario Infra migrations concluídas com sucesso!
goto success

:run_all
echo.
echo [^>] Executando migrations para: Lancamento API
dotnet ef database update --project "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj"
if errorlevel 1 goto error
echo [OK] Lancamento API migrations concluídas com sucesso!
echo.
echo [^>] Executando migrations para: ConsolidadoDiario Infra
dotnet ef database update --project "ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj"
if errorlevel 1 goto error
echo [OK] ConsolidadoDiario Infra migrations concluídas com sucesso!
goto success

:usage
echo.
echo Uso: %0 [lancamento^|consolidado^|all]
echo.
exit /b 1

:error
echo.
echo [ERROR] Erro ao executar migrations!
exit /b 1

:success
echo.
echo ==========================================
echo Todas as migrations foram executadas!
echo ==========================================
