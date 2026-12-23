/*
    PaintPower/src/FileEditors/AnimationEditor.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

// AnimationEditor.axaml.cs

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PaintPower.FileEditors.Tools.AnimationEditorTools;
using PaintPower.FileEditors.Tools.AnimationEditorTools.Controls;
using PaintPower.FileEditors.Tools.AnimationEditorTools.Drawing;
using PaintPower.FileEditors.Tools.AnimationEditorTools.Saving;
using PaintPower.FileEditors.Tools.PaintEditorTools;
using PaintPower.ProjectSystem;
using PaintPower.Tools.Converters;
using Toolbox.Accessibility.Translation;
using Toolbox.Logging;
using Toolbox.Plumbing;

namespace PaintPower.FileEditors;

public partial class AnimationEditor : FileEditor, INotifyPropertyChanged, Toolbox.IControlWithImages
{
    public new event PropertyChangedEventHandler? PropertyChanged;
    private void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private ScaleTransform? _scale;
    private TranslateTransform? _translate;

    private double _canvasWidth = 300;
    public double CanvasWidth
    {
        get => _canvasWidth;
        set
        {
            _canvasWidth = Math.Clamp(value, 50, 1920);
            Raise(nameof(CanvasWidth));
            AnimationCanvas.Width = _canvasWidth;
            InvalidateFrameThumbnails();
        }
    }

    private double _canvasHeight = 300;
    public double CanvasHeight
    {
        get => _canvasHeight;
        set
        {
            _canvasHeight = Math.Clamp(value, 50, 1080);
            Raise(nameof(CanvasHeight));
            AnimationCanvas.Height = _canvasHeight;
            InvalidateFrameThumbnails();
        }
    }

    private readonly TempWorkspace _workspace;

    private void InvalidateFrameThumbnails()
    {
        foreach (var frame in Frames)
            frame.InvalidateThumbnail();

        if (_timeline is not null && Frames.Count > 0)
            RenderFrame(SelectedFrame);
    }

    // Simple placeholder model: later replace with real WXA data
    public ObservableCollection<FrameTool> Frames { get; } = new();

    private TimelineTool _timeline;
    private PlaybackTool _playback;

    // Frame tools
    // Drawing
    private enum DrawMode
    {
        None,
        Circle,
        Brush,
        Eraser
    }

    private DrawMode _drawMode = DrawMode.Brush;

    private enum DrawBrushSize
    {
        VerySmall = 1,
        Small = 4,
        Medium = 7,
        Normal = 10,
        Big = 16,
        VeryBig = 20,
        Huge = 30
    }

    private DrawBrushSize _brushSize = DrawBrushSize.Normal;

    private bool _isDrawing = false;
    private VectorStroke? _currentStroke = new();
    private Point? _lastEraserPoint;

    // Layer frames
    private readonly LayerManagerTool _emptyLayers = new();
    private int _selectedLayerIndex = -1;
    public LayerManagerTool Layers => SelectedFrame >= 0 && SelectedFrame < Frames.Count
        ? Frames[SelectedFrame].Layers
        : _emptyLayers;

    public int SelectedFrame => _timeline.SelectedFrame;

    private LayerTool? _selectedLayer;
    public LayerTool? SelectedLayer
    {
        get => _selectedLayer;
        set
        {
            _selectedLayer = value;
            _selectedLayerIndex = value == null ? -1 : Layers.Layers.IndexOf(value);
            Raise(nameof(SelectedLayer));
        }
    }

    // Color brush
    private Color _brushColor = Colors.Black;
    public Color BrushColor
    {
        get => _brushColor;
        set
        {
            _brushColor = value;
            Raise(nameof(BrushColor));
        }
    }

    private double _hue;
    public double Hue
    {
        get => _hue;
        set
        {
            _hue = value;
            UpdateBrushColor();
            Raise(nameof(Hue));
        }
    }

    private double _saturation;
    public double Saturation
    {
        get => _saturation;
        set
        {
            _saturation = value;
            UpdateBrushColor();
            Raise(nameof(Saturation));
        }
    }

    private double _value;
    public double Value
    {
        get => _value;
        set
        {
            _value = value;
            UpdateBrushColor();
            Raise(nameof(Value));
        }
    }
    private void UpdateBrushColor()
    {
        var rgb = SVPicker.ColorFromHSV(Hue, Saturation, Value);
        BrushColor = Color.FromRgb(rgb.R, rgb.G, rgb.B);
        Raise(nameof(BrushColor));
    }

    // Brush opacity
    private double _brushOpacity = 1.0;
    public double BrushOpacity
    {
        get => _brushOpacity;
        set
        {
            _brushOpacity = Math.Clamp(value, 0.0, 1.0);
            Raise(nameof(BrushOpacity));
        }
    }

    // Zoom

    private double _zoomLevel = 1.0;
    public double ZoomLevel
    {
        get => _zoomLevel;
        set
        {
            _zoomLevel = Math.Clamp(value, 0.1, 4.0);
            Raise(nameof(ZoomLevel));

            if (_scale != null)
            {
                _scale.ScaleX = _zoomLevel;
                _scale.ScaleY = _zoomLevel;
            }
        }
    }

    // Panning
    private bool _isPanning = false;
    private Avalonia.Point _lastPanPoint;

    // Onion skinning
    private bool _onionSkinEnabled = true;
    private double _onionOpacity = 0.35;

    private int _onionPastCount = 1;
    private int _onionFutureCount = 1;

    public int OnionPastCount
    {
        get => _onionPastCount;
        set
        {
            _onionPastCount = Math.Max(1, value);
            Raise(nameof(OnionPastCount));
            RenderFrame(SelectedFrame);
        }
    }

    public int OnionFutureCount
    {
        get => _onionFutureCount;
        set
        {
            _onionFutureCount = Math.Max(1, value);
            Raise(nameof(OnionFutureCount));
            RenderFrame(SelectedFrame);
        }
    }

    public bool OnionSkinEnabled
    {
        get => _onionSkinEnabled;
        set
        {
            _onionSkinEnabled = value;
            Raise(nameof(OnionSkinEnabled));
            RenderFrame(SelectedFrame);
        }
    }

    private record HistoryAction(Action Undo, Action Redo);

    private readonly Stack<HistoryAction> _undoActions = new();
    private readonly Stack<HistoryAction> _redoActions = new();
    private LayerTool? _eraserLayer;
    private VectorStroke[]? _eraserSnapshot;
    private bool _placingOrigin;

    // Override
    public void PipeAndLoadImages()
    {
        VerySmallBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushVerySmall) };
        SmallBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushSmall) };
        MediumBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushMedium) };
        NormalBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushNormal) };
        BigBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushBig) };
        VeryBigBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushVeryBig) };
        HugeBrushButton.Content = new Image { Source = ResourceKit.AsBitmap(ResourceKit.Images.UI.Paint_Animation_Editor.BrushSizes.BrushHuge) };
    }

    public AnimationEditor(string path, TempWorkspace workspace)
    {
        _workspace = workspace;

        SetRelativePath(path);
        SetFullPath(System.IO.Path.Combine(_workspace.ItemsDir, path));

        InitializeComponent();
        _timeline = new TimelineTool();
        _playback = new PlaybackTool();
        DataContext = this;

        // When user selects a frame in the timeline
        _timeline.FrameSelected += index =>
        {
            Raise(nameof(SelectedFrame));
            Raise(nameof(Layers));
            var layers = Layers.Layers;
            SelectedLayer = layers.Count == 0
                ? null
                : layers[Math.Clamp(_selectedLayerIndex, 0, layers.Count - 1)];
            RenderFrame(index);
        };

        // When playback advances frames
        _playback.FrameChanged += index =>
        {
            if (Frames.Count == 0)
                return;

            int frame = index % Frames.Count;
            _timeline.SelectFrame(frame); // Will redraw
        };

        _playback.PlaybackStopped += () =>
        {
            if (Frames.Count > 0)
                _timeline.SelectFrame(_playback._currentFrame % Frames.Count); // Will redraw
        };

        Load();
        SelectedLayer = Layers.Layers[0];

        this.AttachedToVisualTree += (_, _) => OnLoaded();
    }

    private void OnLoaded()
    {
        PipeAndLoadImages();

        var group = AnimationCanvas.RenderTransform as TransformGroup;

        _scale = group?.Children[0] as ScaleTransform;
        _translate = group?.Children[1] as TranslateTransform;

        PlayButton.Click += (_, _) => _playback.Play(SelectedFrame);
        StopButton.Click += (_, _) => _playback.Stop();

        FpsBox.PropertyChanged += (_, _) =>
        {
            if (FpsBox.Value.HasValue)
                _playback.SetFPS((int)FpsBox.Value.Value);
        };

        sv.PropertyChanged += (_, e) =>
        {
            if (e.Property == SVPicker.SaturationProperty ||
                e.Property == SVPicker.ValueProperty ||
                e.Property == SVPicker.HueProperty)
            {
                Hue = sv.Hue;
                Saturation = sv.Saturation;
                Value = sv.Value;
            }
        };

    }

    public override void Activate()
    {
        Log.QuickLog("Animation Editor Activated!");

        Translator.LanguageChanged += () => { };
    }

    public override void Load()
    {
        if (!File.Exists(FullPath))
            return;

        if (!ZipValidator.IsZipValid(FullPath))
        {
            Log.QuickLog("File invalid, creating default frames.");
            BuildInitialFrames();
            return;
        }

        Log.QuickLog("File valid, opening.");

        using (var zipStream = File.OpenRead(FullPath))
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
        {
            // 1. Read animation.json
            var animEntry = archive.GetEntry("animation.json");
            if (animEntry == null)
                return;

            SavedAnimation anim;
            using (var reader = new StreamReader(animEntry.Open()))
            {
                var json = reader.ReadToEnd();
                anim = JsonSerializer.Deserialize<SavedAnimation>(json)!;
            }

            CanvasWidth = anim.CanvasWidth;
            CanvasHeight = anim.CanvasHeight;
            Frames.Clear();

            // 2. Load frames
            foreach (var savedFrame in anim.Frames)
            {
                var frame = new FrameTool();
                frame.SetFrame(savedFrame.Index);

                foreach (var savedLayer in savedFrame.Layers)
                {
                    var layer = new LayerTool(savedLayer.Name)
                    {
                        Visible = savedLayer.Visible,
                        Locked = savedLayer.Locked
                    };

                    // Load strokes
                    foreach (var savedStroke in savedLayer.Strokes)
                    {
                        var stroke = new VectorStroke
                        {
                            Thickness = savedStroke.Thickness,
                            Brush = new SolidColorBrush(Color.Parse(savedStroke.Color), savedStroke.Opacity)
                        };

                        foreach (var p in savedStroke.Points)
                            stroke.Points.Add(new Point(p.X, p.Y));

                        layer.Strokes.Add(stroke);
                    }

                    foreach (var savedShape in savedLayer.Shapes)
                    {
                        if (savedShape.Type == "Circle")
                        {
                            layer.Shapes.Add(new CircleShape
                            {
                                Center = new Point(savedShape.X, savedShape.Y),
                                Radius = savedShape.Radius,
                                Color = Color.Parse(savedShape.Color),
                                Opacity = savedShape.Opacity
                            });
                        }
                    }

                    frame.Layers.Layers.Add(layer);
                }

                // 3. Load thumbnail if present
                var thumbEntry = archive.GetEntry($"thumbnails/frame_{savedFrame.Index:D3}.png");
                if (thumbEntry != null)
                {
                    try
                    {
                        using (var stream = thumbEntry.Open())
                        {
                            UpdateFrameThumbnail(frame); // Thumbnail size is fixed at 120x60
                        }
                    }
                    catch { }
                }

                Frames.Add(frame);
            }

            _timeline.SetFrameCount(Frames.Count);
        }

        _timeline.SelectFrame(0);
    }

    public override void Save()
    {
        var anim = BuildSaveData();

        // Ensure directory exists
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(FullPath)!);

        using (var zipStream = File.Open(FullPath, FileMode.Create))
        using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
        {
            // 1. Write animation.json
            var animEntry = archive.CreateEntry("animation.json");
            using (var writer = new StreamWriter(animEntry.Open()))
            {
                var json = JsonSerializer.Serialize(anim, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                writer.Write(json);
            }

            // 2. Write each frame JSON
            for (int i = 0; i < anim.Frames.Count; i++)
            {
                var frameEntry = archive.CreateEntry($"frames/frame_{i:D3}.json");
                using (var writer = new StreamWriter(frameEntry.Open()))
                {
                    var json = JsonSerializer.Serialize(anim.Frames[i], new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    writer.Write(json);
                }
            }

            // 3. Write thumbnails (optional)
            for (int i = 0; i < Frames.Count; i++)
            {
                var thumb = RenderThumbnail(Frames[i]);
                if (thumb == null)
                    continue;

                var thumbEntry = archive.CreateEntry($"thumbnails/frame_{i:D3}.png");
                using (var stream = thumbEntry.Open())
                {
                    thumb.Save(stream);
                }
            }
        }

        MarkDirty();
    }

    private SavedAnimation BuildSaveData()
    {
        var anim = new SavedAnimation
        {
            CanvasWidth = CanvasWidth,
            CanvasHeight = CanvasHeight
        };

        foreach (var frame in Frames)
        {
            var savedFrame = new SavedFrame
            {
                Index = frame.Index
            };

            foreach (var layer in frame.Layers.Layers)
            {
                var savedLayer = new SavedLayer
                {
                    Name = layer.Name,
                    Visible = layer.Visible,
                    Locked = layer.Locked
                };

                // Strokes
                foreach (var stroke in layer.Strokes)
                {
                    var solid = stroke.Brush as SolidColorBrush ?? new SolidColorBrush(Colors.Black);

                    var savedStroke = new SavedStroke
                    {
                        Thickness = stroke.Thickness,
                        Color = solid.Color.ToString(),
                        Opacity = solid.Opacity
                    };

                    foreach (var p in stroke.Points)
                        savedStroke.Points.Add(new SavedPoint { X = p.X, Y = p.Y });

                    savedLayer.Strokes.Add(savedStroke);
                }

                foreach (var shape in layer.Shapes)
                {
                    savedLayer.Shapes.Add(new SavedShape
                    {
                        Type = "Circle",
                        X = shape.Center.X,
                        Y = shape.Center.Y,
                        Radius = shape.Radius,
                        Color = shape.Color.ToString(),
                        Opacity = shape.Opacity
                    });
                }

                savedFrame.Layers.Add(savedLayer);
            }

            anim.Frames.Add(savedFrame);
        }

        return anim;
    }

    public override void TranslateGUI()
    {
        Translator.LanguageChanged += Refresh;
    }

    public override void Refresh()
    {
        //
    }

    public override void Undo()
    {
        if (_undoActions.Count == 0)
            return;

        var action = _undoActions.Pop();
        action.Undo();
        _redoActions.Push(action);
        MarkDirty();
        InvalidateFrameThumbnails();
    }

    public override void Redo()
    {
        if (_redoActions.Count == 0)
            return;

        var action = _redoActions.Pop();
        action.Redo();
        _undoActions.Push(action);
        MarkDirty();
        InvalidateFrameThumbnails();
    }

    private void PushHistory(Action undo, Action redo)
    {
        _undoActions.Push(new HistoryAction(undo, redo));
        _redoActions.Clear();
        MarkDirty();
    }

    public void Undo(object? a, RoutedEventArgs? b) => Undo();
    public void Redo(object? a, RoutedEventArgs? b) => Redo();

    private void OnSetOrigin(object? sender, RoutedEventArgs e)
    {
        _placingOrigin = !_placingOrigin;
        OriginOverlay.IsVisible = _placingOrigin;
        SetOriginButton.Content = Translator.Map(_placingOrigin ? "Cancel" : "Set Origin");

        if (_placingOrigin)
            UpdateOriginCrosshair(new Point(OriginOverlay.Bounds.Width / 2, OriginOverlay.Bounds.Height / 2));
    }

    private void OnOriginPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_placingOrigin)
            UpdateOriginCrosshair(e.GetPosition(OriginOverlay));
    }

    private void UpdateOriginCrosshair(Point point)
    {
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

        Point origin = GetLogicalCanvasPoint(e, clampToCanvas: false);
        if (Math.Abs(origin.X) > CanvasWidth / 2 || Math.Abs(origin.Y) > CanvasHeight / 2)
            return;

        if (origin.X != 0 || origin.Y != 0)
        {
            double shiftX = -origin.X;
            double shiftY = -origin.Y;
            ShiftAnimationArtwork(shiftX, shiftY);
            PushHistory(
                undo: () => ShiftAnimationArtwork(-shiftX, -shiftY),
                redo: () => ShiftAnimationArtwork(shiftX, shiftY));
            InvalidateFrameThumbnails();
        }

        _placingOrigin = false;
        OriginOverlay.IsVisible = false;
        SetOriginButton.Content = Translator.Map("Set Origin");
        e.Handled = true;
    }

    private void ShiftAnimationArtwork(double deltaX, double deltaY)
    {
        foreach (var frame in Frames)
        {
            foreach (var layer in frame.Layers.Layers)
            {
                foreach (var stroke in layer.Strokes)
                {
                    for (int i = 0; i < stroke.Points.Count; i++)
                    {
                        var point = stroke.Points[i];
                        stroke.Points[i] = new Point(point.X + deltaX, point.Y + deltaY);
                    }
                }

                foreach (var shape in layer.Shapes)
                    shape.Center = new Point(shape.Center.X + deltaX, shape.Center.Y + deltaY);
            }

            frame.InvalidateThumbnail();
        }

        RenderFrame(SelectedFrame);
    }

    public void OnFitCanvas(object? sender, RoutedEventArgs e)
    {
        var bounds = CanvasArea.Bounds;
        var border = CanvasArea.BorderThickness;
        var availableWidth = bounds.Width - border.Left - border.Right;
        var availableHeight = bounds.Height - border.Top - border.Bottom;

        if (!double.IsFinite(availableWidth) ||
            !double.IsFinite(availableHeight) ||
            availableWidth <= 0 ||
            availableHeight <= 0)
            return;

        CanvasWidth = availableWidth;
        CanvasHeight = availableHeight;
    }

    private void BuildInitialFrames()
    {
        Frames.Clear();
        for (int i = 0; i < 12; i++)
        {
            var frame = new FrameTool();
            frame.SetFrame(i);
            frame.Layers.AddLayer("Layer 1");
            frame.Layers.AddLayer("Layer 2");
            frame.Layers.AddLayer("Layer 3");
            Frames.Add(frame);
        }

        _timeline.SetFrameCount(Frames.Count);
        foreach (var frame in Frames)
            UpdateFrameThumbnail(frame);
    }

    private void RenderFrame(int index)
    {
        AnimationCanvas.Children.Clear();
        if (index < 0 || index >= Frames.Count)
            return;

        if (_onionSkinEnabled)
        {
            for (int i = 1; i <= _onionPastCount; i++)
            {
                int pastIndex = index - i;
                if (pastIndex >= 0)
                {
                    RenderLayers(Frames[pastIndex], _onionOpacity / i);
                }
            }

            for (int i = 1; i <= _onionFutureCount; i++)
            {
                int futureIndex = index + i;
                if (futureIndex < Frames.Count)
                {
                    RenderLayers(Frames[futureIndex], _onionOpacity / i);
                }
            }
        }

        RenderLayers(Frames[index], 1.0);

        UpdateFrameThumbnail(Frames[index]);
    }

    private void RenderLayers(FrameTool frame, double opacity)
    {
        foreach (var layer in frame.Layers.Layers)
        {
            if (layer.Visible)
                layer.Render(AnimationCanvas, opacity, CanvasWidth, CanvasHeight);
        }
    }

    private Bitmap RenderThumbnail(FrameTool frame)
    {
        const int thumbWidth = 120;
        const int thumbHeight = 60;

        // Create a temporary canvas
        var canvas = new Canvas
        {
            Width = CanvasWidth,
            Height = CanvasHeight,
            Background = Brushes.Transparent
        };

        // Render layers into the canvas
        foreach (var layer in frame.Layers.Layers)
        {
            if (layer.Visible)
                layer.Render(canvas, 1.0, CanvasWidth, CanvasHeight);
        }

        var canvasSize = new Size(CanvasWidth, CanvasHeight);
        canvas.Measure(canvasSize);
        canvas.Arrange(new Rect(canvasSize));

        // Render canvas into bitmap
        var bmp = new RenderTargetBitmap(new PixelSize((int)CanvasWidth, (int)CanvasHeight));
        bmp.Render(canvas);

        // Scale down to thumbnail
        var thumb = new RenderTargetBitmap(new PixelSize(thumbWidth, thumbHeight));
        using (var ctx = thumb.CreateDrawingContext(true))
        {
            double scale = Math.Min(thumbWidth / CanvasWidth, thumbHeight / CanvasHeight);
            double width = CanvasWidth * scale;
            double height = CanvasHeight * scale;
            var destination = new Rect(
                (thumbWidth - width) / 2,
                (thumbHeight - height) / 2,
                width,
                height);
            ctx.DrawImage(bmp, destination);
        }

        return thumb;
    }

    private void UpdateFrameThumbnail(FrameTool frame)
    {
        if (!frame.HasCurrentThumbnail(CanvasWidth, CanvasHeight))
            frame.UpdateThumbnail(RenderThumbnail(frame), CanvasWidth, CanvasHeight);
    }

    private Point GetLogicalCanvasPoint(PointerEventArgs e, bool clampToCanvas = true)
    {
        var rawPoint = e.GetPosition(CanvasArea);

        double scaleX = _scale?.ScaleX ?? 1;
        double scaleY = _scale?.ScaleY ?? 1;
        double transX = _translate?.X ?? 0;
        double transY = _translate?.Y ?? 0;

        double canvasLeft = CanvasArea.Bounds.Width / 2 - (CanvasWidth * scaleX) / 2 + transX;
        double canvasTop = CanvasArea.Bounds.Height / 2 - (CanvasHeight * scaleY) / 2 + transY;

        double px = rawPoint.X - canvasLeft;
        double py = rawPoint.Y - canvasTop;

        double logicalX = px / scaleX - CanvasWidth / 2;
        double logicalY = CanvasHeight / 2 - py / scaleY;

        if (clampToCanvas)
        {
            logicalX = Math.Clamp(logicalX, -CanvasWidth / 2, CanvasWidth / 2);
            logicalY = Math.Clamp(logicalY, -CanvasHeight / 2, CanvasHeight / 2);
        }

        return new Point(logicalX, logicalY);
    }

    public void OnFrameClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is FrameTimelinePreview btn && btn.Index is int index)
        {
            var wasPlaying = _playback.isPlaying;
            if (wasPlaying) _playback.Stop();
            _timeline.SelectFrame(index);
            if (wasPlaying) _playback.Play();
        }
    }

    public void OnAddLayer(object? sender, RoutedEventArgs e)
    {
        int layerNumber = Frames.Count == 0 ? 1 : Frames[0].Layers.Layers.Count + 1;
        foreach (var frame in Frames)
        {
            frame.Layers.AddLayer($"Layer {layerNumber}");
            frame.InvalidateThumbnail();
        }
        RenderFrame(SelectedFrame);
    }

    public void OnRemoveLayer(object? sender, RoutedEventArgs e)
    {
        if (SelectedLayer == null)
            return;

        int layerIndex = Layers.Layers.IndexOf(SelectedLayer);
        if (layerIndex < 0)
            return;

        foreach (var frame in Frames)
        {
            if (layerIndex < frame.Layers.Layers.Count)
                frame.Layers.RemoveLayer(frame.Layers.Layers[layerIndex]);
            frame.InvalidateThumbnail();
        }

        var remainingLayers = Layers.Layers;
        SelectedLayer = remainingLayers.Count == 0
            ? null
            : remainingLayers[Math.Min(layerIndex, remainingLayers.Count - 1)];
        RenderFrame(SelectedFrame);
    }

    private bool _drawerOpen = false;

    public void OnToggleDrawer(object? sender, RoutedEventArgs e)
    {
        _drawerOpen = !_drawerOpen;

        FrameDrawer.Height = _drawerOpen ? (Frames.Count < 1) ? 72 : 160 : 32;
    }

    public void OnCanvasPointerMoved(object? sender, PointerEventArgs e)
    {

        if (_isDrawing)
        {
            if (_drawMode == DrawMode.Brush)
            {
                var p = GetLogicalCanvasPoint(e);
                _currentStroke?.Points.Add(p);

                if (SelectedFrame >= 0 && SelectedFrame < Frames.Count)
                    Frames[SelectedFrame].InvalidateThumbnail();
                RenderFrame(SelectedFrame);
                return;
            }

            if (_drawMode == DrawMode.Eraser)
            {
                var p = GetLogicalCanvasPoint(e);
                if (_lastEraserPoint is Point previousPoint)
                    EraseStrokesAlong(previousPoint, p);
                else
                    EraseStrokesAlong(p, p);
                _lastEraserPoint = p;
                return;
            }

            return;
        }

        // Panning must be last!:
        if (!_isPanning || _translate == null)
            return;

        var point = e.GetPosition(AnimationCanvas);
        var delta = point - _lastPanPoint;

        _translate.X += delta.X;
        _translate.Y += delta.Y;

        _lastPanPoint = point;
    }

    public void OnCanvasPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        bool wasDrawing = _isDrawing;
        _isPanning = false;
        _isDrawing = false;
        _lastEraserPoint = null;
        e.Pointer.Capture(null);

        if (wasDrawing && _drawMode == DrawMode.Brush)
        {
            if (_currentStroke != null)
            {
                var completedStroke = _currentStroke;
                var layer = SelectedLayer;
                if (layer != null)
                {
                    PushHistory(
                        undo: () => layer.Strokes.Remove(completedStroke),
                        redo: () => layer.Strokes.Add(completedStroke));
                }
                _currentStroke = null;
            }
        }
    }

    public void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var props = e.GetCurrentPoint(AnimationCanvas).Properties;

        // Right mouse button = pan
        if (props.IsRightButtonPressed)
        {
            _isPanning = true;
            _lastPanPoint = e.GetPosition(AnimationCanvas);
            return;
        }

        if (SelectedLayer == null)
        {
            Log.QuickLog("No layer selected.");
            return;
        }

        // Draw attempt.

        // Stop playback on draw.
        if (_playback.isPlaying) _playback.Stop();

        Point logicalPoint = GetLogicalCanvasPoint(e);
        double logicalX = logicalPoint.X;
        double logicalY = logicalPoint.Y;


        int frameIndex = SelectedFrame;
        if (frameIndex < 0 || frameIndex >= Frames.Count)
            return;

        var layer = SelectedLayer;

        switch (_drawMode)
        {
            case DrawMode.Circle:
                var circle = new CircleShape
                {
                    Center = new Point(logicalX, logicalY),
                    Radius = 10,
                    Color = BrushColor,
                    Opacity = BrushOpacity
                };
                layer.Shapes.Add(circle);
                PushHistory(
                    undo: () => layer.Shapes.Remove(circle),
                    redo: () => layer.Shapes.Add(circle));
                break;

            case DrawMode.Brush:
                {
                    _isDrawing = true;
                    e.Pointer.Capture(AnimationCanvas);

                    _currentStroke = new VectorStroke
                    {
                        Thickness = (int)_brushSize,
                        Brush = new SolidColorBrush(BrushColor, BrushOpacity)
                    };

                    var p = GetLogicalCanvasPoint(e);
                    _currentStroke.Points.Add(p);

                    layer.Strokes.Add(_currentStroke);
                }
                break;

            case DrawMode.Eraser:
                {
                    _isDrawing = true;
                    e.Pointer.Capture(AnimationCanvas);
                    var p = GetLogicalCanvasPoint(e);
                    _lastEraserPoint = p;
                    EraseStrokesAlong(p, p);
                    return;
                }

        }

        Frames[frameIndex].InvalidateThumbnail();
        RenderFrame(frameIndex);
    }

    private void EraseStrokesAlong(Point start, Point end)
    {
        var layer = SelectedLayer;
        int frameIndex = SelectedFrame;
        if (layer == null || frameIndex < 0 || frameIndex >= Frames.Count)
            return;

        double radius = (double)_brushSize / 2;
        bool changed = false;

        for (int i = layer.Strokes.Count - 1; i >= 0; i--)
        {
            if (!layer.Strokes[i].EraseAlong(start, end, radius, out var remaining))
                continue;

            layer.Strokes.RemoveAt(i);
            layer.Strokes.InsertRange(i, remaining);
            changed = true;
        }

        if (!changed)
            return;

        Frames[frameIndex].InvalidateThumbnail();
        RenderFrame(frameIndex);
    }

    /* ----- UI Buttons ----- */

    private void OnBrushClicked(object? sender, RoutedEventArgs e) => _drawMode = DrawMode.Brush;
    private void OnEraserClicked(object? sender, RoutedEventArgs e) => _drawMode = DrawMode.Eraser;

    // Brush clicks

    private void VerySmallBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.VerySmall;
    }

    private void SmallBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.Small;
    }

    private void MediumBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.Medium;
    }

    private void NormalBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.Normal;
    }

    private void BigBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.Big;
    }

    private void VeryBigBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.VeryBig;
    }

    private void HugeBrushButton_Click(object? sender, RoutedEventArgs e)
    {
        _brushSize = DrawBrushSize.Huge;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        Save();
    }

    public async void OnImportSvgClicked(object? sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filters =
        {
            new FileDialogFilter { Name = "SVG Files", Extensions = { "svg" } }
        }
        };

        var result = await dialog.ShowAsync(MainWindow.window);
        if (result == null || result.Length == 0)
            return;

        string path = result[0];
        if (!File.Exists(path))
            return;

        ImportSvg(path);
    }

    private void ImportSvg(string path)
    {
        string svg = File.ReadAllText(path);

        // Extract all <path d="..."> commands
        var matches = System.Text.RegularExpressions.Regex.Matches(
            svg,
            "<path[^>]*d=\"([^\"]+)\"[^>]*>",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            string d = match.Groups[1].Value;
            ImportSvgPath(d);
        }

        RenderFrame(SelectedFrame);
    }
    private void ImportSvgPath(string d)
    {
        var stroke = new VectorStroke
        {
            Thickness = 2,
            Brush = new SolidColorBrush(BrushColor, BrushOpacity)
        };

        var tokens = d.Split(new[] { ' ', ',', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        int i = 0;
        double lastX = 0, lastY = 0;

        while (i < tokens.Length)
        {
            string cmd = tokens[i++];

            switch (cmd)
            {
                case "M":
                case "m":
                    lastX = double.Parse(tokens[i++]);
                    lastY = double.Parse(tokens[i++]);
                    stroke.Points.Add(new Point(lastX, lastY));
                    break;

                case "L":
                case "l":
                    lastX = double.Parse(tokens[i++]);
                    lastY = double.Parse(tokens[i++]);
                    stroke.Points.Add(new Point(lastX, lastY));
                    break;

                case "Z":
                case "z":
                    // Close path: connect last point to first
                    if (stroke.Points.Count > 1)
                        stroke.Points.Add(stroke.Points[0]);
                    break;

                default:
                    // Some SVGs omit repeated commands (e.g., "M 10 10 20 20")
                    if (double.TryParse(cmd, out double x))
                    {
                        double y = double.Parse(tokens[i++]);
                        lastX = x;
                        lastY = y;
                        stroke.Points.Add(new Point(lastX, lastY));
                    }
                    break;
            }
        }

        if (stroke.Points.Count > 1)
            SelectedLayer?.Strokes.Add(stroke);
    }

}
