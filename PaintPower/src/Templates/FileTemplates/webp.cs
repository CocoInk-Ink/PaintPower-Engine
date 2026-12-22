/*
    PaintPower/src/Templates/FileTemplates/webp.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Webp : FileTemplate
{
    public Webp()
    {
        filetype = "webp";
        name = "WebP Image";
        description = "A modern image format developed by Google.";
        category = "Image";
    }
}