namespace AppsMonitor.Models;

/// <summary>
/// Representa uma aplicação monitorada: qual executável, quantas instâncias
/// devem estar abertas e se o monitoramento está ativo.
/// </summary>
public class MonitoredApp
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string CaminhoExecutavel { get; set; } = string.Empty;
    public int InstanciasEsperadas { get; set; } = 1;
    public bool Ativo { get; set; } = true;
    public DateTime? UltimaVerificacao { get; set; }
    public bool ExecutavelEncontrado { get; set; } = true;
}
