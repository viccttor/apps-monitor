---
name: build-e-publicar
description: Compilar, rodar e publicar o Apps Monitor (.NET 8 WinForms). Use ao construir, validar localmente, ou gerar o .exe único de distribuição.
---

# Build e publicação — Apps Monitor

**Especialização:** .NET 8 SDK (`net8.0-windows`) · WinForms (`WinExe`) · publish single-file **self-contained** (`win-x64`). Sem dependências de terceiros.

Rode de dentro de `AppsMonitor/`.

## Compilar / rodar
```bash
dotnet build -c Debug          # espere "0 Aviso(s) / 0 Erro(s)"
dotnet run   -c Debug          # abre a janela real
```
Se `dotnet build` reclamar de arquivo bloqueado (`apphost.exe` em uso), há uma instância aberta:
```bash
taskkill //F //IM AppsMonitor.exe
```

## Publicar o `.exe` único (distribuição)
Self-contained (não exige .NET na máquina alvo). **As flags vão na CLI de propósito** — não no `.csproj`, para não deixar o dev-loop lento.
```bash
dotnet publish AppsMonitor.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o ./publish
```
Resultado: `AppsMonitor/publish/AppsMonitor.exe` (~70 MB, só o `.exe`).

## Checklist ao entregar
1. `dotnet build --no-incremental` → 0/0.
2. Republicar (comando acima).
3. Conferir data do `.exe`: `ls -la --time-style=full-iso ./publish/AppsMonitor.exe` — avise o usuário para rodar **essa** cópia (versões antigas em outras pastas mantêm o comportamento antigo).
