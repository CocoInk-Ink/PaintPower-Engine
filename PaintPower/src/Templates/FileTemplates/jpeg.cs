/*
    PaintPower/src/Templates/FileTemplates/jpeg.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Jpeg : FileTemplate
{
    public Jpeg()
    {
        filetype = "jpeg";
        name = "JPEG Image";
        description = "A commonly used method of lossy compression for digital images.";
        category = "Image";
    }
}