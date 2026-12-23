/*
    PaintPower/src/Templates/FileTemplates/bmp.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Bmp : FileTemplate
{
    public Bmp()
    {
        filetype = "bmp";
        name = "BMP Image";
        description = "A bitmap (BMP) image file.";
        category = "Image";
    }
}