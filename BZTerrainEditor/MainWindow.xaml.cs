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
    }
}