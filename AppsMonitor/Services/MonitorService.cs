using System.Diagnostics;
using AppsMonitor.Models;

namespace AppsMonitor.Services;

/// <summary>
/// Estado de cada aplicação após uma verificação.
/// </summary>
public enum EstadoApp
{
    Ok,          // instâncias abertas >= esperadas
    Abrindo,     // faltam instâncias; o monitor está abrindo até chegar na quantidade
    Desativado   // monitoramento do app desligado
}

/// <summary>
/// Lógica pura de monitoramento: conta as instâncias abertas de cada app
/// (filtrando pelo caminho do executável) e, se faltar, abre as que faltam.
/// Não referencia nenhum controle de UI.
/// </summary>
public class MonitorService
{
    public record ResultadoVerificacao(
        MonitoredApp App,
        int InstanciasEncontradas,
        int InstanciasAbertas,   // quantas o monitor abriu neste ciclo
        EstadoApp Estado);

    /// <summary>
    /// Resultado de um ciclo: os itens verificados + o tempo gasto apenas na
    /// contagem das instâncias (não inclui as pausas de abertura).
    /// </summary>
    public record VerificacaoResultado(
        List<ResultadoVerificacao> Resultados,
        long TempoChecagemMs);

    public VerificacaoResultado Verificar(List<MonitoredApp> apps)
    {
        var resultados = new List<ResultadoVerificacao>();
        var swChecagem = new Stopwatch();

        foreach (var app in apps)
        {
            // Apps inativas não são verificadas nem abertas.
            if (!app.Ativo)
            {
                resultados.Add(new ResultadoVerificacao(app, 0, 0, EstadoApp.Desativado));
                continue;
            }

            try
            {
                app.ExecutavelEncontrado = File.Exists(app.CaminhoExecutavel);

                swChecagem.Start();
                int encontradas = ContarInstancias(app.CaminhoExecutavel);
                swChecagem.Stop();
                int abertas = 0;
                EstadoApp estado;

                if (encontradas >= app.InstanciasEsperadas)
                {
                    // Excedente NÃO é encerrado automaticamente aqui — isso é feito
                    // pela UI, com confirmação do usuário, ao reduzir a quantidade.
                    estado = EstadoApp.Ok;
                }
                else if (app.ExecutavelEncontrado)
                {
                    // Abre 1 instância por segundo, até completar a quantidade.
                    abertas = AbrirComCadencia(app.CaminhoExecutavel, encontradas, app.InstanciasEsperadas);
                    encontradas += abertas;
                    estado = encontradas >= app.InstanciasEsperadas ? EstadoApp.Ok : EstadoApp.Abrindo;
                }
                else
                {
                    // Sem executável no disco não há como abrir; segue pendente.
                    estado = EstadoApp.Abrindo;
                }

                app.UltimaVerificacao = DateTime.Now;
                resultados.Add(new ResultadoVerificacao(app, encontradas, abertas, estado));
            }
            catch (Exception)
            {
                // Nunca quebra o loop por causa de um app.
                if (swChecagem.IsRunning) swChecagem.Stop();
                resultados.Add(new ResultadoVerificacao(app, 0, 0, EstadoApp.Abrindo));
            }
        }

        return new VerificacaoResultado(resultados, swChecagem.ElapsedMilliseconds);
    }

    /// <summary>
    /// Conta processos cujo executável é exatamente o caminho monitorado.
    /// </summary>
    private static int ContarInstancias(string caminhoExecutavel)
    {
        if (string.IsNullOrWhiteSpace(caminhoExecutavel))
            return 0;

        var nomeProcesso = Path.GetFileNameWithoutExtension(caminhoExecutavel);
        if (string.IsNullOrEmpty(nomeProcesso))
            return 0;

        string alvo;
        try
        {
            alvo = Path.GetFullPath(caminhoExecutavel);
        }
        catch
        {
            alvo = caminhoExecutavel;
        }

        int total = 0;

        foreach (var p in Process.GetProcessesByName(nomeProcesso))
        {
            try
            {
                var caminhoProc = p.MainModule?.FileName;
                if (caminhoProc is not null &&
                    string.Equals(Path.GetFullPath(caminhoProc), alvo, StringComparison.OrdinalIgnoreCase))
                {
                    total++;
                }
            }
            catch
            {
                // MainModule pode lançar (acesso negado, bitness diferente, processo
                // encerrando). Nesse caso conta como correspondência para não abrir
                // instâncias duplicadas por engano.
                total++;
            }
            finally
            {
                p.Dispose();
            }
        }

        return total;
    }

    /// <summary>
    /// Conta as instâncias em execução do caminho informado (uso da UI).
    /// </summary>
    public int ContarEmExecucao(string caminhoExecutavel) => ContarInstancias(caminhoExecutavel);

    /// <summary>
    /// Encerra 'quantidade' instâncias excedentes do executável, preferindo as
    /// mais recentes (preserva as que rodam há mais tempo). Retorna quantas fechou.
    /// Só encerra processos cujo caminho pôde ser confirmado — nunca mata um
    /// processo do qual não dá para confirmar a origem (evita matar algo alheio).
    /// </summary>
    public static int FecharExcedente(string caminhoExecutavel, int quantidade)
    {
        if (quantidade <= 0 || string.IsNullOrWhiteSpace(caminhoExecutavel))
            return 0;

        var nomeProcesso = Path.GetFileNameWithoutExtension(caminhoExecutavel);
        if (string.IsNullOrEmpty(nomeProcesso))
            return 0;

        string alvo;
        try { alvo = Path.GetFullPath(caminhoExecutavel); }
        catch { alvo = caminhoExecutavel; }

        var candidatos = new List<(Process proc, DateTime inicio)>();

        foreach (var p in Process.GetProcessesByName(nomeProcesso))
        {
            bool ehAlvo = false;
            try
            {
                var caminhoProc = p.MainModule?.FileName;
                ehAlvo = caminhoProc is not null &&
                         string.Equals(Path.GetFullPath(caminhoProc), alvo, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                // Não deu para confirmar o caminho — NÃO encerra (segurança).
                ehAlvo = false;
            }

            if (ehAlvo)
            {
                DateTime inicio;
                try { inicio = p.StartTime; } catch { inicio = DateTime.MinValue; }
                candidatos.Add((p, inicio));
            }
            else
            {
                p.Dispose();
            }
        }

        int fechadas = 0;
        // Mais recentes primeiro.
        foreach (var (proc, _) in candidatos.OrderByDescending(x => x.inicio).Take(quantidade))
        {
            try
            {
                proc.Kill();
                proc.WaitForExit(3000);
                fechadas++;
            }
            catch
            {
                // Não conseguiu encerrar esta — segue.
            }
        }

        foreach (var (proc, _) in candidatos)
        {
            try { proc.Dispose(); } catch { }
        }

        return fechadas;
    }

    /// <summary>
    /// Intervalo entre a abertura de cada instância (ms).
    /// </summary>
    private const int CadenciaAberturaMs = 3000;

    /// <summary>
    /// Abre as instâncias que faltam para chegar em 'esperado', uma a uma,
    /// respeitando um intervalo de 3s entre cada abertura. Retorna quantas iniciaram.
    /// </summary>
    private static int AbrirComCadencia(string caminhoExecutavel, int atual, int esperado)
    {
        int abertas = 0;
        var pastaTrabalho = Path.GetDirectoryName(caminhoExecutavel)
                            ?? Environment.CurrentDirectory;

        int faltando = esperado - atual;
        for (int i = 0; i < faltando; i++)
        {
            if (!IniciarUma(caminhoExecutavel, pastaTrabalho))
                break; // falhou ao iniciar o processo

            abertas++;

            // Espera 1s antes da próxima (não após a última).
            if (i < faltando - 1)
                Thread.Sleep(CadenciaAberturaMs);
        }

        return abertas;
    }

    private static bool IniciarUma(string caminhoExecutavel, string pastaTrabalho)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = caminhoExecutavel,
                UseShellExecute = true,
                WorkingDirectory = pastaTrabalho
            });
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
