using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MahApps.Metro.Controls;
using BZTerrainEditor.ViewModels;

namespace BZTerrainEditor
{
    /// <summary>
    /// Main window: hosts the engine-driven <see cref="Controls.NodeCanvas"/> as the primary
    /// editing surface. All state and commands live in <see cref="EditorViewModel"/>; this class
    /// only wires the view model into the window.
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public EditorViewModel ViewModel { get; }

        public MainWindow()
        {
            ViewModel = new EditorViewModel();
            InitializeComponent();
            DataContext = ViewModel;
        }

        /// <summary>
        /// A plain-enum slot: commit the selected value. Deferred so the row isn't rebuilt while the
        /// combo is still mid item-generation; the view model's no-op guard stops any repeat.
        /// </summary>
        private void EnumCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox combo && combo.DataContext is ParameterEditor pe
                && Application.Current is { } app)
                app.Dispatcher.BeginInvoke(() => ViewModel.ApplyParameter(pe));
        }

        /// <summary>A [Flags] slot: the toggle button opens/closes the checkbox dropdown; commit when it closes.</summary>
        private void FlagToggle_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tb && tb.IsChecked == false && tb.DataContext is ParameterEditor pe)
                ViewModel.ApplyParameter(pe);
        }
    }
}