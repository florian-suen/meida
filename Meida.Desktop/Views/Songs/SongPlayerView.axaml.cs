using Avalonia.Controls;

namespace Meida.Desktop.Views.Songs;

public partial class SongPlayerView : UserControl
{
    public SongPlayerView()
    {
        InitializeComponent();
    }

    /*private void TabScrollViewer_OnScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        UpdateRendererViewport();

        if (DataContext is SongPlayerViewModel vm) vm.SyncViewportOffsetFromScroll(TabScrollViewer.Offset.X);
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateRendererViewport();
    }

    private void UpdateRendererViewport()
    {
        if (NotesRenderer == null || TabScrollViewer == null)
            return;

        NotesRenderer.ViewportOffsetX = TabScrollViewer.Offset.X;
        NotesRenderer.ViewportWidth = TabScrollViewer.Bounds.Width > 0
            ? TabScrollViewer.Bounds.Width
            : 700;

        NotesRenderer.InvalidateVisual();
    }*/
}