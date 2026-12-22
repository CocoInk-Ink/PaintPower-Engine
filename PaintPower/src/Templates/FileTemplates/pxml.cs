/*
    PaintPower/src/Templates/FileTemplates/pxml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Pxml : FileTemplate
{
    public Pxml()
    {
        filetype = "pxml";
        name = "Paint XML File";
        description = "An XML file format used by xPaint.";
        category = "Programming (xPaint)";
    }
}