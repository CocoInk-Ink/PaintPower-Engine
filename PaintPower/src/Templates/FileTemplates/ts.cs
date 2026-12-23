/*
    PaintPower/src/Templates/FileTemplates/ts.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Ts : FileTemplate
{
    public Ts()
    {
        filetype = "ts";
        name = "TypeScript File";
        description = "A TypeScript file";
        category = "Programming (Web Development)";
    }
}