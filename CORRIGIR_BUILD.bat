@echo off
echo ================================================
echo CORRIGINDO PROJETO PREVIDENCIA PRIVADA
echo ================================================
echo.

echo [1/6] Deletando banco de dados antigo...
if exist PrevidenciaPrivada.db del /f PrevidenciaPrivada.db
if exist *.mdf del /f *.mdf
if exist *.ldf del /f *.ldf
echo O banco sera recriado automaticamente na proxima execucao
echo.

echo [2/6] Limpando pastas bin e obj...
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj
echo ✓ Pastas limpas

echo.
echo [3/6] Verificando .NET SDK...
dotnet --version
if errorlevel 1 (
    echo ✗ ERRO: .NET SDK não encontrado!
    echo.
    echo Baixe e instale o .NET 8.0 SDK em:
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)
echo ✓ .NET SDK encontrado

echo.
echo [4/6] Restaurando pacotes NuGet...
dotnet restore
if errorlevel 1 (
    echo ✗ ERRO ao restaurar pacotes
    pause
    exit /b 1
)
echo ✓ Pacotes restaurados

echo.
echo [5/6] Compilando projeto...
dotnet build --configuration Debug
if errorlevel 1 (
    echo ✗ ERRO na compilação
    echo.
    echo Veja os erros acima e tente:
    echo 1. Instalar .NET 8.0 SDK
    echo 2. Abrir no Visual Studio e fazer Clean + Rebuild
    pause
    exit /b 1
)
echo ✓ Projeto compilado

echo.
echo [6/6] Executando projeto...
echo IMPORTANTE: O banco de dados sera criado automaticamente!
echo Aguarde o navegador abrir...
echo.
dotnet run
if errorlevel 1 (
    echo ✗ ERRO ao executar
    pause
    exit /b 1
)

echo.
echo ================================================
echo ✓ TUDO PRONTO!
echo ================================================
pause
