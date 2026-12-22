/*
    PaintPower/src/Templates/FileTemplates/asm.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Asm : FileTemplate
{
    public Asm()
    {
        filetype = "asm";
        name = "Assembly File";
        description = "An assembly language file";
        category = "Programming";
    }
}