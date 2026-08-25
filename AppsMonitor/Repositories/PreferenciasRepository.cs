using System.Text.Json;

namespace AppsMonitor.Repositories;

/// <summary>
/// Preferências simples do usuário: tema e estado do monitor global.
/// </summary>
public class Preferencias
{
    public string Tema { get; set; } = "Escuro";   // "Escuro" | "Claro"
    public bool MonitorAtivo { get; set; } = true;  // estado do monitor global
    public int IntervaloSegundos { get; set; } = 60; // intervalo de verificação (piso 15s)
}

/// <summary>
/// Persistência das preferências em prefs.json, separado da config de apps.
/// </summary>
public class PreferenciasRepository
{
    private static readonly string _pasta =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "AppsMonitor");

    private static readonly string _arquivo =
        Path.Combine(_pasta, "prefs.json");

    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public Preferencias Carregar()
    {
        try
        {
            if (!File.Exists(_arquivo))
                return new Preferencias();

            var json = File.ReadAllText(_arquivo);
            return JsonSerializer.Deserialize<Preferencias>(json, _opts) ?? new Preferencias();
        }
        catch
        {
            return new Preferencias();
        }
    }

    public void Salvar(Preferencias prefs)
    {
        try
        {
            Directory.CreateDirectory(_pasta);
            var json = JsonSerializer.Serialize(prefs, _opts);
            File.WriteAllText(_arquivo, json, System.Text.Encoding.UTF8);
        }
        catch
        {
            // Preferência não é crítica — falha silenciosa.
        }
    }
}
