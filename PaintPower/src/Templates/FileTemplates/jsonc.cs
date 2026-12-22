/*
    PaintPower/src/Templates/FileTemplates/jsonc.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Jsonc : FileTemplate
{
    public Jsonc()
    {
        filetype = "jsonc";
        name = "JSON with Comments File";
        description = "A JSON file with comments";
        category = "Data for Programming";
    }
}