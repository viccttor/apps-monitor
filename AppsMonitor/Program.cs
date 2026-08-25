using AppsMonitor.Forms;

namespace AppsMonitor;

static class Program
{
    /// <summary>
    ///  Ponto de entrada da aplicação.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormMain());
    }
}
