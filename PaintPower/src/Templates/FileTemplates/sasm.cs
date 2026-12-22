/*
    PaintPower/src/Templates/FileTemplates/sasm.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Sasm : FileTemplate
{
    public Sasm()
    {
        filetype = "sasm";
        name = "SuperAssembly File";
        description = "A SuperAssembly file";
        category = "Programming";
    }
}