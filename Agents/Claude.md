# Guia do agente — Apps Monitor

> Leia este arquivo **antes de editar**. Ele existe para você não precisar reler a árvore inteira.
> Fonte da verdade: **o código** + [`FUNCIONALIDADES.md`](FUNCIONALIDADES.md) (mapa funcionalidade → arquivo) + o [`README.md`](../README.md) da raiz (visão de usuário).

## O que é
App de desktop **Windows** que garante que executáveis fiquem rodando na **quantidade certa de instâncias**: verifica em intervalo configurável e **abre** o que falta. Encerrar excedente só acontece com **confirmação do usuário** ao reduzir a quantidade.

## Stack
- **C# · .NET 8** (`net8.0-windows`), **WinForms**, `Nullable` + `ImplicitUsings` habilitados.
- Persistência: **System.Text.Json**. Processos: **System.Diagnostics** (`Process`).
- UI **desenhada à mão** (custom `OnPaint`) — **não há designer visual do Visual Studio** nas sessões de agente. Edite os `*.Designer.cs` como código.

## Comandos (rode de `AppsMonitor/`)
```bash
dotnet build -c Debug                 # compilar
dotnet run   -c Debug                 # rodar (abre a janela)
```
Publicar o `.exe` único (self-contained, ~70 MB) — **flags na CLI, de propósito** (não no `.csproj`, p/ manter o dev-loop rápido):
```bash
dotnet publish AppsMonitor.csproj -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o ./publish
```
Saída: `AppsMonitor/publish/AppsMonitor.exe`.

## Mapa de arquivos (`AppsMonitor/`)
| Arquivo | Papel |
|---|---|
| `Program.cs` | Entry point (`Application.Run(new FormMain())`). **Ver aviso abaixo.** |
| `Models/MonitoredApp.cs` | Modelo: nome, caminho, `InstanciasEsperadas`, `Ativo`, flags. |
| `Repositories/AppConfigRepository.cs` | Lê/grava `config.json` (lista de apps). |
| `Repositories/PreferenciasRepository.cs` | `Preferencias` (Tema, MonitorAtivo, IntervaloSegundos) em `prefs.json`. |
| `Services/MonitorService.cs` | **Lógica pura** (sem UI): contar, abrir em cadência, fechar excedente, medir tempo. |
| `Theming/ThemeManager.cs` | Paletas claro/escuro + aplicação recursiva por `Tag`. |
| `Controls/AppItemControl.cs(.Designer.cs)` | Card de cada app (ícone do `.exe`, toggle, ±, remover, badge). |
| `Controls/ToggleSwitch.cs` | Interruptor on/off desenhado. |
| `Controls/SummaryCard.cs` | Cartões do topo (nº apps / ativas / instâncias). |
| `Controls/UiDraw.cs` | Helper de cantos arredondados. |
| `Forms/FormMain.cs(.Designer.cs)` | Tela principal: marca, toolbar, summary, lista, overlays (adicionar/config), loop. |
| `Assets/icon.ico` | Ícone do app (quadrado vermelho + "A"), embutido e usado como `ApplicationIcon`. |

## Onde ficam os dados (fora da pasta do `.exe`)
`C:\ProgramData\AppsMonitor\` → `config.json` (apps), `prefs.json` (preferências), `error.log` (só em erro de carga). Criados no **primeiro save**, não no boot. Trocar o `.exe` **não perde dados**.

## Botões de ajuste (onde mexer para mudar comportamento)
| Ajuste | Local |
|---|---|
| Intervalo entre abrir cada instância | `MonitorService.CadenciaAberturaMs` (const, ms — hoje 3000) |
| Piso do intervalo de verificação | `Math.Max(15, ...)` em `FormMain.ConfigurarMonitorGlobal` **e** `AtualizarStatusMonitor` |
| Presets do intervalo (⚙) | `FormMain._presetsIntervalo` (segundos) |
| Timeout ao encerrar processo | `WaitForExit(3000)` em `MonitorService.FecharExcedente` |
| Cores / tema | `ThemeManager.Escuro` / `ThemeManager.Claro` (marca = `#6B1010`) |
| Layout do card | `AppItemControl.Designer.cs` (posições) + `AppItemControl.OnPaint` (ícone/badge) |
| Layout da tela | `FormMain.Designer.cs` (`ClientSize` 584×581, `AutoScaleMode.None`) |

## Decisões não-óbvias (uma LLM erraria estas)
1. **Contagem por caminho:** `ContarInstancias` só conta processos cujo `MainModule.FileName` == caminho salvo. Em exceção (acesso negado/bitness), **conta assim mesmo** (conservador contra abrir duplicado). `FecharExcedente` faz o **oposto**: em dúvida **não mata** (conservador contra matar algo alheio).
2. **Abertura em cadência:** abre **1 instância a cada `CadenciaAberturaMs`**, sequencial, em thread de fundo. Nunca dispare tudo de uma vez (causa erro em alguns apps).
3. **Encerrar excedente NÃO está no timer.** `Verificar` só **abre**. Fechar sobra acontece só em `FormMain.OnInstanciasAlteradas`, com `MessageBox` de confirmação, encerrando as **mais recentes** (`OrderByDescending` por `StartTime`).
4. **Verificação assíncrona:** `FormMain.ExecutarVerificacao` é `async` + `Task.Run`; a continuação volta à UI thread sozinha (sem `Invoke`). Guarda `_verificando` evita ciclos sobrepostos.
5. **Tema:** `ThemeManager.Aplicar(control)` percorre a árvore e colore por `Tag` (`marca`, `marca-texto`, `marca-muted`, `card`, `muted`, `acento`). Controles custom (`AppItemControl`, `SummaryCard`, `ToggleSwitch`) têm `AplicarTema` próprio e são tratados à parte na recursão.
6. **`AutoScaleMode.None`:** coordenadas são pixels literais. Controles ancorados à direita precisam do painel com `Width` de design correto (=584) senão saem da tela.
7. **Ícone:** gerado por código (recipe abaixo), commitado em `Assets/icon.ico`, embutido como recurso **`AppsMonitor.Assets.icon.ico`** (ver `FormMain.CarregarIcone`) + `<ApplicationIcon>` no `.csproj`.

## ⚠️ Aviso sobre `Program.cs`
`Program.cs` é o entry real. Durante o desenvolvimento deste projeto ele foi usado como **harness temporário** (testes/preview) e depois **restaurado**. Se você fizer isso, **sempre restaure** para:
```csharp
using AppsMonitor.Forms;
namespace AppsMonitor;
static class Program { [STAThread] static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new FormMain()); } }
```
Preferível: ver a skill `testar-monitor` (harness controlado) em vez de improvisar.

## Como verificar mudanças (barato em tokens)
- **UI/design:** renderize offscreen para PNG e leia a imagem — ver skill [`SKILLs/verificacao-visual`](SKILLs/verificacao-visual/SKILL.md). (Sem humano para olhar a janela.)
- **Lógica do monitor** (abrir/contar/fechar): ver skill [`SKILLs/testar-monitor`](SKILLs/testar-monitor/SKILL.md).
- **Build/publish:** ver skill [`SKILLs/build-e-publicar`](SKILLs/build-e-publicar/SKILL.md).

> Estas skills estão em formato portátil (`SKILL.md` com frontmatter). Para o Claude Code carregá-las automaticamente, copie/linke a pasta de cada skill para `.claude/skills/`.

## Recipe: regenerar o ícone
O `Assets/icon.ico` é desenhado por código (quadrado `#6B1010` + "A" branco, tamanhos 16→256). Para mudar: use um harness temporário em `Program.cs` que desenha os bitmaps e escreve o `.ico` (header ICONDIR + PNG por tamanho), salva em `Assets/icon.ico`, e **restaure** o `Program.cs`. Depois `dotnet publish` de novo.

## Regras de ouro
- Rode `dotnet build` após cada mudança; **0 avisos / 0 erros** é o padrão do projeto.
- Não reintroduza o auto-fechamento no timer (decisão #3).
- Mantenha `MonitorService` **sem referência a UI**.
- Ao mexer em cor/tamanho, prefira os "botões de ajuste" acima a espalhar números novos.
