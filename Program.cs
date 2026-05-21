using SchoolLibraryManager.Database;
using SchoolLibraryManager.Forms;

namespace SchoolLibraryManager;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        DatabaseInitializer.EnsureDatabase();
        Application.Run(new LoginForm());
    }
}
