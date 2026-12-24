using System;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace PaintPower;

public static class CustomCursor
{
    public static Cursor Pointer { get; } =
        Load("Cursor.png", 0, 0);

    public static Cursor Hand { get; } =
        Load("Pointer.png", 8, 2);

    public static Cursor Text { get; } =
        Load("Cursor2.png", 8, 8);

    private static Cursor Load(string file, int x, int y)
    {
        var uri = new Uri(
            $"avares://Assets/Resources/Images/Cursors/{file}");

        using var stream = AssetLoader.Open(uri);
        using var bitmap = new Bitmap(stream);

        // Resize to 16x16 pixels.
        using var resized = bitmap.CreateScaledBitmap(
            new PixelSize(15, 20),
            BitmapInterpolationMode.HighQuality);

        // Create cursor using resized bitmap.
        return new Cursor(
            resized,
            new PixelPoint(x, y));
    }
}