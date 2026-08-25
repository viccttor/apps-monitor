using AppsMonitor.Controls;

namespace AppsMonitor.Forms;

partial class FormMain
{
    private System.ComponentModel.IContainer components = null;

    private Panel panelBrand = null!;
    private Label lblAtos = null!;
    private Label lblCapital = null!;
    private Label lblServicos = null!;
    private Label lblUltimaVerificacao = null!;
    private Button btnTema = null!;
    private Button btnConfig = null!;

    private Panel panelConteudo = null!;

    private Panel panelToolbar = null!;
    private Button btnAdicionar = null!;
    private Button btnVerificarAgora = null!;
    private Label lblStatusMonitoramento = null!;
    private ToggleSwitch toggleMonitor = null!;

    private Panel panelSummary = null!;
    private SummaryCard cardTotalApps = null!;
    private SummaryCard cardAtivasApps = null!;
    private SummaryCard cardTotalInstancias = null!;

    private Panel panelContentHost = null!;
    private FlowLayoutPanel flowPanel = null!;
    private Panel panelEmptyState = null!;
    private Label lblEmptyIcon = null!;
    private Label lblEmptyTitulo = null!;
    private Label lblEmptyDesc = null!;
    private Button btnEmptyAdicionar = null!;

    private Panel panelOverlay = null!;
    private Panel panelAddCard = null!;
    private Label lblAddTitulo = null!;
    private Label lblAddDesc = null!;
    private Panel panelFilePill = null!;
    private Label lblAddIcon = null!;
    private Label lblAddArquivo = null!;
    private Label lblAddCaminho = null!;
    private Label lblAddInstTitulo = null!;
    private Button btnAddMenos = null!;
    private Label lblAddInstValor = null!;
    private Button btnAddMais = null!;
    private Button btnAddCancelar = null!;
    private Button btnAddConfirmar = null!;

    private Panel panelConfigCard = null!;
    private Label lblConfigTitulo = null!;
    private Label lblConfigSub = null!;
    private Button btnIntMenos = null!;
    private Label lblIntValor = null!;
    private Button btnIntMais = null!;
    private Label lblConfigHint = null!;
    private Button btnConfigFechar = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        panelBrand = new Panel();
        lblAtos = new Label();
        lblCapital = new Label();
        lblServicos = new Label();
        lblUltimaVerificacao = new Label();
        btnTema = new Button();
        btnConfig = new Button();
        panelConteudo = new Panel();
        panelToolbar = new Panel();
        btnAdicionar = new Button();
        btnVerificarAgora = new Button();
        lblStatusMonitoramento = new Label();
        toggleMonitor = new ToggleSwitch();
        panelSummary = new Panel();
        cardTotalApps = new SummaryCard();
        cardAtivasApps = new SummaryCard();
        cardTotalInstancias = new SummaryCard();
        panelContentHost = new Panel();
        flowPanel = new FlowLayoutPanel();
        panelEmptyState = new Panel();
        lblEmptyIcon = new Label();
        lblEmptyTitulo = new Label();
        lblEmptyDesc = new Label();
        btnEmptyAdicionar = new Button();
        panelOverlay = new Panel();
        panelAddCard = new Panel();
        lblAddTitulo = new Label();
        lblAddDesc = new Label();
        panelFilePill = new Panel();
        lblAddIcon = new Label();
        lblAddArquivo = new Label();
        lblAddCaminho = new Label();
        lblAddInstTitulo = new Label();
        btnAddMenos = new Button();
        lblAddInstValor = new Label();
        btnAddMais = new Button();
        btnAddCancelar = new Button();
        btnAddConfirmar = new Button();
        panelConfigCard = new Panel();
        lblConfigTitulo = new Label();
        lblConfigSub = new Label();
        btnIntMenos = new Button();
        lblIntValor = new Label();
        btnIntMais = new Button();
        lblConfigHint = new Label();
        btnConfigFechar = new Button();

        SuspendLayout();

        // ---------- Brand ----------
        panelBrand.Dock = DockStyle.Top;
        panelBrand.Size = new Size(584, 72);   // largura = client, p/ anchor correto
        panelBrand.Tag = "marca";

        lblAtos.Location = new Point(20, 16);
        lblAtos.Size = new Size(54, 26);
        lblAtos.BackColor = Color.White;
        lblAtos.ForeColor = Color.FromArgb(107, 16, 16);
        lblAtos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAtos.TextAlign = ContentAlignment.MiddleCenter;
        lblAtos.Text = "ATOS";

        lblCapital.Location = new Point(80, 15);
        lblCapital.Size = new Size(140, 28);
        lblCapital.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblCapital.TextAlign = ContentAlignment.MiddleLeft;
        lblCapital.Text = "CAPITAL";
        lblCapital.Tag = "marca-texto";

        lblServicos.Location = new Point(22, 44);
        lblServicos.Size = new Size(240, 16);
        lblServicos.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblServicos.Text = "SERVIÇOS FINANCEIROS";
        lblServicos.Tag = "marca-muted";

        lblUltimaVerificacao.Location = new Point(288, 20);
        lblUltimaVerificacao.Size = new Size(212, 34);
        lblUltimaVerificacao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUltimaVerificacao.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        lblUltimaVerificacao.TextAlign = ContentAlignment.MiddleRight;
        lblUltimaVerificacao.Text = "última verificação\n--:--:--";
        lblUltimaVerificacao.Tag = "marca-muted";

        btnTema.Location = new Point(544, 12);
        btnTema.Size = new Size(30, 28);
        btnTema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTema.FlatStyle = FlatStyle.Flat;
        btnTema.FlatAppearance.BorderSize = 0;
        btnTema.Font = new Font("Segoe UI Symbol", 11F);
        btnTema.Text = "☾";
        btnTema.Cursor = Cursors.Hand;
        btnTema.TabStop = false;
        btnTema.Tag = "marca-texto";

        btnConfig.Location = new Point(512, 12);
        btnConfig.Size = new Size(30, 28);
        btnConfig.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnConfig.FlatStyle = FlatStyle.Flat;
        btnConfig.FlatAppearance.BorderSize = 0;
        btnConfig.Font = new Font("Segoe MDL2 Assets", 11F);
        btnConfig.Text = "";  // engrenagem (Settings)
        btnConfig.Cursor = Cursors.Hand;
        btnConfig.TabStop = false;
        btnConfig.Tag = "marca-texto";

        panelBrand.Controls.Add(lblAtos);
        panelBrand.Controls.Add(lblCapital);
        panelBrand.Controls.Add(lblServicos);
        panelBrand.Controls.Add(lblUltimaVerificacao);
        panelBrand.Controls.Add(btnConfig);
        panelBrand.Controls.Add(btnTema);

        // ---------- Toolbar ----------
        panelToolbar.Dock = DockStyle.Top;
        panelToolbar.Size = new Size(584, 56);

        btnAdicionar.Location = new Point(16, 11);
        btnAdicionar.Size = new Size(150, 34);
        btnAdicionar.FlatStyle = FlatStyle.Flat;
        btnAdicionar.FlatAppearance.BorderSize = 1;
        btnAdicionar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdicionar.Text = "+  Adicionar";
        btnAdicionar.Cursor = Cursors.Hand;

        btnVerificarAgora.Location = new Point(174, 11);
        btnVerificarAgora.Size = new Size(166, 34);
        btnVerificarAgora.FlatStyle = FlatStyle.Flat;
        btnVerificarAgora.FlatAppearance.BorderSize = 1;
        btnVerificarAgora.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnVerificarAgora.Text = "↻  Verificar agora";
        btnVerificarAgora.Cursor = Cursors.Hand;

        lblStatusMonitoramento.Location = new Point(330, 18);
        lblStatusMonitoramento.Size = new Size(186, 20);
        lblStatusMonitoramento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblStatusMonitoramento.Font = new Font("Segoe UI", 8.5F);
        lblStatusMonitoramento.TextAlign = ContentAlignment.MiddleRight;
        lblStatusMonitoramento.Text = "monitoramento inativo";
        lblStatusMonitoramento.Tag = "muted";

        toggleMonitor.Location = new Point(524, 17);
        toggleMonitor.Size = new Size(44, 22);
        toggleMonitor.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        panelToolbar.Controls.Add(btnAdicionar);
        panelToolbar.Controls.Add(btnVerificarAgora);
        panelToolbar.Controls.Add(lblStatusMonitoramento);
        panelToolbar.Controls.Add(toggleMonitor);

        // ---------- Summary ----------
        panelSummary.Dock = DockStyle.Top;
        panelSummary.Size = new Size(584, 78);

        cardTotalApps.Location = new Point(16, 10);
        cardTotalApps.Size = new Size(176, 58);
        cardTotalApps.Titulo = "aplicações";

        cardAtivasApps.Location = new Point(200, 10);
        cardAtivasApps.Size = new Size(176, 58);
        cardAtivasApps.Titulo = "ativas";
        cardAtivasApps.Destaque = true;

        cardTotalInstancias.Location = new Point(384, 10);
        cardTotalInstancias.Size = new Size(184, 58);
        cardTotalInstancias.Titulo = "instâncias totais";

        panelSummary.Controls.Add(cardTotalApps);
        panelSummary.Controls.Add(cardAtivasApps);
        panelSummary.Controls.Add(cardTotalInstancias);

        // ---------- Content host (lista + empty) ----------
        panelContentHost.Dock = DockStyle.Fill;

        flowPanel.Dock = DockStyle.Fill;
        flowPanel.FlowDirection = FlowDirection.TopDown;
        flowPanel.WrapContents = false;
        flowPanel.AutoScroll = true;
        flowPanel.Padding = new Padding(16, 6, 16, 10);

        // Empty state
        panelEmptyState.Dock = DockStyle.Fill;
        panelEmptyState.Visible = false;

        lblEmptyIcon.Size = new Size(60, 52);
        lblEmptyIcon.Font = new Font("Segoe MDL2 Assets", 28F);
        lblEmptyIcon.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyIcon.Text = ""; // shield
        lblEmptyIcon.Tag = "muted";

        lblEmptyTitulo.Size = new Size(400, 26);
        lblEmptyTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblEmptyTitulo.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyTitulo.Text = "Nenhuma aplicação cadastrada";

        lblEmptyDesc.Size = new Size(460, 44);
        lblEmptyDesc.Font = new Font("Segoe UI", 9.5F);
        lblEmptyDesc.TextAlign = ContentAlignment.TopCenter;
        lblEmptyDesc.Text = "Adicione os executáveis que deseja monitorar.\nO sistema verificará as instâncias em tempo real.";
        lblEmptyDesc.Tag = "muted";

        btnEmptyAdicionar.Size = new Size(210, 40);
        btnEmptyAdicionar.FlatStyle = FlatStyle.Flat;
        btnEmptyAdicionar.FlatAppearance.BorderSize = 1;
        btnEmptyAdicionar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnEmptyAdicionar.Text = "+  Adicionar aplicação";
        btnEmptyAdicionar.Cursor = Cursors.Hand;

        panelEmptyState.Controls.Add(lblEmptyIcon);
        panelEmptyState.Controls.Add(lblEmptyTitulo);
        panelEmptyState.Controls.Add(lblEmptyDesc);
        panelEmptyState.Controls.Add(btnEmptyAdicionar);

        panelContentHost.Controls.Add(flowPanel);
        panelContentHost.Controls.Add(panelEmptyState);

        // panelConteudo: adiciona host (fill) primeiro, depois summary e toolbar (top)
        panelConteudo.Dock = DockStyle.Fill;
        panelConteudo.Controls.Add(panelContentHost);
        panelConteudo.Controls.Add(panelSummary);
        panelConteudo.Controls.Add(panelToolbar);

        // ---------- Overlay (Etapa 7) ----------
        panelOverlay.Dock = DockStyle.Fill;
        panelOverlay.Visible = false;
        panelOverlay.BackColor = Color.FromArgb(15, 15, 15);

        panelAddCard.Size = new Size(464, 300);
        panelAddCard.Tag = "card";

        lblAddTitulo.Location = new Point(28, 24);
        lblAddTitulo.Size = new Size(408, 26);
        lblAddTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAddTitulo.Text = "Adicionar aplicação";

        lblAddDesc.Location = new Point(28, 56);
        lblAddDesc.Size = new Size(408, 40);
        lblAddDesc.Font = new Font("Segoe UI", 9.5F);
        lblAddDesc.Text = "Selecione o executável (.exe) que deseja monitorar.\nO nome será extraído automaticamente.";
        lblAddDesc.Tag = "muted";

        panelFilePill.Location = new Point(28, 104);
        panelFilePill.Size = new Size(408, 44);

        lblAddIcon.Location = new Point(12, 0);
        lblAddIcon.Size = new Size(28, 44);
        lblAddIcon.Font = new Font("Segoe MDL2 Assets", 11F);
        lblAddIcon.TextAlign = ContentAlignment.MiddleCenter;
        lblAddIcon.Text = "";  // documento
        lblAddIcon.ForeColor = Color.White;

        lblAddArquivo.Location = new Point(44, 0);
        lblAddArquivo.Size = new Size(352, 44);
        lblAddArquivo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblAddArquivo.TextAlign = ContentAlignment.MiddleLeft;
        lblAddArquivo.ForeColor = Color.White;
        lblAddArquivo.Text = "arquivo.exe";

        panelFilePill.Controls.Add(lblAddIcon);
        panelFilePill.Controls.Add(lblAddArquivo);

        lblAddCaminho.Location = new Point(28, 160);
        lblAddCaminho.Size = new Size(408, 18);
        lblAddCaminho.Font = new Font("Segoe UI", 8.25F);
        lblAddCaminho.AutoEllipsis = true;
        lblAddCaminho.Tag = "muted";

        lblAddInstTitulo.Location = new Point(28, 194);
        lblAddInstTitulo.Size = new Size(160, 24);
        lblAddInstTitulo.Font = new Font("Segoe UI", 9.5F);
        lblAddInstTitulo.TextAlign = ContentAlignment.MiddleLeft;
        lblAddInstTitulo.Text = "Instâncias esperadas";

        btnAddMenos.Location = new Point(300, 191);
        btnAddMenos.Size = new Size(30, 28);
        btnAddMenos.FlatStyle = FlatStyle.Flat;
        btnAddMenos.FlatAppearance.BorderSize = 1;
        btnAddMenos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddMenos.Text = "−";
        btnAddMenos.Cursor = Cursors.Hand;
        btnAddMenos.TabStop = false;

        lblAddInstValor.Location = new Point(334, 193);
        lblAddInstValor.Size = new Size(42, 24);
        lblAddInstValor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAddInstValor.TextAlign = ContentAlignment.MiddleCenter;
        lblAddInstValor.Text = "1";

        btnAddMais.Location = new Point(380, 191);
        btnAddMais.Size = new Size(30, 28);
        btnAddMais.FlatStyle = FlatStyle.Flat;
        btnAddMais.FlatAppearance.BorderSize = 1;
        btnAddMais.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddMais.Text = "+";
        btnAddMais.Cursor = Cursors.Hand;
        btnAddMais.TabStop = false;

        btnAddCancelar.Location = new Point(214, 244);
        btnAddCancelar.Size = new Size(104, 40);
        btnAddCancelar.FlatStyle = FlatStyle.Flat;
        btnAddCancelar.FlatAppearance.BorderSize = 1;
        btnAddCancelar.Font = new Font("Segoe UI", 9.5F);
        btnAddCancelar.Text = "Cancelar";
        btnAddCancelar.Cursor = Cursors.Hand;

        btnAddConfirmar.Location = new Point(326, 244);
        btnAddConfirmar.Size = new Size(110, 40);
        btnAddConfirmar.FlatStyle = FlatStyle.Flat;
        btnAddConfirmar.FlatAppearance.BorderSize = 1;
        btnAddConfirmar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddConfirmar.Text = "✓  Confirmar";
        btnAddConfirmar.Cursor = Cursors.Hand;

        panelAddCard.Controls.Add(lblAddTitulo);
        panelAddCard.Controls.Add(lblAddDesc);
        panelAddCard.Controls.Add(panelFilePill);
        panelAddCard.Controls.Add(lblAddCaminho);
        panelAddCard.Controls.Add(lblAddInstTitulo);
        panelAddCard.Controls.Add(btnAddMenos);
        panelAddCard.Controls.Add(lblAddInstValor);
        panelAddCard.Controls.Add(btnAddMais);
        panelAddCard.Controls.Add(btnAddCancelar);
        panelAddCard.Controls.Add(btnAddConfirmar);

        panelOverlay.Controls.Add(panelAddCard);

        // ----- Card de configurações (intervalo global) -----
        panelConfigCard.Size = new Size(464, 270);
        panelConfigCard.Tag = "card";
        panelConfigCard.Visible = false;

        lblConfigTitulo.Location = new Point(28, 24);
        lblConfigTitulo.Size = new Size(408, 26);
        lblConfigTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblConfigTitulo.Text = "Configurações";

        lblConfigSub.Location = new Point(28, 62);
        lblConfigSub.Size = new Size(408, 22);
        lblConfigSub.Font = new Font("Segoe UI", 10.5F);
        lblConfigSub.TextAlign = ContentAlignment.MiddleCenter;
        lblConfigSub.Text = "Intervalo de verificação";

        btnIntMenos.Location = new Point(150, 100);
        btnIntMenos.Size = new Size(34, 32);
        btnIntMenos.FlatStyle = FlatStyle.Flat;
        btnIntMenos.FlatAppearance.BorderSize = 1;
        btnIntMenos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnIntMenos.Text = "−";
        btnIntMenos.Cursor = Cursors.Hand;
        btnIntMenos.TabStop = false;

        lblIntValor.Location = new Point(188, 98);
        lblIntValor.Size = new Size(88, 36);
        lblIntValor.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblIntValor.TextAlign = ContentAlignment.MiddleCenter;
        lblIntValor.Text = "1min";

        btnIntMais.Location = new Point(280, 100);
        btnIntMais.Size = new Size(34, 32);
        btnIntMais.FlatStyle = FlatStyle.Flat;
        btnIntMais.FlatAppearance.BorderSize = 1;
        btnIntMais.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnIntMais.Text = "+";
        btnIntMais.Cursor = Cursors.Hand;
        btnIntMais.TabStop = false;

        lblConfigHint.Location = new Point(28, 152);
        lblConfigHint.Size = new Size(408, 18);
        lblConfigHint.Font = new Font("Segoe UI", 8.5F);
        lblConfigHint.TextAlign = ContentAlignment.MiddleCenter;
        lblConfigHint.Text = "Mínimo 15s · vale para todos os apps monitorados";
        lblConfigHint.Tag = "muted";

        btnConfigFechar.Location = new Point(28, 212);
        btnConfigFechar.Size = new Size(408, 40);
        btnConfigFechar.FlatStyle = FlatStyle.Flat;
        btnConfigFechar.FlatAppearance.BorderSize = 1;
        btnConfigFechar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnConfigFechar.Text = "Fechar";
        btnConfigFechar.Cursor = Cursors.Hand;

        panelConfigCard.Controls.Add(lblConfigTitulo);
        panelConfigCard.Controls.Add(lblConfigSub);
        panelConfigCard.Controls.Add(btnIntMenos);
        panelConfigCard.Controls.Add(lblIntValor);
        panelConfigCard.Controls.Add(btnIntMais);
        panelConfigCard.Controls.Add(lblConfigHint);
        panelConfigCard.Controls.Add(btnConfigFechar);

        panelOverlay.Controls.Add(panelConfigCard);

        // ---------- Form ----------
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(584, 581);
        Controls.Add(panelConteudo);   // fill (fundo)
        Controls.Add(panelBrand);      // top
        Controls.Add(panelOverlay);    // fill (por cima quando visível)

        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Apps Monitor";
        Name = "FormMain";

        ResumeLayout(false);
    }
}
