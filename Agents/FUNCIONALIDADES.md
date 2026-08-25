# Funcionalidades atuais → onde estão no código

Consulte antes de editar, para achar o ponto certo sem varrer a árvore.
Caminhos relativos a `AppsMonitor/`.

| # | Funcionalidade | Comportamento | Onde (arquivo → método/símbolo) |
|---|---|---|---|
| 1 | **Listar apps monitorados** | Renderiza um card por app; empty state quando vazio | `Forms/FormMain.cs` → `RenderizarLista`, `CentralizarEmptyState` |
| 2 | **Verificação periódica** | Timer no intervalo configurado; roda em `Task.Run`; guarda `_verificando` | `Forms/FormMain.cs` → `ConfigurarMonitorGlobal`, `OnTimerTick`, `ExecutarVerificacao` |
| 3 | **Contar instâncias por caminho** | Só conta processos cujo `MainModule.FileName` == caminho salvo | `Services/MonitorService.cs` → `ContarInstancias` (público: `ContarEmExecucao`) |
| 4 | **Abrir instâncias faltantes** | Abre 1 por vez, a cada `CadenciaAberturaMs`, em ordem, sem rajada | `Services/MonitorService.cs` → `AbrirComCadencia`, `IniciarUma`, const `CadenciaAberturaMs` |
| 5 | **Encerrar excedente (com confirmação)** | Ao **reduzir** e sobrar, pergunta e encerra as **mais recentes** | `Forms/FormMain.cs` → `OnInstanciasAlteradas` (MessageBox) · `Services/MonitorService.cs` → `FecharExcedente` |
| 6 | **Tempo de checagem** | Mede só a fase de contagem; mostra no cabeçalho (`08:40:42 · 25 ms`) | `Services/MonitorService.cs` → `VerificacaoResultado.TempoChecagemMs` · `Forms/FormMain.cs` → `FormatarDuracao`, label `lblUltimaVerificacao` |
| 7 | **Adicionar app** | `OpenFileDialog` (só `.exe`) → overlay para escolher instâncias | `Forms/FormMain.cs` → `AbrirFluxoAdicionar`, `ConfirmarAdicao`, `AjustarInstanciasPendentes` |
| 8 | **Remover app** | Confirmação no card, remove e persiste | `Controls/AppItemControl.cs` → `BtnRemover_Click` (evento `RemoverSolicitado`) · `Forms/FormMain.cs` → `OnRemoverApp` |
| 9 | **Ativar/desativar por app** | Toggle no card; dispara verificação se monitor ligado | `Controls/AppItemControl.cs` → `Toggle_CheckedChanged` · `Forms/FormMain.cs` → `OnAtivoAlterado` |
| 10 | **± instâncias no card** | Mínimo 1; persiste; pode disparar abrir/fechar | `Controls/AppItemControl.cs` → `BtnMenos_Click`/`BtnMais_Click` · `Forms/FormMain.cs` → `OnInstanciasAlteradas` |
| 11 | **Monitor global on/off** | Liga/desliga tudo; desabilita "Verificar agora"; persiste | `Forms/FormMain.cs` → `AlternarMonitorGlobal`, `ConfigurarMonitorGlobal`, `AtualizarStatusMonitor` |
| 12 | **Intervalo configurável (⚙)** | Overlay de config; presets; piso 15s; aplica na hora | `Forms/FormMain.cs` → `AbrirConfig`, `AjustarIntervalo`, `_presetsIntervalo`, `FormatarIntervalo` |
| 13 | **Tema claro/escuro** | Botão ☾/☀; recolore a árvore; persiste | `Theming/ThemeManager.cs` · `Forms/FormMain.cs` → `AlternarTema`, `AplicarTema` |
| 14 | **Ícone do app (janela/taskbar)** | Quadrado vermelho + "A"; embutido | `.csproj` `<ApplicationIcon>` + `<EmbeddedResource>` · `Forms/FormMain.cs` → `CarregarIcone` |
| 15 | **Ícone do `.exe` em cada card** | Extrai o ícone do executável; fallback = inicial do nome | `Controls/AppItemControl.cs` → `CarregarIconeApp`, `DesenharIcone` |
| 16 | **Summary (topo)** | Nº apps / ativas (destaque) / soma de instâncias ativas | `Forms/FormMain.cs` → `AtualizarSummary` · `Controls/SummaryCard.cs` |
| 17 | **Persistência por evento** | Salva a cada add/remove/alterar/ativar | `Repositories/AppConfigRepository.cs` · chamadas de `_repo.Salvar` em `FormMain.cs` |
| 18 | **Preferências** | Tema, monitor global, intervalo | `Repositories/PreferenciasRepository.cs` (`Preferencias`) |
| 19 | **Resiliência** | Config ausente/corrompida → vazio + `error.log`; exe sumido → ⚠, não apaga | `Repositories/AppConfigRepository.cs` → `Carregar` · `Forms/FormMain.cs` → `ValidarExecutaveis` · `Controls/AppItemControl.cs` → `lblAviso` |

## Estados do card (badge)
`Services/MonitorService.cs` → `enum EstadoApp { Ok, Abrindo, Desativado }`; desenho em `Controls/AppItemControl.cs` → `DesenharBadge`.
- **ok** (verde): rodando ≥ esperado · **andamento** (âmbar): abrindo · **desativado** (cinza): monitor do app off · **⚠**: executável não encontrado.

## Contratos importantes (não quebrar)
- `MonitorService.Verificar(List<MonitoredApp>)` → `VerificacaoResultado(List<ResultadoVerificacao> Resultados, long TempoChecagemMs)`. **Não** fecha excedente (só abre).
- `ResultadoVerificacao(App, InstanciasEncontradas, InstanciasAbertas, Estado)`.
- `MonitorService.FecharExcedente(caminho, quantidade)` e `ContarEmExecucao(caminho)` são **públicos** (a UI usa após confirmação).
- `MonitorService` **não** referencia WinForms/UI.
