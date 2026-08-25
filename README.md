# Apps Monitor

> Monitor de processos para Windows que **garante que suas aplicações fiquem sempre rodando na quantidade certa de instâncias** — e, se faltar, abre o que estiver faltando automaticamente.

Aplicação de desktop simples e direta: você cadastra os executáveis que quer manter no ar, define quantas instâncias cada um deve ter, e o Apps Monitor verifica periodicamente e **repõe as instâncias que faltarem**.

*Atos Capital — Serviços Financeiros · v2.0*

---

## ✨ Funcionalidades

- **Lista de aplicações monitoradas** — cada app com nome, caminho do executável e status.
- **Verificação automática** em intervalo configurável (padrão 60s) — conta as instâncias abertas de cada app.
- **Auto-abertura de instâncias** — se houver menos que o esperado, abre o que falta **uma a uma, com intervalo entre cada abertura** (evita rajada simultânea que faz alguns apps darem erro).
- **Encerrar excedente ao reduzir** — se ao reduzir a quantidade sobrarem instâncias além do novo valor, o app **pergunta** e, com sua confirmação, encerra as sobras, preferindo as **mais recentes** (preserva as que rodam há mais tempo).
- **Ícone de cada app** — o card mostra o ícone do próprio executável (com fallback para a inicial do nome quando o `.exe` não é encontrado).
- **Tempo de checagem** — o cabeçalho mostra quanto durou a contagem na última verificação (ex.: `08:40:42 · 25 ms`).
- **Adicionar aplicação** — via `OpenFileDialog` nativo (filtra `.exe`) + modal embutido para escolher a quantidade de instâncias.
- **Remover aplicação** — com confirmação.
- **Ligar/desligar o monitoramento de cada app** individualmente (toggle no card).
- **Botão global** para ligar/desligar o monitor por completo.
- **Intervalo de verificação configurável** (⚙ no cabeçalho): presets de 15s a 30min, com **piso de 15s**.
- **Tema claro e escuro**, alternável e persistido.
- **Ícone da aplicação** — quadrado vermelho da marca com "A" branco, na barra de título e na barra de tarefas.
- **Contagem por caminho** — conta apenas os processos do executável exato cadastrado (ignora homônimos em outras pastas).
- **Resiliência** — config ausente/corrompida não trava a aplicação; executável removido do disco é sinalizado (⚠), não apagado.

### Estados de cada aplicação

| Badge | Significado |
|---|---|
| 🟢 **ok** | Instâncias abertas ≥ esperado |
| 🟡 **andamento** | Faltam instâncias; o monitor está abrindo |
| ⚪ **desativado** | Monitoramento do app desligado |
| ⚠ | Executável não encontrado no caminho salvo |

---

## 🛠 Stack

- **C# · .NET 8** (`net8.0-windows`)
- **WinForms** (UI, com controles customizados e temas claro/escuro pintados à mão)
- **System.Text.Json** (persistência)
- **System.Diagnostics** (`Process` — contagem e abertura de instâncias)

Sem dependências externas de terceiros. O executável final é **self-contained** (não exige .NET instalado na máquina de destino).

---

## 🚀 Como executar

### Rodar em modo desenvolvimento
```bash
cd AppsMonitor
dotnet run -c Debug
```

### Publicar o executável único (distribuição)
```bash
dotnet publish AppsMonitor.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o ./publish
```
Gera um único arquivo em `AppsMonitor/publish/AppsMonitor.exe` (~68 MB), sem instalador.

### Requisitos
- **Para usar:** Windows 10/11 (o `.exe` publicado é self-contained, não precisa de .NET instalado).
- **Para compilar:** .NET 8 SDK.

---

## 💾 Onde os dados ficam salvos

Tudo em **`C:\ProgramData\AppsMonitor\`** — **fora** da pasta do executável, então trocar o `.exe` por uma versão nova **não perde os dados**.

| Arquivo | Conteúdo |
|---|---|
| `config.json` | Lista de aplicações monitoradas (nome, caminho, instâncias esperadas, ativo) |
| `prefs.json` | Preferências (tema, monitor global, intervalo de verificação) |
| `error.log` | Gerado apenas em caso de erro ao carregar a configuração |

Os arquivos são criados no **primeiro save** (ao adicionar a primeira app ou mudar uma configuração), não no simples abrir do programa. Para recomeçar do zero, basta apagar o `config.json`.

---

## 🧩 Arquitetura

Camadas desacopladas — a lógica de monitoramento não conhece a UI.

```
AppsMonitor/
├── Models/
│   └── MonitoredApp.cs            # modelo de dados de uma app monitorada
├── Repositories/
│   ├── AppConfigRepository.cs     # persistência das apps (config.json)
│   └── PreferenciasRepository.cs  # persistência das preferências (prefs.json)
├── Services/
│   └── MonitorService.cs          # lógica pura: conta e abre instâncias
├── Theming/
│   └── ThemeManager.cs            # paletas e aplicação de tema claro/escuro
├── Controls/
│   ├── AppItemControl.cs          # card de cada aplicação
│   ├── ToggleSwitch.cs            # interruptor on/off desenhado
│   ├── SummaryCard.cs             # cartões de indicadores do topo
│   └── UiDraw.cs                  # helper de cantos arredondados
├── Forms/
│   └── FormMain.cs                # tela principal (marca, toolbar, lista, overlay)
├── Program.cs                     # ponto de entrada
└── appsettings.json
```

### Como o monitoramento funciona

1. A cada ciclo (intervalo configurável), o `MonitorService.Verificar` roda **em thread de fundo** (`Task.Run`), sem travar a UI.
2. Para cada app **ativo**, conta as instâncias em execução **filtrando pelo caminho exato** do executável (`Process.MainModule.FileName`).
3. Se a contagem for **menor** que o esperado, abre as instâncias que faltam **uma a uma, com um intervalo entre cada** (`CadenciaAberturaMs` em `MonitorService.cs`), até atingir a quantidade.
4. O ciclo automático **não encerra** instâncias. Encerrar o excedente só acontece quando **você reduz** a quantidade e sobra mais do que o novo valor: o app **pede confirmação** e, se aceito, encerra as **mais recentes** (por segurança, só encerra processos cujo caminho foi confirmado).
5. O card reflete o estado (**ok** / **andamento** / **desativado**) e mostra o **ícone do executável**; o cabeçalho atualiza a hora e o **tempo de checagem** da última verificação.
6. Persistência é feita por evento (adicionar, remover, alterar, ativar/desativar).

---

## ⚙️ Configuração rápida

| O que | Onde |
|---|---|
| Intervalo de verificação | Botão ⚙ no cabeçalho (presets, piso 15s) |
| Tema claro/escuro | Botão ☾/☀ no cabeçalho |
| Ligar/desligar tudo | Toggle na barra superior (junto de "monitorando") |
| Intervalo entre aberturas de instância | Constante `CadenciaAberturaMs` em `Services/MonitorService.cs` |

---

## 📄 Documentação para manutenção (LLMs / agentes)

Guias voltados a quem for dar manutenção (inclusive agentes de IA) estão em [`Agents/`](Agents/):
- [`Agents/Claude.md`](Agents/Claude.md) — onboarding: mapa de arquivos, build/publish, decisões não-óbvias.
- [`Agents/FUNCIONALIDADES.md`](Agents/FUNCIONALIDADES.md) — cada funcionalidade e **onde** está no código.
- [`Agents/SKILLs/`](Agents/SKILLs/) — receitas reutilizáveis (build/publish, verificação visual, teste do monitor).

---

*Apps Monitor — Atos Capital Serviços Financeiros*
*By Victor Henrique*
