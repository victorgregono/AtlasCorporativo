@echo off
echo ============================================
echo ?? Iniciando Atlas Corporativo - RAG
echo ============================================
echo.

REM 1. Subir containers
echo ?? 1/4 - Subindo containers Docker...
docker-compose up -d

echo ? Aguardando containers iniciarem...
timeout /t 10 /nobreak > nul

REM 2. Verificar Qdrant
echo ?? 2/4 - Verificando Qdrant...
:check_qdrant
curl -s http://localhost:6333 > nul 2>&1
if errorlevel 1 (
    echo    Aguardando Qdrant...
    timeout /t 2 /nobreak > nul
    goto check_qdrant
)
echo ? Qdrant esta rodando!

REM 3. Verificar Ollama
echo ?? 3/4 - Verificando Ollama...
:check_ollama
curl -s http://localhost:8080 > nul 2>&1
if errorlevel 1 (
    echo    Aguardando Ollama...
    timeout /t 2 /nobreak > nul
    goto check_ollama
)
echo ? Ollama esta rodando!

REM 4. Baixar modelo
echo ?? 4/4 - Baixando modelo Llama 3.2 (1B)...
echo    (Isso pode demorar alguns minutos...)
docker exec ollama-llama ollama pull llama3.2:1b

echo.
echo ============================================
echo ? Tudo pronto! Execute a aplicacao com:
echo    cd AtlasCorporativo
echo    dotnet run
echo ============================================
pause
