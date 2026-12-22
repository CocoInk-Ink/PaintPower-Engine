/*
    PaintPower/src/ProjectSystem/SpriteEditor/DrawingContextWrapper.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Toolbox.Graphics;

namespace PaintPower.ProjectSystem.SpriteEditor
{
    public class DrawingContextWrapper
    {
        private readonly Canvas _canvas;

        public DrawingContextWrapper(Canvas canvas)
        {
            _canvas = canvas;
            _canvas.Children.Clear();
        }

        public void Clear(Color color)
        {
            _canvas.Background = new SolidColorBrush(color);
        }

        public void DrawGraphic(Graphic g, double x, double y, double zoom)
        {
            var bmp = g.ToAvaloniaBitmap();
            var img = new Image
            {
                Source = bmp,
                Width = g.Width * zoom,
                Height = g.Height * zoom
            };

            Canvas.SetLeft(img, x);
            Canvas.SetTop(img, y);

            _canvas.Children.Add(img);
        }

        public void DrawImage(IImage? image, double x, double y, double w, double h, double rotation = 0)
        {
            if (image == null)
                return;

            var img = new Image
            {
                Source = image,
                Width = w,
                Height = h,
                Stretch = Stretch.Uniform
            };

            if (rotation != 0)
            {
                img.RenderTransform = new RotateTransform(rotation);
                img.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
            }

            Canvas.SetLeft(img, x);
            Canvas.SetTop(img, y);

            _canvas.Children.Add(img); 
        }

        public void DrawRect(double x, double y, double w, double h, Color color, double thickness, double rotation = 0)
        {
            var rect = new Border
            {
                BorderBrush = new SolidColorBrush(color),
                BorderThickness = new Thickness(thickness),
                Width = w,
                Height = h
            };

            if (rotation != 0)
            {
                rect.RenderTransform = new RotateTransform(rotation);
                rect.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
            }

            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);

            _canvas.Children.Add(rect);
        }

        public void DrawOverlayRect(double x, double y, double w, double h, Color color, double thickness)
        {
            var rect = new Border
            {
                Background = new SolidColorBrush(color),
                BorderBrush = new SolidColorBrush(color),
                BorderThickness = new Thickness(thickness),
                Width = w,
                Height = h
            };

            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);

            _canvas.Children.Add(rect);
        }

        public void DrawControl(Control control, double x, double y, double w, double h, double rotation = 0)
        {
            control.Width = w;
            control.Height = h;

            if (rotation != 0)
            {
                control.RenderTransform = new RotateTransform(rotation);
                control.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
            }

            Canvas.SetLeft(control, x);
            Canvas.SetTop(control, y);

            _canvas.Children.Add(control);
        }

        public void FillRect(double x, double y, double w, double h, Color color, double thickness)
        {
            Rectangle rect = new();

            var brush = Brush.Parse(color.ToString());

            rect.Fill = brush;

            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);

            _canvas.Children.Add(rect);
        }

        public void DrawString(string text, Brush brush, Point position)
        {
            var tb = new TextBlock
            {
                Text = text,
                Foreground = brush,
                Background = new SolidColorBrush(Color.FromArgb(180, 30, 30, 30)),
                Padding = new Thickness(4, 2)
            };

            Canvas.SetLeft(tb, position.X);
            Canvas.SetTop(tb, position.Y);

            _canvas.Children.Add(tb);
        }
    }
}