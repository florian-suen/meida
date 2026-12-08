using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Meida.Desktop.ViewModels;

namespace Meida.Desktop.Views;

public class TimelineScrubber : Control
{
    public static readonly StyledProperty<double> MinimumProperty =
        AvaloniaProperty.Register<TimelineScrubber, double>(nameof(Minimum));

    public double Minimum
    {
        get => GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<TimelineScrubber, double>(nameof(Maximum), 100.0);

    public double Maximum
    {
        get => GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<TimelineScrubber, double>(nameof(Value));

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private bool _isDragging;
    private double _dragValue; // ✅ Track drag position separately

    private static readonly IBrush TrackBrush = new SolidColorBrush(Color.Parse("#2A2A2A"));
    private static readonly IBrush ProgressBrush = new SolidColorBrush(Color.Parse("#AD3341"));
    private static readonly IBrush ThumbBrush = Brushes.White;
    private static readonly IBrush DragPreviewBrush = new SolidColorBrush(Color.Parse("#5A5A5A"));

    static TimelineScrubber()
    {
        AffectsRender<TimelineScrubber>(ValueProperty, MinimumProperty, MaximumProperty);
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        double trackHeight = 6;
        var trackY = (height - trackHeight) / 2;


        var trackRect = new Rect(0, trackY, width, trackHeight);
        context.DrawRectangle(TrackBrush, null, trackRect, 3, 3);


        var range = Maximum - Minimum;
        var progress = range > 0 ? (Value - Minimum) / range : 0;
        var progressWidth = progress * width;


        if (_isDragging)
        {
            var dragProgress = range > 0 ? (_dragValue - Minimum) / range : 0;
            var dragWidth = dragProgress * width;
            var dragRect = new Rect(0, trackY, dragWidth, trackHeight);
            context.DrawRectangle(DragPreviewBrush, null, dragRect, 3, 3);
        }
        else
        {
            if (progressWidth > 0)
            {
                var progressRect = new Rect(0, trackY, progressWidth, trackHeight);
                context.DrawRectangle(ProgressBrush, null, progressRect, 3, 3);
            }
        }


        double thumbRadius = 8;
        var thumbX = _isDragging ? (_dragValue - Minimum) / range * width : progressWidth;
        var thumbY = height / 2;
        var thumbRect = new Rect(thumbX - thumbRadius, thumbY - thumbRadius, thumbRadius * 2, thumbRadius * 2);
        context.DrawEllipse(ThumbBrush, null, thumbRect);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        _isDragging = true;

        if (DataContext is SongPlayerViewModel vm) vm.IsScrubbing = true;

        UpdateValueFromPointer(e.GetPosition(this));
        var pos = e.GetPosition(this);
        var width = Bounds.Width;
        if (width > 0)
        {
            var ratio = Math.Clamp(pos.X / width, 0, 1);
            var range = Maximum - Minimum;
            _dragValue = Minimum + ratio * range;
        }

        InvalidateVisual();
        e.Pointer.Capture(this);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_isDragging)
        {
            UpdateValueFromPointer(e.GetPosition(this));
            var pos = e.GetPosition(this);
            var width = Bounds.Width;
            if (width > 0)
            {
                var ratio = Math.Clamp(pos.X / width, 0, 1);
                var range = Maximum - Minimum;
                _dragValue = Minimum + ratio * range;
            }

            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        if (_isDragging)
        {
            _isDragging = false;

            UpdateValueFromPointer(e.GetPosition(this));
            Value = _dragValue;
            if (DataContext is SongPlayerViewModel vm) vm.IsScrubbing = false;
            e.Pointer.Capture(null);
            InvalidateVisual();
        }
    }


    private void UpdateValueFromPointer(Point position)
    {
        var width = Bounds.Width;
        if (width <= 0) return;
        var ratio = Math.Clamp(position.X / width, 0, 1);
        var range = Maximum - Minimum;
        Value = Minimum + ratio * range;
    }
    
    
}