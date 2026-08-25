using AppsMonitor.Controls;

namespace AppsMonitor.Theming;

public enum Tema { Escuro, Claro }

/// <summary>
/// Paletas de cor e aplicação de tema (claro/escuro) a toda a árvore de controles.
/// A barra de marca (vermelho) é constante nos dois temas.
///
/// Convenção de Tag nos controles:
///   "marca"        -> painel da barra de marca (fundo vermelho)
///   "marca-texto"  -> texto branco sobre a marca
///   "marca-muted"  -> texto branco esmaecido sobre a marca
///   "card"         -> painel com fundo de card
///   "muted"        -> texto secundário
///   "acento"       -> valor de destaque (verde)
/// </summary>
public static class ThemeManager
{
    public record Paleta(
        Color Fundo,
        Color FundoCard,
        Color Texto,
        Color TextoMuted,
        Color Marca,
        Color Ok,
        Color Andamento,
        Color Borda);

    public static Paleta Escuro { get; } = new(
        Fundo:      Color.FromArgb(20, 20, 20),
        FundoCard:  Color.FromArgb(32, 32, 32),
        Texto:      Color.FromArgb(235, 235, 235),
        TextoMuted: Color.FromArgb(150, 150, 150),
        Marca:      Color.FromArgb(107, 16, 16),
        Ok:         Color.FromArgb(90, 180, 90),
        Andamento:  Color.FromArgb(210, 160, 60),
        Borda:      Color.FromArgb(55, 55, 55));

    public static Paleta Claro { get; } = new(
        Fundo:      Color.FromArgb(245, 245, 245),
        FundoCard:  Color.White,
        Texto:      Color.FromArgb(25, 25, 25),
        TextoMuted: Color.FromArgb(110, 110, 110),
        Marca:      Color.FromArgb(107, 16, 16),
        Ok:         Color.FromArgb(40, 140, 40),
        Andamento:  Color.FromArgb(180, 120, 20),
        Borda:      Color.FromArgb(220, 220, 220));

    public static Tema TemaAtual { get; private set; } = Tema.Escuro;
    public static Paleta Atual => TemaAtual == Tema.Escuro ? Escuro : Claro;

    public static void Definir(Tema tema) => TemaAtual = tema;

    /// <summary>
    /// Aplica a paleta atual a partir de um controle raiz (normalmente o FormMain).
    /// </summary>
    public static void Aplicar(Control raiz)
    {
        var p = Atual;
        raiz.BackColor = p.Fundo;
        raiz.ForeColor = p.Texto;
        AplicarRecursivo(raiz, p);
    }

    private static void AplicarRecursivo(Control ctrl, Paleta p)
    {
        foreach (Control filho in ctrl.Controls)
        {
            // Cards cuidam da própria pintura.
            if (filho is AppItemControl card)
            {
                card.AplicarTema(p.Fundo, p.FundoCard, p.Texto, p.TextoMuted, p.Borda, p.Ok, p.Andamento);
                continue;
            }

            if (filho is SummaryCard summary)
            {
                summary.AplicarTema(p.Fundo, p.Texto, p.TextoMuted, p.Ok, p.Borda);
                continue;
            }

            if (filho is ToggleSwitch tg)
            {
                tg.BackColor = (tg.Parent?.Tag as string) == "marca" ? p.Marca : p.Fundo;
                tg.CorLigado = p.Ok;
                tg.CorDesligado = Color.FromArgb(80, 80, 80);
                tg.CorPino = Color.White;
                continue;
            }

            switch (filho.Tag as string)
            {
                case "marca":
                    filho.BackColor = p.Marca;
                    break;
                case "marca-texto":
                    filho.BackColor = p.Marca;
                    filho.ForeColor = Color.White;
                    break;
                case "marca-muted":
                    filho.BackColor = p.Marca;
                    filho.ForeColor = Color.FromArgb(225, 205, 205);
                    break;
                case "card":
                    filho.BackColor = p.FundoCard;
                    filho.ForeColor = p.Texto;
                    break;
                case "muted":
                    filho.ForeColor = p.TextoMuted;
                    break;
                case "acento":
                    filho.ForeColor = p.Ok;
                    break;
                default:
                    AplicarPadrao(filho, p);
                    break;
            }

            AplicarRecursivo(filho, p);
        }
    }

    private static void AplicarPadrao(Control filho, Paleta p)
    {
        switch (filho)
        {
            case Button b:
                b.BackColor = p.FundoCard;
                b.ForeColor = p.Texto;
                b.FlatAppearance.BorderColor = p.Borda;
                break;
            case Panel:
                filho.BackColor = p.Fundo;
                filho.ForeColor = p.Texto;
                break;
            case Label:
                filho.ForeColor = p.Texto;
                break;
        }
    }
}
