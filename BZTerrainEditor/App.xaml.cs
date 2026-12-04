using System.Windows;

namespace BZTerrainEditor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Safety net: turn any uncaught UI-thread exception (e.g. a bad
            // parameter edit) into a visible message instead of a hard crash.
            DispatcherUnhandledException += (_, args) =>
            {
                MessageBox.Show(
                    "An unexpected error occurred:\n\n" + args.Exception.Message,
                    "BZTerrainEditor",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                args.Handled = true;
            };

            base.OnStartup(e);
        }
    }

}
