namespace AppsMonitor.Controls;

partial class AppItemControl
{
    private System.ComponentModel.IContainer components = null;

    private Label lblNome = null!;
    private Label lblAviso = null!;
    private Label lblCaminho = null!;
    private Label lblInstanciasTitulo = null!;
    private Label lblValor = null!;
    private Button btnMenos = null!;
    private Button btnMais = null!;
    private Button btnRemover = null!;
    private ToggleSwitch toggle = null!;
    private ToolTip toolTip = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _iconeApp?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        lblNome = new Label();
        lblAviso = new Label();
        lblCaminho = new Label();
        lblInstanciasTitulo = new Label();
        lblValor = new Label();
        btnMenos = new Button();
        btnMais = new Button();
        btnRemover = new Button();
        toggle = new ToggleSwitch();
        toolTip = new ToolTip(components);

        SuspendLayout();

        // lblNome
        lblNome.Location = new Point(64, 13);
        lblNome.Size = new Size(320, 20);
        lblNome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNome.AutoEllipsis = true;

        // lblAviso (⚠)
        lblAviso.Location = new Point(388, 13);
        lblAviso.Size = new Size(24, 20);
        lblAviso.Font = new Font("Segoe UI", 10F);
        lblAviso.Text = "⚠";
        lblAviso.ForeColor = Color.FromArgb(210, 160, 60);
        lblAviso.Visible = false;

        // lblCaminho
        lblCaminho.Location = new Point(64, 35);
        lblCaminho.Size = new Size(348, 18);
        lblCaminho.Font = new Font("Segoe UI", 8.25F);
        lblCaminho.AutoEllipsis = true;

        // lblInstanciasTitulo
        lblInstanciasTitulo.Location = new Point(64, 63);
        lblInstanciasTitulo.AutoSize = true;
        lblInstanciasTitulo.Font = new Font("Segoe UI", 8.5F);
        lblInstanciasTitulo.Text = "Instâncias";

        // btnMenos
        btnMenos.Location = new Point(148, 59);
        btnMenos.Size = new Size(28, 24);
        btnMenos.Text = "−"; // minus
        btnMenos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenos.FlatStyle = FlatStyle.Flat;
        btnMenos.FlatAppearance.BorderSize = 1;
        btnMenos.Cursor = Cursors.Hand;
        btnMenos.TabStop = false;

        // lblValor
        lblValor.Location = new Point(178, 60);
        lblValor.Size = new Size(42, 22);
        lblValor.TextAlign = ContentAlignment.MiddleCenter;
        lblValor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        // btnMais
        btnMais.Location = new Point(222, 59);
        btnMais.Size = new Size(28, 24);
        btnMais.Text = "+";
        btnMais.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMais.FlatStyle = FlatStyle.Flat;
        btnMais.FlatAppearance.BorderSize = 1;
        btnMais.Cursor = Cursors.Hand;
        btnMais.TabStop = false;

        // toggle
        toggle.Location = new Point(430, 20);
        toggle.Size = new Size(44, 22);

        // btnRemover (lixeira - Segoe MDL2 Assets)
        btnRemover.Location = new Point(486, 18);
        btnRemover.Size = new Size(30, 26);
        btnRemover.Text = "";
        btnRemover.Font = new Font("Segoe MDL2 Assets", 10F);
        btnRemover.FlatStyle = FlatStyle.Flat;
        btnRemover.FlatAppearance.BorderSize = 0;
        btnRemover.Cursor = Cursors.Hand;
        btnRemover.TabStop = false;

        // AppItemControl
        Controls.Add(lblNome);
        Controls.Add(lblAviso);
        Controls.Add(lblCaminho);
        Controls.Add(lblInstanciasTitulo);
        Controls.Add(btnMenos);
        Controls.Add(lblValor);
        Controls.Add(btnMais);
        Controls.Add(toggle);
        Controls.Add(btnRemover);

        Size = new Size(540, 92);
        Margin = new Padding(0, 0, 0, 10);

        ResumeLayout(false);
        PerformLayout();
    }
}
