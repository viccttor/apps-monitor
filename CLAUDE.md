# Apps Monitor — contexto para agentes

Monitor de processos **Windows** (desktop): garante que executáveis fiquem rodando na quantidade certa de instâncias; abre o que falta e, com confirmação, encerra excedente.

## Stack
**.NET 8** (`net8.0-windows`) · **WinForms** (UI custom-paint, `WinExe`) · **System.Text.Json** (persistência) · **System.Diagnostics** (`Process`) · **System.Drawing/GDI+** (pintura). Publica `.exe` único **self-contained** (`win-x64`). Sem dependências de terceiros.

## Leia antes de editar (guias de manutenção)
- **[`Agents/Claude.md`](Agents/Claude.md)** — onboarding completo: mapa de arquivos, decisões não-óbvias, "botões de ajuste", gotchas.
- **[`Agents/FUNCIONALIDADES.md`](Agents/FUNCIONALIDADES.md)** — cada funcionalidade → arquivo:método.
- **[`Agents/SKILLs/`](Agents/SKILLs/)** — receitas: `build-e-publicar`, `verificacao-visual`, `testar-monitor` (cada `SKILL.md` traz a especialização de stack).

> Para o Claude Code auto-carregar as skills, copie/linke cada pasta de `Agents/SKILLs/<skill>/` para `.claude/skills/`.

## Comandos essenciais (de `AppsMonitor/`)
```bash
dotnet build -c Debug        # esperado: 0 Aviso(s) / 0 Erro(s)
dotnet run   -c Debug
dotnet publish AppsMonitor.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o ./publish
```

## Regras de ouro (detalhes em `Agents/Claude.md`)
- `MonitorService` **não** referencia UI. O timer **só abre**; encerrar excedente é só via UI **com confirmação**.
- Abertura é **1 instância por `CadenciaAberturaMs`** (sem rajada). Contagem é **por caminho** (`MainModule.FileName`).
- UI é hand-coded (`*.Designer.cs`); **não há designer do VS** — valide visual via skill `verificacao-visual`.
- `Program.cs` é o entry real; se usar como harness temporário, **restaure**.
- Dados em `C:\ProgramData\AppsMonitor\` (`config.json`, `prefs.json`) — fora do `.exe`; trocar o binário não perde dados.
- Padrão do projeto: `dotnet build` sempre **0/0**.
