/*
    PaintPower/src/FileEditors/Tools/AnimationEditorTools/LayerTools.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using PaintPower.FileEditors.Tools.AnimationEditorTools.Drawing;

namespace PaintPower.FileEditors.Tools.AnimationEditorTools;

public class LayerTool
{
    public string Name { get; set; }
    public bool Visible { get; set; } = true;
    public bool Locked { get; set; } = false;

    public List<VectorStroke> Strokes { get; } = new();
    public List<CircleShape> Shapes { get; } = new();

    public LayerTool(string name)
    {
        Name = name;
    }

    public void Render(Canvas canvas, double opacity, double canvasWidth, double canvasHeight)
    {
        // Render vector strokes
        foreach (var stroke in Strokes)
            stroke.Render(canvas, opacity, canvasWidth, canvasHeight);

        foreach (var shape in Shapes)
            shape.Render(canvas, opacity, canvasWidth, canvasHeight);
    }

}

public class CircleShape
{
    public Point Center { get; set; }
    public double Radius { get; set; } = 20;
    public Color Color { get; set; } = Colors.Red;
    public double Opacity { get; set; } = 1;

    public void Render(Canvas canvas, double opacity, double canvasWidth, double canvasHeight)
    {
        var ellipse = new Ellipse
        {
            Width = Radius * 2,
            Height = Radius * 2,
            Fill = new SolidColorBrush(Color, Opacity * opacity)
        };

        Canvas.SetLeft(ellipse, canvasWidth / 2 + Center.X - Radius);
        Canvas.SetTop(ellipse, canvasHeight / 2 - Center.Y - Radius);
        canvas.Children.Add(ellipse);
    }
}

public class LayerManagerTool
{
    public ObservableCollection<LayerTool> Layers { get; } = new();

    public void AddLayer(string name)
    {
        Layers.Add(new LayerTool(name));
    }

    public void RemoveLayer(LayerTool layer)
    {
        Layers.Remove(layer);
    }

    public void MoveLayerUp(LayerTool layer)
    {
        int index = Layers.IndexOf(layer);
        if (index > 0)
            Layers.Move(index, index - 1);
    }

    public void MoveLayerDown(LayerTool layer)
    {
        int index = Layers.IndexOf(layer);
        if (index < Layers.Count - 1)
            Layers.Move(index, index + 1);
    }
}
