---
name: testar-monitor
description: Testar a lógica (.NET 8) do MonitorService — abrir em cadência, contar por caminho, fechar excedente — usando um processo-cobaia descartável. Use ao alterar qualquer coisa em Services/MonitorService.cs.
---

# Testar o MonitorService

**Especialização:** .NET 8 (`net8.0-windows`) · **System.Diagnostics** (`Process`, `GetProcessesByName`, `MainModule.FileName`, `StartTime`, `Kill`) · lógica pura, sem WinForms.

`MonitorService` é lógica pura e testável sem GUI. Para testar abrir/contar/fechar você precisa de um **processo-cobaia** controlável (nunca use apps reais do usuário).

## 1) Criar o "sleeper" (WinExe invisível que só dorme)
Crie fora do repo (ex.: no diretório de scratchpad da sessão), pois é descartável.

`sleeper/sleeper.csproj`:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>
</Project>
```
`sleeper/Program.cs`:
```csharp
System.Threading.Thread.Sleep(120000); // dorme 2 min e sai (sem janela)
```
Build: `dotnet build -c Release` → use o caminho de `bin/Release/net8.0-windows/sleeper.exe`.

## 2) Padrão de teste (harness temporário no `Program.cs`)
> ⚠️ **Restaure o `Program.cs`** ao final (ver `Agents/Claude.md`). Sempre **mate os sleepers** no fim.

```csharp
using System.Diagnostics;
using AppsMonitor.Models;
using AppsMonitor.Services;

const string Sleeper = @"<...>\sleeper\bin\Release\net8.0-windows\sleeper.exe";
void MatarSleepers() { foreach (var p in Process.GetProcessesByName("sleeper")) { try { p.Kill(); p.WaitForExit(2000);} catch {} finally { p.Dispose(); } } }

MatarSleepers();
var service = new MonitorService();
var app = new MonitoredApp { Nome="sleeper", CaminhoExecutavel=Sleeper, InstanciasEsperadas=4, Ativo=true };

// Abrir: 1 a cada CadenciaAberturaMs. Verificar() abre até o alvo (pode demorar cadência*(n-1)).
var vr = service.Verificar([app]);           // vr.Resultados[0].InstanciasAbertas / .Estado ; vr.TempoChecagemMs
// Contar por caminho:
int rodando = service.ContarEmExecucao(Sleeper);
// Fechar excedente (mais recentes primeiro) — estático:
int fechadas = MonitorService.FecharExcedente(Sleeper, 2);

MatarSleepers();
// grave o resultado num arquivo do scratchpad e leia (WinExe não imprime bem no console)
```

## Verdades esperadas (regressão)
- Faltando N: `Verificar` abre 1 por vez (com `CadenciaAberturaMs` entre cada); ao atingir, `Estado == Ok`, `InstanciasAbertas == 0`.
- Com excedente: `Verificar` **não fecha** (só reporta `Ok`). Fechar é `FecharExcedente`, que encerra os **mais recentes** e nunca um processo de caminho não confirmável.
- `ContarEmExecucao` conta só o caminho exato (ignora homônimos de outras pastas).

## Dica
Para acelerar testes de cadência, reduza `CadenciaAberturaMs` temporariamente — mas **não commite** o valor de teste (o padrão do projeto está documentado em `Agents/Claude.md`).
