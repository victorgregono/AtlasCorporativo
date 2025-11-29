#!/bin/bash

echo "?? Iniciando Atlas Corporativo - RAG"
echo "================================================"
echo ""

# 1. Subir containers
echo "?? 1/4 - Subindo containers Docker..."
docker-compose up -d

echo "? Aguardando containers iniciarem..."
sleep 10

# 2. Verificar se Qdrant está pronto
echo "?? 2/4 - Verificando Qdrant..."
until curl -s http://localhost:6333 > /dev/null; do
    echo "   Aguardando Qdrant..."
    sleep 2
done
echo "? Qdrant está rodando!"

# 3. Verificar se Ollama está pronto
echo "?? 3/4 - Verificando Ollama..."
until curl -s http://localhost:8080 > /dev/null; do
    echo "   Aguardando Ollama..."
    sleep 2
done
echo "? Ollama está rodando!"

# 4. Baixar modelo Llama
echo "?? 4/4 - Baixando modelo Llama 3.2 (1B)..."
docker exec ollama-llama ollama pull llama3.2:1b

echo ""
echo "? Tudo pronto! Execute a aplicação com:"
echo "   cd AtlasCorporativo"
echo "   dotnet run"
echo ""
