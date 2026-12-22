/*
    PaintPower/src/Templates/FileTemplates/script.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Script : FileTemplate
{
    public Script()
    {
        filetype = "script";
        name = "Script File";
        description = "A general script file";
        category = "Programming";
    }
}