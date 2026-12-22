/*
    PaintPower/src/Templates/FileTemplates/pxs.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Pxs : FileTemplate
{
    public Pxs()
    {
        filetype = "pxs";
        name = "Paint Script File";
        description = "A script file format used by xPaint.";
        category = "Programming (xPaint)";
    }
}