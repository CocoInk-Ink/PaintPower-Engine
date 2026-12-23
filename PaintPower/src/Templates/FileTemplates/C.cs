/*
    PaintPower/src/Templates/FileTemplates/C.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class C : FileTemplate
{
    public C()
    {
        filetype = "c";
        name = "C Source File";
        description = "A source file for the C programming language.";
        category = "Programming";
    }
}