/*
    PaintPower/src/FileEditors/PaintEditor.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using PaintPower.ProjectSystem;
using System;
using System.Collections.Generic;
using System.IO;

using Toolbox.Accessibility.Translation;
using PaintPower.FileEditors.Tools.PaintEditorTools;
using PaintPower.FileEditors.Tools;
using System.Runtime.CompilerServices;
using Toolbox.Plumbing;
using Toolbox;
using Toolbox.Logging;

namespace PaintPower.FileEditors;

public partial class PaintEditor : FileEditor
{
    private readonly TempWorkspace _workspace;

    private WriteableBitmap _bitmap;

    private bool _isDrawing;
    private bool _placingOrigin;
    private Avalonia.Point _lastPoint;
    private Color _currentColor = Colors.Black;

    private bool _isPanning;
    private Avalonia.Point _panStart;
    private Vector _scrollStart;

    private readonly Stack<WriteableBitmap> _undoStack = new();
    private readonly Stack<WriteableBitmap> _redoStack = new();

    private enum ToolMode { Brush, Eraser, Bucket, Hand }
    private ToolMode _tool = ToolMode.Brush;

    public PaintEditor(string relativePath, TempWorkspace workspace)
    {
        _workspace = workspace;

        InitializeComponent();

        _bitmap = new WriteableBitmap(new PixelSize(800, 600), new Vector(96, 96),
                                          PixelFormat.Bgra8888, AlphaFormat.Premul);

        HueSlider.PropertyChanged += (_, __) =>
        {
            SVPicker.Hue = HueSlider.Value;
            UpdateColor();
        };

        SVPicker.PropertyChanged += (_, __) =>
        {
            UpdateColor();
        };

        OpacitySlider.PropertyChanged += (_, __) =>
        {
            UpdateColor();
        };

        CanvasImage.PointerPressed += OnPointerPressed;
        CanvasImage.PointerReleased += OnPointerReleased;
        CanvasImage.PointerMoved += OnPointerMoved;

        SaveButton.Click += (_, __) => Save();
        UndoButton.Click += (_, __) => Undo();
        RedoButton.Click += (_, __) => Redo();
        ClearButton.Click += (_, __) => Clear();
        SetOriginButton.Click += OnSetOrigin;
        ResizeImageButton.Click += OnResizeImage;

        ZoomSlider.PropertyChanged += (_, e) =>
        {
            if (e.Property == Slider.ValueProperty)
            {
                double scale = ZoomSlider.Value;
                ZoomContainer.LayoutTransform = new ScaleTransform(scale, scale);
                CheckerZoom.LayoutTransform = new ScaleTransform(scale, scale);
                CheckerZoom.InvalidateVisual();

                BrushCursor.Source = ResourceKit.AsBitmap(ResourceKit.Images.Cursors.Pencil);
                Log.QuickLog(BrushCursor.ToString());
                BrushCursor.RenderTransform = new ScaleTransform(scale, scale);

                pixelGrid.Zoom = scale;
                pixelGrid.InvalidateVisual();
            }
        };

        var scroll = this.FindControl<ScrollViewer>("CanvasScroll");
        scroll.PointerWheelChanged += OnPointerWheelChanged;
        scroll.PointerPressed += OnScrollPointerPressed;
        scroll.PointerReleased += OnScrollPointerReleased;
        scroll.PointerMoved += OnScrollPointerMoved;

        void ResetCursor()
        {
            CanvasImage.Cursor = new Cursor(StandardCursorType.Arrow);
            BrushCursor.IsVisible = false;
        }

        BrushButton.Click += (_, __) =>
        {
            _tool = ToolMode.Brush;
            _currentColor = Colors.Black;
            _isPanning = false;

            CanvasImage.Cursor = new Cursor(StandardCursorType.None);
            BrushCursor.IsVisible = true;
        };
        EraserButton.Click += (_, __) => { _tool = ToolMode.Eraser; _currentColor = Colors.White; _isPanning = false; ResetCursor(); };
        HandToolButton.Click += (_, __) => { _tool = ToolMode.Hand; _isPanning = true; ResetCursor(); };
        BucketButton.Click += (_, __) => { _tool = ToolMode.Bucket; _isPanning = false; ResetCursor(); };
    }

    public override void TranslateGUI()
    {
        base.TranslateGUI();

        BrushButton.Content = Translator.Map("Brush");
        EraserButton.Content = Translator.Map("Eraser");
        HandToolButton.Content = Translator.Map("Hand Tool");
        BucketButton.Content = Translator.Map("Bucket Fill");
        SaveButton.Content = Translator.Map("Save");
        UndoButton.Content = Translator.Map("Undo");
        RedoButton.Content = Translator.Map("Redo");
        ClearButton.Content = Translator.Map("Clear");
        SetOriginButton.Content = Translator.Map("Set Origin");
        ResizeImageButton.Content = Translator.Map("Resize");
        ZoomText.Text = Translator.Map("Zoom");
    }


    private void LoadOrCreateImage()
    {
        var fullPath = _workspace.MapToTemp(FullPath);

        try
        {
            if (File.Exists(fullPath))
            {
                using var fs = File.OpenRead(fullPath);
                var src = new Bitmap(fs);

                _bitmap = new WriteableBitmap(src.PixelSize, src.Dpi, PixelFormat.Bgra8888, AlphaFormat.Premul);

                using var fb = _bitmap.Lock();
                src.CopyPixels(new PixelRect(0, 0, src.PixelSize.Width, src.PixelSize.Height),
                               fb.Address, fb.RowBytes * fb.Size.Height, fb.RowBytes);
            }
            else
            {
                _bitmap = new WriteableBitmap(new PixelSize(800, 600), new Vector(96, 96),
                                              PixelFormat.Bgra8888, AlphaFormat.Premul);
            }
        }
        catch
        {
            _bitmap = new WriteableBitmap(new PixelSize(800, 600), new Vector(96, 96),
                                          PixelFormat.Bgra8888, AlphaFormat.Premul);
        }

        UpdateBitmapPresentation();
    }

    override public void Save()
    {
        var fullPath = _workspace.MapToTemp(FullPath);

        using var fs = File.Open(fullPath, FileMode.Create);
        _bitmap.Save(fs);

        MarkDirty();
    }

    public override void Activate()
    {
        LoadOrCreateImage();
    }

    private void OnSetOrigin(object? sender, RoutedEventArgs e)
    {
        _placingOrigin = !_placingOrigin;
        OriginOverlay.IsVisible = _placingOrigin;
        OriginOverlay.IsHitTestVisible = _placingOrigin;
        SetOriginButton.Content = _placingOrigin
            ? Translator.Map("Cancel")
            : Translator.Map("Set Origin");
        CanvasImage.Cursor = new Cursor(_placingOrigin ? StandardCursorType.Cross : StandardCursorType.Arrow);
        BrushCursor.IsVisible = !_placingOrigin && _tool == ToolMode.Brush;
    }

    private void OnOriginPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_placingOrigin)
            return;

        Point point = e.GetPosition(OriginOverlay);
        OriginHorizontal.Width = OriginOverlay.Bounds.Width;
        OriginVertical.Height = OriginOverlay.Bounds.Height;
        Canvas.SetLeft(OriginHorizontal, 0);
        Canvas.SetTop(OriginHorizontal, point.Y);
        Canvas.SetLeft(OriginVertical, point.X);
        Canvas.SetTop(OriginVertical, 0);
    }

    private void OnOriginPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!_placingOrigin || !e.GetCurrentPoint(OriginOverlay).Properties.IsLeftButtonPressed)
            return;

        Point point = e.GetPosition(OriginOverlay);
        int width = _bitmap.PixelSize.Width;
        int height = _bitmap.PixelSize.Height;
        double displayWidth = CanvasImage.Bounds.Width > 0 ? CanvasImage.Bounds.Width : width;
        double displayHeight = CanvasImage.Bounds.Height > 0 ? CanvasImage.Bounds.Height : height;
        int originX = Math.Clamp((int)Math.Round(point.X * width / displayWidth), 0, width);
        int originY = Math.Clamp((int)Math.Round(point.Y * height / displayHeight), 0, height);
        int newWidth = MakeEvenSize(2 * Math.Max(originX, width - originX));
        int newHeight = MakeEvenSize(2 * Math.Max(originY, height - originY));

        if (originX != newWidth / 2 || originY != newHeight / 2 || newWidth != width || newHeight != height)
        {
            var reframed = CreateTranslatedBitmap(
                newWidth,
                newHeight,
                newWidth / 2 - originX,
                newHeight / 2 - originY);
            RecordBitmapChange(reframed);
        }

        _placingOrigin = false;
        OriginOverlay.IsVisible = false;
        OriginOverlay.IsHitTestVisible = false;
        SetOriginButton.Content = Translator.Map("Set Origin");
        CanvasImage.Cursor = new Cursor(StandardCursorType.Arrow);
        e.Handled = true;
    }

    private static int MakeEvenSize(int value) => (value + 1) & ~1;

    private void OnResizeImage(object? sender, RoutedEventArgs e)
    {
        int width = decimal.ToInt32(ImageWidthBox.Value ?? 1);
        int height = decimal.ToInt32(ImageHeightBox.Value ?? 1);
        if (width <= 0 || height <= 0 || width > 8192 || height > 8192)
            return;

        if (width == _bitmap.PixelSize.Width && height == _bitmap.PixelSize.Height)
            return;

        int sourceX = Math.Max(0, (_bitmap.PixelSize.Width - width) / 2);
        int sourceY = Math.Max(0, (_bitmap.PixelSize.Height - height) / 2);
        int destinationX = Math.Max(0, (width - _bitmap.PixelSize.Width) / 2);
        int destinationY = Math.Max(0, (height - _bitmap.PixelSize.Height) / 2);
        int copyWidth = Math.Min(width, _bitmap.PixelSize.Width);
        int copyHeight = Math.Min(height, _bitmap.PixelSize.Height);

        RecordBitmapChange(CreateBitmap(width, height, sourceX, sourceY, destinationX, destinationY, copyWidth, copyHeight));
    }

    private WriteableBitmap CreateTranslatedBitmap(int width, int height, int offsetX, int offsetY)
    {
        return CreateBitmap(
            width,
            height,
            0,
            0,
            offsetX,
            offsetY,
            _bitmap.PixelSize.Width,
            _bitmap.PixelSize.Height);
    }

    private WriteableBitmap CreateBitmap(
        int width,
        int height,
        int sourceX,
        int sourceY,
        int destinationX,
        int destinationY,
        int copyWidth,
        int copyHeight)
    {
        var result = new WriteableBitmap(
            new PixelSize(width, height),
            _bitmap.Dpi,
            _bitmap.Format,
            _bitmap.AlphaFormat);

        unsafe
        {
            using var source = _bitmap.Lock();
            using var destination = result.Lock();
            Unsafe.InitBlock(
                destination.Address.ToPointer(),
                0,
                (uint)(destination.RowBytes * destination.Size.Height));

            for (int row = 0; row < copyHeight; row++)
            {
                byte* sourceRow = (byte*)source.Address.ToPointer() + (sourceY + row) * source.RowBytes + sourceX * 4;
                byte* destinationRow = (byte*)destination.Address.ToPointer() + (destinationY + row) * destination.RowBytes + destinationX * 4;
                Buffer.MemoryCopy(
                    sourceRow,
                    destinationRow,
                    destination.RowBytes - destinationX * 4,
                    copyWidth * 4);
            }
        }

        return result;
    }

    private void RecordBitmapChange(WriteableBitmap replacement)
    {
        _undoStack.Push(CloneBitmap(_bitmap));
        _redoStack.Clear();
        var previous = _bitmap;
        _bitmap = replacement;
        UpdateBitmapPresentation();
        previous.Dispose();
        MarkDirty();
    }

    private void UpdateBitmapPresentation()
    {
        CanvasImage.Source = _bitmap;
        pixelGrid.PixelWidth = _bitmap.PixelSize.Width;
        pixelGrid.PixelHeight = _bitmap.PixelSize.Height;
        ImageWidthBox.Value = _bitmap.PixelSize.Width;
        ImageHeightBox.Value = _bitmap.PixelSize.Height;
        Checkerboard.InvalidateVisual();
        OriginOverlay.InvalidateMeasure();
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_tool == ToolMode.Hand)
            return;

        MarkDirty();

        _undoStack.Push(CloneBitmap(_bitmap));
        _redoStack.Clear();

        var point = ToBitmapSpace(e);

        if (_tool == ToolMode.Bucket)
        {
            FloodFill((int)point.X, (int)point.Y, _currentColor);
            CanvasImage.InvalidateVisual();
            return;
        }

        _isDrawing = true;
        _lastPoint = point;
        DrawPoint(point);
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isDrawing = false;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        var pos = e.GetPosition(CanvasImage);
        if (BrushCursor.IsVisible)
        {
            // Offset so the tip of the pencil matches the brush point
            double radius = BrushSizeSlider.Value;
            double offsetX = -radius;
            double offsetY = -radius;

            BrushCursor.Margin = new Thickness(
                pos.X + offsetX,
                pos.Y + offsetY,
                0, 0);
        }

        if (!_isDrawing || _tool == ToolMode.Hand)
            return;

        MarkDirty();

        var point = ToBitmapSpace(e);
        DrawLine(_lastPoint, point);
        _lastPoint = point;
    }

    private void DrawPoint(Avalonia.Point p)
    {
        using var fb = _bitmap.Lock();
        int size = (int)BrushSizeSlider.Value;
        uint color = _currentColor.ToUInt32();

        unsafe
        {
            uint* ptr = (uint*)fb.Address;
            int width = _bitmap.PixelSize.Width;
            int height = _bitmap.PixelSize.Height;

            for (int y = -size; y < size; y++)
            {
                for (int x = -size; x < size; x++)
                {
                    int px = (int)p.X + x;
                    int py = (int)p.Y + y;

                    if (px < 0 || py < 0 || px >= width || py >= height)
                            continue;

                    // May change to a global variable later to allow switching between square and circular brushes
                    bool isSquareBrush = false; // Change to true for a square brush

                    if (isSquareBrush)
                    {
                        ptr[py * width + px] = color;
                    }
                    else
                    {
                        if (x * x + y * y <= size * size)
                            ptr[py * width + px] = color;
                    }
                }
            }
        }

        CanvasImage.InvalidateVisual();
    }

    private void DrawLine(Avalonia.Point a, Avalonia.Point b)
    {
        int steps = (int)(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y)) * 1.5);

        for (int i = 0; i < steps; i++)
        {
            double t = i / (double)steps;
            DrawPoint(new Avalonia.Point(a.X + (b.X - a.X) * t,
                                         a.Y + (b.Y - a.Y) * t));
        }
    }

    private Avalonia.Point ToBitmapSpace(PointerEventArgs e)
    {
        var scroll = this.FindControl<ScrollViewer>("CanvasScroll");
        var pos = e.GetPosition(scroll);

        var transform = scroll.TransformToVisual(ZoomContainer);
        var zoomSpace = transform?.Transform(pos) ?? pos;

        double scale = ZoomSlider.Value;
        double displayWidth = CanvasImage.Bounds.Width > 0 ? CanvasImage.Bounds.Width : _bitmap.PixelSize.Width;
        double displayHeight = CanvasImage.Bounds.Height > 0 ? CanvasImage.Bounds.Height : _bitmap.PixelSize.Height;
        double logicalX = zoomSpace.X / scale * _bitmap.PixelSize.Width / displayWidth;
        double logicalY = zoomSpace.Y / scale * _bitmap.PixelSize.Height / displayHeight;
        return new Avalonia.Point(
            Math.Clamp(logicalX, 0, _bitmap.PixelSize.Width - 1),
            Math.Clamp(logicalY, 0, _bitmap.PixelSize.Height - 1));
    }

    private unsafe void FloodFill(int x, int y, Color newColor)
    {
        using var fb = _bitmap.Lock();

        int width = _bitmap.PixelSize.Width;
        int height = _bitmap.PixelSize.Height;

        uint* ptr = (uint*)fb.Address;
        uint target = ptr[y * width + x];
        uint replacement = newColor.ToUInt32();

        if (target == replacement)
            return;

        Stack<(int X, int Y)> stack = new();
        stack.Push((x, y));

        while (stack.Count > 0)
        {
            var (px, py) = stack.Pop();

            int left = px;
            int right = px;

            while (left >= 0 && ptr[py * width + left] == target) left--;
            while (right < width && ptr[py * width + right] == target) right++;

            for (int i = left + 1; i < right; i++)
            {
                ptr[py * width + i] = replacement;

                if (py > 0 && ptr[(py - 1) * width + i] == target)
                    stack.Push((i, py - 1));

                if (py < height - 1 && ptr[(py + 1) * width + i] == target)
                    stack.Push((i, py + 1));
            }
        }

        CanvasImage.InvalidateVisual();
    }

    private void OnSwatchClicked(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Border b && b.Background is SolidColorBrush brush)
            _currentColor = brush.Color;
    }

    private WriteableBitmap CloneBitmap(WriteableBitmap source)
    {
        var clone = new WriteableBitmap(source.PixelSize, source.Dpi,
                                        source.Format, source.AlphaFormat);

        unsafe
        {
            using var src = source.Lock();
            using var dst = clone.Lock();

            Buffer.MemoryCopy(src.Address.ToPointer(),
                              dst.Address.ToPointer(),
                              dst.RowBytes * dst.Size.Height,
                              src.RowBytes * src.Size.Height);
        }

        return clone;
    }

    public override void Undo()
    {
        if (_undoStack.Count == 0)
            return;

        MarkDirty();

        _redoStack.Push(CloneBitmap(_bitmap));
        var previous = _bitmap;
        _bitmap = _undoStack.Pop();

        UpdateBitmapPresentation();
        previous.Dispose();
        CanvasImage.InvalidateVisual();
    }

    public override void Redo()
    {
        if (_redoStack.Count == 0)
            return;

        MarkDirty();

        _undoStack.Push(CloneBitmap(_bitmap));
        var previous = _bitmap;
        _bitmap = _redoStack.Pop();

        UpdateBitmapPresentation();
        previous.Dispose();
        CanvasImage.InvalidateVisual();
    }

    private void Clear()
    {
        _undoStack.Push(CloneBitmap(_bitmap));
        _redoStack.Clear();

        using var fb = _bitmap.Lock();

        unsafe
        {
            Unsafe.InitBlock(fb.Address.ToPointer(), 0, (uint)(fb.RowBytes * fb.Size.Height));
        }

        MarkDirty();

        CanvasImage.InvalidateVisual();
    }

    private void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control))
            return;

        var scroll = (ScrollViewer)sender;
        var pos = e.GetPosition(scroll);

        double oldZoom = ZoomSlider.Value;
        double delta = e.Delta.Y > 0 ? 1.1 : 0.9;
        double newZoom = Math.Clamp(oldZoom * delta, ZoomSlider.Minimum, ZoomSlider.Maximum);

        ZoomSlider.Value = newZoom;

        double factor = newZoom / oldZoom;

        scroll.Offset = new Vector(
            (scroll.Offset.X + pos.X) * factor - pos.X,
            (scroll.Offset.Y + pos.Y) * factor - pos.Y
        );

        e.Handled = true;
    }

    private void OnScrollPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var scroll = (ScrollViewer?)sender;

        if (e.GetCurrentPoint(scroll).Properties.IsMiddleButtonPressed || _isPanning)
        {
            _panStart = e.GetPosition(scroll);
            _scrollStart = scroll.Offset;
            scroll.Cursor = new Cursor(StandardCursorType.Hand);
            e.Pointer.Capture(scroll);
        }

        MarkDirty();
    }

    private void OnScrollPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        var scroll = (ScrollViewer?)sender;
        if (scroll != null) scroll.Cursor = Cursor.Default;
        e.Pointer.Capture(null);
    }

    private void OnScrollPointerMoved(object? sender, PointerEventArgs e)
    {
        var scroll = (ScrollViewer?)sender;

        if (e.Pointer.Captured == scroll)
        {
            var pos = e.GetPosition(scroll);
            var delta = pos - _panStart;

            scroll.Offset = new Vector(
                _scrollStart.X - delta.X,
                _scrollStart.Y - delta.Y
            );
        }
    }

    private void UpdateColor()
    {
        var hue = HueSlider.Value;
        var sat = SVPicker.Saturation;
        var val = SVPicker.Value;
        var alpha = (byte)OpacitySlider.Value;

        var rgb = SVPicker.ColorFromHSV(hue, sat, val);

        _currentColor = Color.FromArgb(alpha, rgb.R, rgb.G, rgb.B);

        ColorPreview.Background = new SolidColorBrush(_currentColor);
    }
}