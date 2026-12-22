/*
    PaintPower/src/Templates/FileTemplates/xPaint.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Paint : FileTemplate
{
    public Paint()
    {
        filetype = "paint";
        name = "Paint builder File";
        description = "An xPaint file format.";
        category = "Programming (xPaint)";
    }
}