/*
    PaintPower/src/Templates/FileTemplates/htm.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Htm : FileTemplate
{
    public Htm()
    {
        filetype = "htm";
        name = "HTM File";
        description = "An HTM file";
        category = "Web Development";
    }
}