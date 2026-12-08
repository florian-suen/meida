using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Meida.Desktop.ViewModels;

namespace Meida.Desktop.Views;

public class TabNotesRenderer : Control
{
    public static readonly StyledProperty<Song?> SongProperty =
        AvaloniaProperty.Register<TabNotesRenderer, Song?>(nameof(Song));

    public Song? Song
    {
        get => GetValue(SongProperty);
        set => SetValue(SongProperty, value);
    }

    public static readonly StyledProperty<double> PlayheadXProperty =
        AvaloniaProperty.Register<TabNotesRenderer, double>(nameof(PlayheadX));

    public double PlayheadX
    {
        get => GetValue(PlayheadXProperty);
        set => SetValue(PlayheadXProperty, value);
    }


    private static readonly IBrush FillBrush = Brushes.SteelBlue;
    private static readonly IBrush TextBrush = Brushes.White;
    private static readonly IBrush ArtBrush = new SolidColorBrush(Color.Parse("#CB599F"));
    private static readonly Pen StrokePen = new(new SolidColorBrush(Color.Parse("#ACADCB")));
    private static readonly Typeface FretTypeface = new("Default", FontStyle.Normal, FontWeight.Bold);
    private static readonly Typeface ArtTypeface = new("Default", FontStyle.Normal, FontWeight.SemiBold);

    public static readonly StyledProperty<double> ViewportOffsetXProperty =
        AvaloniaProperty.Register<TabNotesRenderer, double>(nameof(ViewportOffsetX));

    public double ViewportOffsetX
    {
        get => GetValue(ViewportOffsetXProperty);
        set => SetValue(ViewportOffsetXProperty, value);
    }

    public static readonly StyledProperty<double> ViewportWidthProperty =
        AvaloniaProperty.Register<TabNotesRenderer, double>(nameof(ViewportWidth));

    public double ViewportWidth
    {
        get => GetValue(ViewportWidthProperty);
        set => SetValue(ViewportWidthProperty, value);
    }

    static TabNotesRenderer()
    {
        AffectsRender<TabNotesRenderer>(
            SongProperty,
            PlayheadXProperty,
            ViewportOffsetXProperty,
            ViewportWidthProperty);
    }

    public override void Render(DrawingContext context)
    {
        if (Song?.Tab?.TabNotes == null)
            return;

        double leftPad = Song.Tab.LeftPad;
        var viewportWidth = ViewportWidth > 0 ? ViewportWidth : 700;
        var visibleStart = ViewportOffsetX - 1000;
        var visibleEnd = ViewportOffsetX + viewportWidth + 1000;

        var slidePen = new Pen(Brushes.CornflowerBlue, 2);

        for (var i = 0; i < Song.Tab.TabNotes.Count; i++)
        {
            var note = Song.Tab.TabNotes[i];
            var x = leftPad + note.TimelineX;

            
            if (x + 32 < visibleStart || x > visibleEnd)
                continue;

            var y = note.TabY;
            var cx = x + 8;
            var cy = y + 8;

            var rect = new Rect(x, y, 16, 16);
            context.DrawEllipse(FillBrush, StrokePen, rect);

            if (!string.IsNullOrEmpty(note.MainFretDisplay))
            {
                var textLayout = new TextLayout(
                    note.MainFretDisplay,
                    FretTypeface,
                    10,
                    TextBrush);

                textLayout.Draw(
                    context,
                    new Point(
                        cx - textLayout.Width / 2,
                        cy - textLayout.Height / 2));
            }

            if (note.HasArticulation)
            {
                var artText = note.Articulation ?? "";

                var isSlideUp = artText.Contains("/");
                var isSlideDown = artText.Contains("\\");

                if (isSlideUp || isSlideDown)
                {
                    // ✅ Slide line always drawn
                    double slideLength = 15;
                    var endX = cx + slideLength;
                    var endY = isSlideUp ? cy - 10 : cy + 10;

                    context.DrawLine(slidePen, new Point(cx + 10, cy - 2), new Point(endX, endY));


                    if (note.HasTargetFret && note.TargetFret != null)
                    {
                        var targetFretText = note.TargetFret.ToString();
                        var targetFretLayout = new TextLayout(
                            targetFretText,
                            FretTypeface,
                            10,
                            TextBrush);

                        targetFretLayout.Draw(
                            context,
                            new Point(
                                endX - targetFretLayout.Width / 2 + 4,
                                endY - targetFretLayout.Height / 2));
                    }
                }
                else
                {
                    if (note.HasTargetFret && note.TargetFret != null)
                        artText += note.TargetFret;

                    if (!string.IsNullOrEmpty(artText))
                    {
                        var artLayout = new TextLayout(artText, ArtTypeface, 10, ArtBrush);
                        artLayout.Draw(context, new Point(cx + 9, cy - 13));
                    }
                }
            }
        }
    }
}