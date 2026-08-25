using System.Drawing.Drawing2D;

namespace AppsMonitor.Controls;

/// <summary>
/// Interruptor on/off desenhado (estilo dos mockups).
/// </summary>
public class ToggleSwitch : Control
{
    private bool _ligado;

    public event EventHandler? CheckedChanged;

    public bool Checked
    {
        get => _ligado;
        set
        {
            if (_ligado == value) return;
            _ligado = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Atualiza o estado sem disparar CheckedChanged (uso interno da UI).</summary>
    public void DefinirSemEvento(bool valor)
    {
        _ligado = valor;
        Invalidate();
    }

    public Color CorLigado { get; set; } = Color.FromArgb(90, 180, 90);
    public Color CorDesligado { get; set; } = Color.FromArgb(80, 80, 80);
    public Color CorPino { get; set; } = Color.White;

    public ToggleSwitch()
    {
        SetStyle(
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw, true);
        Size = new Size(44, 22);
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            Checked = !Checked;   // dispara CheckedChanged
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var trilho = new SolidBrush(_ligado ? CorLigado : CorDesligado))
        using (var path = UiDraw.CaminhoArredondado(rect, Height / 2))
            g.FillPath(trilho, path);

        int d = Height - 6;
        int x = _ligado ? Width - d - 3 : 3;
        using var pino = new SolidBrush(CorPino);
        g.FillEllipse(pino, x, 3, d, d);
    }
}
