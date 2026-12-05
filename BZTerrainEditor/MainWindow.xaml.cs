using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MahApps.Metro.Controls;
using BZTerrainEditor.Controls;
using BZTerrainEditor.Engine.Types;
using BZTerrainEditor.ViewModels;
using BZTerrainEditor.Views;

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

        // The single full-size preview window (created on demand, then reused — the old system's behavior).
        private ImagePreviewWindow? _imagePreviewWindow;

        public MainWindow()
        {
            ViewModel = new EditorViewModel();
            InitializeComponent();
            DataContext = ViewModel;

            // Image Preview nodes: live thumbnails + click-to-open full-size window.
            canvas.PreviewImageResolver = PreviewImage;
            canvas.PreviewRequested += OnPreviewRequested;
            ViewModel.RunCompleted += OnRunCompleted;
        }

        /// <summary>The image on a preview-capable node's image output (null when the node isn't preview-capable).</summary>
        private object? PreviewImage(BZTerrainEditor.Engine.Presentation.ObservableNode node)
            => node.Node.Type is BZTerrainEditor.Engine.Core.IImagePreviewNodeType preview
                ? ViewModel.GetNodeOutput(node, preview.ImageOutput)
                : null;

        /// <summary>After a run: refresh every on-canvas thumbnail and the open preview window (if any).</summary>
        private void OnRunCompleted(object? sender, EventArgs e)
        {
            canvas.RefreshImagePreviews();
            RefreshOpenPreview();
        }

        /// <summary>Re-reads the image the open preview window is showing for its node.</summary>
        private void RefreshOpenPreview()
        {
            if (_imagePreviewWindow is { IsVisible: true, Node: { } node })
                _imagePreviewWindow.SetImage(PreviewImage(node) as ImageMap8);
        }

        /// <summary>Opens (or reuses) the full-size preview window for an Image Preview node.</summary>
        private void OnPreviewRequested(object? sender, ImagePreviewEventArgs e)
        {
            if (_imagePreviewWindow is null || !_imagePreviewWindow.IsVisible)
            {
                _imagePreviewWindow = new ImagePreviewWindow
                {
                    Owner = this,
                    Node = e.Node,
                };
                _imagePreviewWindow.RefreshRequested += (s, ev) => RefreshOpenPreview();
                _imagePreviewWindow.Closed += (s, ev) => _imagePreviewWindow = null;
                _imagePreviewWindow.Show(); // non-modal, like the old system
            }
            else
            {
                _imagePreviewWindow.Activate();
            }
            _imagePreviewWindow.SetImage(e.Image);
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