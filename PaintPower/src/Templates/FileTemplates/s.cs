/*
    PaintPower/src/Templates/FileTemplates/s.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class S : FileTemplate
{
    public S()
    {
        filetype = "s";
        name = "Assembly File";
        description = "An assembly language file";
        category = "Programming";
    }
}