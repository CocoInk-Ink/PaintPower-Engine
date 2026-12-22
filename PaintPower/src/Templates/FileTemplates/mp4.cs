/*
    PaintPower/src/Templates/FileTemplates/mp4.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Mp4 : FileTemplate
{
    public Mp4()
    {
        filetype = "mp4";
        name = "MP4 Video";
        description = "A video file format based on the MPEG-4 Part 14 standard.";
        category = "Video";
    }
}