/*
    PaintPower/src/Templates/FileTemplates/wxv.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Wxv : FileTemplate
{
    public Wxv()
    {
        filetype = "wxv";
        name = "Wet Paint Video";
        description = "A video file format used by xPaint.";
        category = "Video (xPaint)";
    }
}