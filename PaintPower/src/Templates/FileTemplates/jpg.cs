/*
    PaintPower/src/Templates/FileTemplates/jpg.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Jpg : FileTemplate
{
    public Jpg()
    {
        filetype = "jpeg";
        name = "JPEG Image";
        description = "A commonly used method of lossy compression for digital images.";
        category = "Image";
    }
}