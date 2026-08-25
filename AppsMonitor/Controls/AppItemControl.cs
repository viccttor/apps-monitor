using System.Drawing.Drawing2D;
using AppsMonitor.Models;
using AppsMonitor.Services;

namespace AppsMonitor.Controls;

/// <summary>
/// Card visual de uma aplicação monitorada. Expõe eventos para o FormMain
/// (remover, ativar/desativar, alterar instâncias) e um método para atualizar
/// o estado visual após uma verificação.
/// </summary>
public partial class AppItemControl : Control
{
    public Guid AppId { get; }

    private int _instancias;
    private bool _ativo;
    private EstadoApp _estado;
    private int _encontradas;
    private Bitmap? _iconeApp;   // ícone extraído do executável (null = usa inicial)

    // Cores (paleta escura por padrão; a Etapa 5 pluga o tema via AplicarTema).
    private Color _corFundo = Color.FromArgb(20, 20, 20);
    private Color _corFundoCard = Color.FromArgb(32, 32, 32);
    private Color _corTexto = Color.FromArgb(235, 235, 235);
    private Color _corMuted = Color.FromArgb(150, 150, 150);
    private Color _corBorda = Color.FromArgb(55, 55, 55);
    private Color _corOk = Color.FromArgb(90, 180, 90);
    private Color _corAndamento = Color.FromArgb(210, 160, 60);

    // Eventos assinados pelo FormMain.
    public event EventHandler<Guid>? RemoverSolicitado;
    public event EventHandler<Guid>? AtivoAlterado;
    public event EventHandler<Guid>? InstanciasAlteradas;

    public bool MonitoramentoAtivo
    {
        get => _ativo;
        set
        {
            _ativo = value;
            toggle.DefinirSemEvento(value);
            _estado = value ? EstadoApp.Abrindo : EstadoApp.Desativado;
            AplicarCores();
            Invalidate();
        }
    }

    public int InstanciasEsperadas
    {
        get => _instancias;
        set
        {
            _instancias = value < 1 ? 1 : value;
            lblValor.Text = _instancias.ToString();
        }
    }

    public AppItemControl(MonitoredApp app)
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.ResizeRedraw, true);

        InitializeComponent();

        AppId = app.Id;
        _instancias = app.InstanciasEsperadas < 1 ? 1 : app.InstanciasEsperadas;
        _ativo = app.Ativo;
        _estado = _ativo ? EstadoApp.Abrindo : EstadoApp.Desativado;

        lblNome.Text = app.Nome;
        lblCaminho.Text = app.CaminhoExecutavel;
        lblValor.Text = _instancias.ToString();
        toggle.DefinirSemEvento(_ativo);
        lblAviso.Visible = !app.ExecutavelEncontrado;

        CarregarIconeApp(app.CaminhoExecutavel, app.ExecutavelEncontrado);

        toolTip.SetToolTip(lblCaminho, app.CaminhoExecutavel);
        toolTip.SetToolTip(lblNome, app.Nome);
        if (lblAviso.Visible)
            toolTip.SetToolTip(lblAviso, "Executável não encontrado no caminho salvo.");

        // Handlers
        toggle.CheckedChanged += Toggle_CheckedChanged;
        btnMenos.Click += BtnMenos_Click;
        btnMais.Click += BtnMais_Click;
        btnRemover.Click += BtnRemover_Click;

        AplicarCores();
    }

    // ---- Interatividade ----

    private void Toggle_CheckedChanged(object? sender, EventArgs e)
    {
        _ativo = toggle.Checked;
        _estado = _ativo ? EstadoApp.Abrindo : EstadoApp.Desativado;
        AplicarCores();
        Invalidate();
        AtivoAlterado?.Invoke(this, AppId);
    }

    private void BtnMenos_Click(object? sender, EventArgs e)
    {
        if (_instancias <= 1) return;           // nunca abaixo de 1
        _instancias--;
        lblValor.Text = _instancias.ToString();
        InstanciasAlteradas?.Invoke(this, AppId);
    }

    private void BtnMais_Click(object? sender, EventArgs e)
    {
        _instancias++;
        lblValor.Text = _instancias.ToString();
        InstanciasAlteradas?.Invoke(this, AppId);
    }

    private void BtnRemover_Click(object? sender, EventArgs e)
    {
        var r = MessageBox.Show(
            $"Remover \"{lblNome.Text}\" da lista de monitoramento?",
            "Confirmar remoção",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (r == DialogResult.Yes)
            RemoverSolicitado?.Invoke(this, AppId);
    }

    // ---- Atualização de estado externo (não dispara eventos) ----

    public void AtualizarStatus(int instanciasEncontradas, EstadoApp estado, bool executavelEncontrado)
    {
        _encontradas = instanciasEncontradas;
        _estado = estado;

        lblAviso.Visible = !executavelEncontrado;
        if (lblAviso.Visible)
            toolTip.SetToolTip(lblAviso, "Executável não encontrado no caminho salvo.");
        else
            toolTip.SetToolTip(lblAviso, string.Empty);

        toolTip.SetToolTip(lblValor, $"{_encontradas} de {_instancias} em execução");

        Invalidate();
    }

    // ---- Tema ----

    /// <summary>
    /// Aplica uma paleta de cores ao card. Chamado pela Etapa 5 (ThemeManager).
    /// </summary>
    public void AplicarTema(Color fundo, Color fundoCard, Color texto, Color muted,
                            Color borda, Color ok, Color andamento)
    {
        _corFundo = fundo;
        _corFundoCard = fundoCard;
        _corTexto = texto;
        _corMuted = muted;
        _corBorda = borda;
        _corOk = ok;
        _corAndamento = andamento;
        AplicarCores();
    }

    private void AplicarCores()
    {
        BackColor = _corFundo;                 // atrás dos cantos arredondados

        foreach (Control c in Controls)
            c.BackColor = _corFundoCard;

        lblNome.ForeColor = _ativo ? _corTexto : _corMuted;
        lblCaminho.ForeColor = _corMuted;
        lblInstanciasTitulo.ForeColor = _corMuted;
        lblValor.ForeColor = _ativo ? _corTexto : _corMuted;
        lblAviso.ForeColor = _corAndamento;

        btnMenos.ForeColor = _corTexto;
        btnMenos.FlatAppearance.BorderColor = _corBorda;
        btnMais.ForeColor = _corTexto;
        btnMais.FlatAppearance.BorderColor = _corBorda;
        btnRemover.ForeColor = _corMuted;

        toggle.BackColor = _corFundoCard;
        toggle.CorLigado = _corOk;
        toggle.CorDesligado = Color.FromArgb(80, 80, 80);
        toggle.CorPino = Color.White;

        Invalidate();
    }

    // ---- Pintura do card ----

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var b = new SolidBrush(_corFundoCard))
        using (var path = UiDraw.CaminhoArredondado(r, 12))
            g.FillPath(b, path);
        using (var pen = new Pen(_corBorda))
        using (var path = UiDraw.CaminhoArredondado(r, 12))
            g.DrawPath(pen, path);

        DesenharIcone(g);
        DesenharBadge(g);
    }

    private void CarregarIconeApp(string caminho, bool existe)
    {
        try
        {
            if (existe && File.Exists(caminho))
            {
                using var ico = Icon.ExtractAssociatedIcon(caminho);
                if (ico != null)
                    _iconeApp = ico.ToBitmap();
            }
        }
        catch
        {
            _iconeApp = null; // sem ícone acessível — usa a inicial
        }
    }

    private void DesenharIcone(Graphics g)
    {
        var iconRect = new Rectangle(14, 16, 40, 40);

        if (_iconeApp != null)
        {
            // Fundo neutro sutil + ícone do executável.
            using (var b = new SolidBrush(Color.FromArgb(38, 128, 128, 128)))
            using (var path = UiDraw.CaminhoArredondado(iconRect, 10))
                g.FillPath(b, path);

            const int isz = 30;
            var dst = new Rectangle(iconRect.X + (40 - isz) / 2, iconRect.Y + (40 - isz) / 2, isz, isz);
            var modo = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(_iconeApp, dst);
            g.InterpolationMode = modo;
            return;
        }

        // Fallback: inicial do nome num quadrado verde.
        using (var b = new SolidBrush(Color.FromArgb(38, 58, 44)))
        using (var path = UiDraw.CaminhoArredondado(iconRect, 10))
            g.FillPath(b, path);

        var nome = lblNome.Text?.Trim();
        var glyph = string.IsNullOrEmpty(nome) ? "?" : nome.Substring(0, 1).ToUpperInvariant();
        using var f = new Font("Segoe UI", 13F, FontStyle.Bold);
        TextRenderer.DrawText(g, glyph, f, iconRect, Color.FromArgb(150, 200, 160),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void DesenharBadge(Graphics g)
    {
        (string txt, Color cor, bool pill) = _estado switch
        {
            EstadoApp.Ok => ("ok", _corOk, true),
            EstadoApp.Abrindo => ("andamento", _corAndamento, true),
            _ => ("desativado", _corMuted, false)
        };

        using var font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
        var sz = TextRenderer.MeasureText(g, txt, font);

        const int dot = 8;
        const int gap = 6;
        const int padX = 10;
        const int pillH = 22;
        int contentW = dot + gap + sz.Width;
        int rightEdge = Width - 16;
        int pillY = 60;

        if (pill)
        {
            int pillW = contentW + padX * 2;
            int pillX = rightEdge - pillW;
            var pillRect = new Rectangle(pillX, pillY, pillW, pillH);
            using (var b = new SolidBrush(Color.FromArgb(40, cor)))
            using (var path = UiDraw.CaminhoArredondado(pillRect, pillH / 2))
                g.FillPath(b, path);

            int cx = pillX + padX;
            int cyDot = pillY + (pillH - dot) / 2;
            using (var db = new SolidBrush(cor))
                g.FillEllipse(db, cx, cyDot, dot, dot);

            TextRenderer.DrawText(g, txt, font,
                new Point(cx + dot + gap, pillY + (pillH - sz.Height) / 2), cor);
        }
        else
        {
            int cx = rightEdge - contentW;
            int cyDot = pillY + (pillH - dot) / 2;
            using (var db = new SolidBrush(cor))
                g.FillEllipse(db, cx, cyDot, dot, dot);

            TextRenderer.DrawText(g, txt, font,
                new Point(cx + dot + gap, pillY + (pillH - sz.Height) / 2), cor);
        }
    }
}
