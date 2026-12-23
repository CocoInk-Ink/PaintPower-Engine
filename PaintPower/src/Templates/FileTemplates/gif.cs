/*
    PaintPower/src/Templates/FileTemplates/gif.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Gif : FileTemplate
{
    public Gif()
    {
        filetype = "gif";
        name = "GIF Image";
        description = "A graphics interchange format (GIF) image file.";
        category = "Image";
    }
}