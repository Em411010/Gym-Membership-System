using GymMembership.Data;
using Microsoft.UI.Xaml;

namespace GymMembership;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        this.InitializeComponent();
        this.UnhandledException += App_UnhandledException;
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        var errorPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GymMembership", "crash.log");
        Directory.CreateDirectory(Path.GetDirectoryName(errorPath)!);
        File.AppendAllText(errorPath, $"[{DateTime.Now}] {e.Exception}\n\n");
        e.Handled = true;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            // Initialize database
            using (var db = new GymDbContext())
            {
                DbInitializer.Initialize(db);
            }

            _window = new MainWindow();
            _window.Activate();
        }
        catch (Exception ex)
        {
            var errorPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "GymMembership", "crash.log");
            Directory.CreateDirectory(Path.GetDirectoryName(errorPath)!);
            File.AppendAllText(errorPath, $"[{DateTime.Now}] LAUNCH: {ex}\n\n");
        }
    }

    public static Window? MainWindow { get; set; }
}
