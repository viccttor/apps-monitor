using System.Drawing.Drawing2D;

namespace AppsMonitor.Controls;

/// <summary>
/// Utilitários de desenho compartilhados (cantos arredondados).
/// </summary>
internal static class UiDraw
{
    public static GraphicsPath CaminhoArredondado(Rectangle r, int raio)
    {
        int d = raio * 2;
        var path = new GraphicsPath();

        if (d <= 0 || r.Width <= 0 || r.Height <= 0)
        {
            path.AddRectangle(r);
            path.CloseFigure();
            return path;
        }

        d = Math.Min(d, Math.Min(r.Width, r.Height));

        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
