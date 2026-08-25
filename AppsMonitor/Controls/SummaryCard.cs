using System.Drawing.Drawing2D;

namespace AppsMonitor.Controls;

/// <summary>
/// Cartão de indicador do topo (número grande + título). Ex.: "4 / aplicações".
/// </summary>
public class SummaryCard : Control
{
    private int _valor;
    private string _titulo = string.Empty;

    private Color _corFundo = Color.FromArgb(20, 20, 20);
    private Color _corTexto = Color.FromArgb(235, 235, 235);
    private Color _corMuted = Color.FromArgb(150, 150, 150);
    private Color _corAcento = Color.FromArgb(90, 180, 90);
    private Color _corBorda = Color.FromArgb(55, 55, 55);

    /// <summary>Se true, o número é exibido na cor de acento (verde).</summary>
    public bool Destaque { get; set; }

    public int Valor
    {
        get => _valor;
        set { _valor = value; Invalidate(); }
    }

    public string Titulo
    {
        get => _titulo;
        set { _titulo = value; Invalidate(); }
    }

    public SummaryCard()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.ResizeRedraw, true);
        Size = new Size(176, 60);
    }

    public void AplicarTema(Color fundo, Color texto, Color muted, Color acento, Color borda)
    {
        _corFundo = fundo;
        _corTexto = texto;
        _corMuted = muted;
        _corAcento = acento;
        _corBorda = borda;
        BackColor = fundo;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var b = new SolidBrush(_corFundo))
        using (var path = UiDraw.CaminhoArredondado(r, 8))
            g.FillPath(b, path);
        using (var pen = new Pen(_corBorda))
        using (var path = UiDraw.CaminhoArredondado(r, 8))
            g.DrawPath(pen, path);

        using var fNum = new Font("Segoe UI", 18F, FontStyle.Bold);
        TextRenderer.DrawText(g, _valor.ToString(), fNum,
            new Point(12, 6), Destaque ? _corAcento : _corTexto);

        using var fTit = new Font("Segoe UI", 9F);
        TextRenderer.DrawText(g, _titulo, fTit,
            new Point(14, 38), _corMuted);
    }
}
