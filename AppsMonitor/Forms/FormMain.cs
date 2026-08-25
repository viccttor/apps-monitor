using AppsMonitor.Controls;
using AppsMonitor.Models;
using AppsMonitor.Repositories;
using AppsMonitor.Services;
using AppsMonitor.Theming;

namespace AppsMonitor.Forms;

public partial class FormMain : Form
{
    private readonly AppConfigRepository _repo = new();
    private readonly PreferenciasRepository _prefsRepo = new();
    private readonly MonitorService _monitorService = new();

    private List<MonitoredApp> _apps = [];
    private Preferencias _prefs = new();
    private bool _monitorAtivo = true;

    private readonly System.Windows.Forms.Timer _timer = new();
    private bool _verificando;

    // Estado do overlay de adição
    private string? _caminhoPendente;
    private int _instanciasPendentes = 1;

    // Presets de intervalo (segundos). Piso de 15s.
    private static readonly int[] _presetsIntervalo = { 15, 30, 45, 60, 120, 300, 600, 1800 };
    private int _intervaloIdx = 3; // 60s

    public FormMain()
    {
        InitializeComponent();
        CarregarIcone();

        Load += FormMain_Load;
        btnTema.Click += (_, _) => AlternarTema();
        btnConfig.Click += (_, _) => AbrirConfig();
        btnAdicionar.Click += (_, _) => AbrirFluxoAdicionar();
        btnEmptyAdicionar.Click += (_, _) => AbrirFluxoAdicionar();
        btnVerificarAgora.Click += (s, e) => { _ = ExecutarVerificacao(); };
        toggleMonitor.CheckedChanged += (_, _) => AlternarMonitorGlobal();

        // Overlay de adição
        btnAddMenos.Click += (_, _) => AjustarInstanciasPendentes(-1);
        btnAddMais.Click += (_, _) => AjustarInstanciasPendentes(+1);
        btnAddCancelar.Click += (_, _) => FecharOverlay();
        btnAddConfirmar.Click += (_, _) => ConfirmarAdicao();

        // Card de configurações (intervalo)
        btnIntMenos.Click += (_, _) => AjustarIntervalo(-1);
        btnIntMais.Click += (_, _) => AjustarIntervalo(+1);
        btnConfigFechar.Click += (_, _) => FecharOverlay();

        panelEmptyState.Resize += (_, _) => CentralizarEmptyState();
        panelOverlay.Resize += (_, _) => CentralizarOverlay();

        // Cantos arredondados dos cards do overlay e da pílula do arquivo.
        panelAddCard.Region = new Region(
            UiDraw.CaminhoArredondado(new Rectangle(0, 0, panelAddCard.Width, panelAddCard.Height), 14));
        panelConfigCard.Region = new Region(
            UiDraw.CaminhoArredondado(new Rectangle(0, 0, panelConfigCard.Width, panelConfigCard.Height), 14));
        panelFilePill.Region = new Region(
            UiDraw.CaminhoArredondado(new Rectangle(0, 0, panelFilePill.Width, panelFilePill.Height), 10));
    }

    private void CentralizarOverlay()
    {
        Point Centro(Control c) => new(
            (panelOverlay.ClientSize.Width - c.Width) / 2,
            (panelOverlay.ClientSize.Height - c.Height) / 2);
        panelAddCard.Location = Centro(panelAddCard);
        panelConfigCard.Location = Centro(panelConfigCard);
    }

    private void CarregarIcone()
    {
        try
        {
            using var s = System.Reflection.Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("AppsMonitor.Assets.icon.ico");
            if (s != null)
                Icon = new Icon(s);
        }
        catch
        {
            // Sem ícone embutido não é crítico — segue com o padrão.
        }
    }

    private void CentralizarEmptyState()
    {
        int cx = panelEmptyState.ClientSize.Width / 2;
        int cy = panelEmptyState.ClientSize.Height / 2;

        lblEmptyIcon.Location = new Point(cx - lblEmptyIcon.Width / 2, cy - 108);
        lblEmptyTitulo.Location = new Point(cx - lblEmptyTitulo.Width / 2, cy - 46);
        lblEmptyDesc.Location = new Point(cx - lblEmptyDesc.Width / 2, cy - 14);
        btnEmptyAdicionar.Location = new Point(cx - btnEmptyAdicionar.Width / 2, cy + 44);
    }

    private void FormMain_Load(object? sender, EventArgs e)
    {
        _prefs = _prefsRepo.Carregar();
        ThemeManager.Definir(_prefs.Tema == "Claro" ? Tema.Claro : Tema.Escuro);
        _monitorAtivo = _prefs.MonitorAtivo;

        _intervaloIdx = IndiceIntervaloMaisProximo(_prefs.IntervaloSegundos);

        _apps = _repo.Carregar();
        ValidarExecutaveis(_apps);

        toggleMonitor.DefinirSemEvento(_monitorAtivo);
        RenderizarLista();
        AtualizarSummary();
        AplicarTema();   // tema em toda a árvore (inclui cards recém-criados)
        ConfigurarMonitorGlobal();  // inicia (ou não) o timer conforme o estado salvo
    }

    // ---------- Tema ----------

    private void AlternarTema()
    {
        var novo = ThemeManager.TemaAtual == Tema.Escuro ? Tema.Claro : Tema.Escuro;
        ThemeManager.Definir(novo);
        AplicarTema();
        _prefs.Tema = novo.ToString();
        _prefsRepo.Salvar(_prefs);
    }

    private void AplicarTema()
    {
        ThemeManager.Aplicar(this);

        // Ajustes específicos da marca (caixa branca "ATOS").
        lblAtos.BackColor = Color.White;
        lblAtos.ForeColor = ThemeManager.Atual.Marca;
        btnTema.Text = ThemeManager.TemaAtual == Tema.Escuro ? "☾" : "☀";

        // Overlay: scrim escuro fixo + card do tema + pílula azul.
        panelOverlay.BackColor = Color.FromArgb(15, 15, 15);
        panelAddCard.BackColor = ThemeManager.Atual.FundoCard;
        var azul = Color.FromArgb(43, 74, 138);
        panelFilePill.BackColor = azul;
        lblAddIcon.BackColor = azul;
        lblAddIcon.ForeColor = Color.White;
        lblAddArquivo.BackColor = azul;
        lblAddArquivo.ForeColor = Color.White;

        AtualizarStatusMonitor();
    }

    // ---------- Monitor global ----------

    private void AlternarMonitorGlobal()
    {
        _monitorAtivo = toggleMonitor.Checked;
        _prefs.MonitorAtivo = _monitorAtivo;
        _prefsRepo.Salvar(_prefs);
        ConfigurarMonitorGlobal();
    }

    private void ConfigurarMonitorGlobal()
    {
        int segundos = Math.Max(15, _prefs.IntervaloSegundos);  // piso de 15s
        _timer.Interval = segundos * 1000;
        _timer.Tick -= OnTimerTick;
        _timer.Tick += OnTimerTick;

        if (_monitorAtivo)
        {
            _timer.Start();
            _ = ExecutarVerificacao();   // roda uma vez imediatamente
        }
        else
        {
            _timer.Stop();
        }

        AtualizarStatusMonitor();
    }

    private void OnTimerTick(object? sender, EventArgs e) => _ = ExecutarVerificacao();

    private void AtualizarStatusMonitor()
    {
        btnVerificarAgora.Enabled = _monitorAtivo;

        if (_monitorAtivo)
        {
            lblStatusMonitoramento.Text = $"● monitorando · a cada {FormatarIntervalo(Math.Max(15, _prefs.IntervaloSegundos))}";
            lblStatusMonitoramento.ForeColor = ThemeManager.Atual.Ok;
        }
        else
        {
            lblStatusMonitoramento.Text = "monitoramento inativo";
            lblStatusMonitoramento.ForeColor = ThemeManager.Atual.TextoMuted;
        }
    }

    // ---------- Lista ----------

    private void ValidarExecutaveis(List<MonitoredApp> apps)
    {
        foreach (var app in apps)
            app.ExecutavelEncontrado = File.Exists(app.CaminhoExecutavel);
    }

    private void RenderizarLista()
    {
        flowPanel.SuspendLayout();

        foreach (Control c in flowPanel.Controls)
            c.Dispose();
        flowPanel.Controls.Clear();

        if (_apps.Count == 0)
        {
            flowPanel.Visible = false;
            panelEmptyState.Visible = true;
            panelEmptyState.BringToFront();
            CentralizarEmptyState();
            flowPanel.ResumeLayout();
            return;
        }

        panelEmptyState.Visible = false;
        flowPanel.Visible = true;
        flowPanel.BringToFront();

        int largura = flowPanel.ClientSize.Width
                      - flowPanel.Padding.Horizontal
                      - SystemInformation.VerticalScrollBarWidth;
        if (largura < 200) largura = 540;

        foreach (var app in _apps)
        {
            var item = new AppItemControl(app) { Width = largura };
            item.RemoverSolicitado += OnRemoverApp;
            item.AtivoAlterado += OnAtivoAlterado;
            item.InstanciasAlteradas += OnInstanciasAlteradas;
            flowPanel.Controls.Add(item);
        }

        ThemeManager.Aplicar(flowPanel);   // tema nos cards recém-adicionados
        flowPanel.ResumeLayout();
    }

    private void AtualizarSummary()
    {
        cardTotalApps.Valor = _apps.Count;
        cardAtivasApps.Valor = _apps.Count(a => a.Ativo);
        cardTotalInstancias.Valor = _apps.Where(a => a.Ativo).Sum(a => a.InstanciasEsperadas);
    }

    // ---------- Eventos dos cards ----------

    private void OnAtivoAlterado(object? sender, Guid id)
    {
        var app = _apps.FirstOrDefault(a => a.Id == id);
        if (app is null) return;
        app.Ativo = !app.Ativo;
        _repo.Salvar(_apps);
        AtualizarSummary();
        if (_monitorAtivo) _ = ExecutarVerificacao();
    }

    private async void OnInstanciasAlteradas(object? sender, Guid id)
    {
        var card = flowPanel.Controls.OfType<AppItemControl>().FirstOrDefault(c => c.AppId == id);
        var app = _apps.FirstOrDefault(a => a.Id == id);
        if (app is null || card is null) return;
        app.InstanciasEsperadas = card.InstanciasEsperadas;
        _repo.Salvar(_apps);
        AtualizarSummary();

        if (!_monitorAtivo) return;

        // Se ficou com MAIS instâncias que o esperado, oferece encerrar o excedente
        // (com confirmação — encerra as mais recentes primeiro).
        int rodando = _monitorService.ContarEmExecucao(app.CaminhoExecutavel);
        int excedente = rodando - app.InstanciasEsperadas;
        if (excedente > 0)
        {
            var resp = MessageBox.Show(
                $"\"{app.Nome}\" tem {rodando} instância(s) em execução, acima do novo valor ({app.InstanciasEsperadas}).\n\n" +
                $"Encerrar as {excedente} instância(s) mais recentes?",
                "Encerrar instâncias excedentes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                var caminho = app.CaminhoExecutavel;
                await Task.Run(() => MonitorService.FecharExcedente(caminho, excedente));
            }
        }

        _ = ExecutarVerificacao();  // atualiza o estado dos cards
    }

    private void OnRemoverApp(object? sender, Guid id)
    {
        _apps.RemoveAll(a => a.Id == id);
        _repo.Salvar(_apps);
        RenderizarLista();
        AtualizarSummary();
        ThemeManager.Aplicar(this);
    }

    // ---------- Adicionar (overlay do add-app.png) ----------

    private void AbrirFluxoAdicionar()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Selecionar executável para monitorar",
            Filter = "Executáveis|*.exe",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        var caminho = dlg.FileName;

        if (_apps.Any(a => a.CaminhoExecutavel.Equals(caminho, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(
                "Essa aplicação já está na lista de monitoramento.",
                "Aplicação duplicada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        _caminhoPendente = caminho;
        _instanciasPendentes = 1;

        lblAddArquivo.Text = Path.GetFileName(caminho);                          // iJoe Worker.exe
        lblAddCaminho.Text = (Path.GetDirectoryName(caminho) ?? string.Empty) + "\\";
        lblAddInstValor.Text = _instanciasPendentes.ToString();

        panelConfigCard.Visible = false;
        panelAddCard.Visible = true;
        panelOverlay.Visible = true;
        panelOverlay.BringToFront();
        CentralizarOverlay();
    }

    // ---------- Configurações (intervalo global) ----------

    private void AbrirConfig()
    {
        _intervaloIdx = IndiceIntervaloMaisProximo(_prefs.IntervaloSegundos);
        lblIntValor.Text = FormatarIntervalo(_presetsIntervalo[_intervaloIdx]);

        panelAddCard.Visible = false;
        panelConfigCard.Visible = true;
        panelOverlay.Visible = true;
        panelOverlay.BringToFront();
        CentralizarOverlay();
    }

    private void AjustarIntervalo(int delta)
    {
        int novo = _intervaloIdx + delta;
        if (novo < 0) novo = 0;
        if (novo > _presetsIntervalo.Length - 1) novo = _presetsIntervalo.Length - 1;
        _intervaloIdx = novo;

        int segundos = _presetsIntervalo[_intervaloIdx];
        lblIntValor.Text = FormatarIntervalo(segundos);

        // Aplica e persiste imediatamente.
        _prefs.IntervaloSegundos = segundos;
        _prefsRepo.Salvar(_prefs);
        ConfigurarMonitorGlobal();   // reinicia o timer com o novo intervalo (se ativo)
    }

    private static int IndiceIntervaloMaisProximo(int segundos)
    {
        int idx = 0, melhor = int.MaxValue;
        for (int i = 0; i < _presetsIntervalo.Length; i++)
        {
            int d = Math.Abs(_presetsIntervalo[i] - segundos);
            if (d < melhor) { melhor = d; idx = i; }
        }
        return idx;
    }

    private static string FormatarIntervalo(int segundos)
    {
        if (segundos < 60) return $"{segundos}s";
        return segundos % 60 == 0 ? $"{segundos / 60}min" : $"{segundos / 60}min {segundos % 60}s";
    }

    private void AjustarInstanciasPendentes(int delta)
    {
        int novo = _instanciasPendentes + delta;
        if (novo < 1) novo = 1;                 // nunca abaixo de 1
        _instanciasPendentes = novo;
        lblAddInstValor.Text = _instanciasPendentes.ToString();
    }

    private void FecharOverlay()
    {
        panelOverlay.Visible = false;
        _caminhoPendente = null;
    }

    private void ConfirmarAdicao()
    {
        if (_caminhoPendente is null)
        {
            FecharOverlay();
            return;
        }

        var nova = new MonitoredApp
        {
            Nome = Path.GetFileNameWithoutExtension(_caminhoPendente),
            CaminhoExecutavel = _caminhoPendente,
            InstanciasEsperadas = _instanciasPendentes,
            Ativo = true,
            ExecutavelEncontrado = File.Exists(_caminhoPendente)
        };

        _apps.Add(nova);
        _repo.Salvar(_apps);

        FecharOverlay();
        RenderizarLista();
        AtualizarSummary();
        ThemeManager.Aplicar(this);

        if (_monitorAtivo) _ = ExecutarVerificacao();
    }

    // ---------- Verificação assíncrona (não trava a UI) ----------

    private async Task ExecutarVerificacao()
    {
        if (!_monitorAtivo) return;   // monitor global desligado
        if (_verificando) return;     // evita sobreposição de ciclos
        _verificando = true;

        try
        {
            // Snapshot: cópia da lista, mesmas referências de objeto.
            var snapshot = _apps.ToList();

            // Verificação (I/O + Process.Start) fora da thread de UI.
            var vr = await Task.Run(() => _monitorService.Verificar(snapshot));

            // De volta à thread de UI (continuação após await).
            foreach (var r in vr.Resultados)
            {
                var card = flowPanel.Controls.OfType<AppItemControl>()
                    .FirstOrDefault(c => c.AppId == r.App.Id);
                card?.AtualizarStatus(r.InstanciasEncontradas, r.Estado, r.App.ExecutavelEncontrado);
            }

            lblUltimaVerificacao.Text =
                $"última verificação\n{DateTime.Now:HH:mm:ss} · {FormatarDuracao(vr.TempoChecagemMs)}";

            // Persiste apenas quando houve abertura de instâncias.
            if (vr.Resultados.Any(r => r.InstanciasAbertas > 0))
                _repo.Salvar(_apps);
        }
        finally
        {
            _verificando = false;
        }
    }

    private static string FormatarDuracao(long ms)
        => ms < 1000 ? $"{ms} ms" : $"{ms / 1000.0:0.0} s";

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        base.OnFormClosing(e);
    }
}
