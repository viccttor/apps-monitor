using System.Text.Json;
using AppsMonitor.Models;

namespace AppsMonitor.Repositories;

/// <summary>
/// Persistência da lista de aplicações monitoradas em config.json,
/// dentro de C:\ProgramData\AppsMonitor\.
/// </summary>
public class AppConfigRepository
{
    private static readonly string _pasta =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "AppsMonitor");

    private static readonly string _arquivo =
        Path.Combine(_pasta, "config.json");

    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public List<MonitoredApp> Carregar()
    {
        try
        {
            if (!File.Exists(_arquivo))
                return [];

            var json = File.ReadAllText(_arquivo);
            return JsonSerializer.Deserialize<List<MonitoredApp>>(json, _opts) ?? [];
        }
        catch (Exception ex)
        {
            try
            {
                // Garante a pasta antes de gravar o log — nunca trava a aplicação.
                Directory.CreateDirectory(_pasta);
                File.AppendAllText(
                    Path.Combine(_pasta, "error.log"),
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Erro ao carregar config: {ex.Message}{Environment.NewLine}",
                    System.Text.Encoding.UTF8);
            }
            catch
            {
                // Se nem o log puder ser gravado, ignora silenciosamente.
            }
            return [];
        }
    }

    public bool Salvar(List<MonitoredApp> lista)
    {
        try
        {
            Directory.CreateDirectory(_pasta);
            var json = JsonSerializer.Serialize(lista, _opts);
            File.WriteAllText(_arquivo, json, System.Text.Encoding.UTF8);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(
                "Sem permissão para gravar a configuração.\nExecute o Apps Monitor como Administrador.",
                "Permissão negada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro ao salvar configuração: {ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }

    public string ObterCaminhoConfig() => _arquivo;
}
