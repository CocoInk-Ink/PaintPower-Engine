/*
    PaintPower/src/Templates/FileTemplates/flv.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Flv : FileTemplate
{
    public Flv()
    {
        filetype = "flv";
        name = "FLV Video";
        description = "A video file format used by Adobe Flash Player.";
        category = "Video";
    }
}