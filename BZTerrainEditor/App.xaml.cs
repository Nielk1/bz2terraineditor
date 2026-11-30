using BZTerrainEditor.ViewModels;
using BZTerrainEditor.Views;
using NodeNetwork;
using NodeNetwork.ViewModels;
using NodeNetwork.Views;
using ReactiveUI;
using Splat;
using System.Configuration;
using System.Data;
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

            NNViewRegistrar.RegisterSplat();

            //Locator.CurrentMutable.Register(() => new SideBySideNodeView(), typeof(IViewFor<NodeViewModel>));
            //Locator.CurrentMutable.Register(() => new SideBySideNodeView(), typeof(IViewFor<Bz2TerImportViewModel>));

            //Locator.CurrentMutable.Register(() => new NodeView(), typeof(IViewFor<Bz2TerImportViewModel>));

            NodeRegistrationSystem.RegisterAll(GlobalNodeManager.Instance);

            base.OnStartup(e);
        }
    }

}
