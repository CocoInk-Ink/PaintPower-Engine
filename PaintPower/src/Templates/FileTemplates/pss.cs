/*
    PaintPower/src/Templates/FileTemplates/pss.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Pss : FileTemplate
{
    public Pss()
    {
        filetype = "pss";
        name = "Paint Style Sheet File";
        description = "A style sheet file format used by xPaint. Like how CSS is for HTML, but for xPaint's style system.";
        category = "Style Programming (xPaint)";
    }
}