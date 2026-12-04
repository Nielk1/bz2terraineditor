using System.Windows;
using BZTerrainEditor.Engine.Presentation;
using BZTerrainEditor.Engine.Types;
using BZTerrainEditor.Util;

namespace BZTerrainEditor.Views;

/// <summary>
/// A full-size, non-modal image inspection window (restored from the old preview node's behavior).
/// The host reuses one instance per app: it is created when first requested, then activated and
/// refreshed with the node's latest image (e.g. after each Run).
/// </summary>
public partial class ImagePreviewWindow : Window
{
    /// <summary>The Image Preview node this window is currently showing (host-assigned).</summary>
    public ObservableNode? Node { get; set; }

    /// <summary>The image currently displayed.</summary>
    public ImageMap8? Image { get; private set; }

    /// <summary>Raised when the user clicks Refresh (the host re-reads the node's output).</summary>
    public event EventHandler? RefreshRequested;

    public ImagePreviewWindow()
    {
        InitializeComponent();
        SetImage(null);
    }

    /// <summary>Updates the displayed image (or the "no image yet" state when null).</summary>
    public void SetImage(ImageMap8? image)
    {
        Image = image;
        if (image is null)
        {
            picture.Source = null;
            caption.Text = "No image yet — run the workflow, then press Refresh.";
            return;
        }
        picture.Source = Imaging.ToBitmapSource(image);
        caption.Text = $"{image.W} × {image.H} px · {image.Format}";
    }

    private void OnRefreshClick(object sender, RoutedEventArgs e) => RefreshRequested?.Invoke(this, EventArgs.Empty);

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();
}