/*
    PaintPower/src/Templates/FileTemplates/mov.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Mov : FileTemplate
{
    public Mov()
    {
        filetype = "mov";
        name = "MOV Video";
        description = "A video file format developed by Apple.";
        category = "Video";
    }
}