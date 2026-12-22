/*
    PaintPower/src/Templates/FileTemplates/png.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Png : FileTemplate
{
    public Png()
    {
        filetype = "png";
        name = "PNG Image File";
        description = "A portable network graphics (PNG) image file.";
        category = "Image";
    }
}