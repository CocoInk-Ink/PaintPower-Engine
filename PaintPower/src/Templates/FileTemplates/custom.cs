/*
    PaintPower/src/Templates/FileTemplates/custom.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Custom : FileTemplate
{
    public Custom()
    {
        filetype = "";
        name = "";
        description = "";
        category = "";
        isCustom = true;
    }
}