/*
    PaintPower/src/Templates/FileTemplates/wxa.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Wxa : FileTemplate
{
    public Wxa()
    {
        filetype = "wxa";
        name = "Wet Paint Animation";
        description = "An animation file format used by xPaint.";
        category = "Animation (xPaint)";
    }
}