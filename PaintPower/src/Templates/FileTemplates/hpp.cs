/*
    PaintPower/src/Templates/FileTemplates/hpp.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Hpp : FileTemplate
{
    public Hpp()
    {
        filetype = "hpp";
        name = "C++ Header File";
        description = "A C++ header file used for declaring functions, classes, and variables.";
        category = "Programming";
    }
}