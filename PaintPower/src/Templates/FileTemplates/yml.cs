/*
    PaintPower/src/Templates/FileTemplates/yml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Yml : FileTemplate
{
    public Yml()
    {
        filetype = "yml";
        name = "YML File";
        description = "A YML file used for storing and exchanging data in YAML Ain't Markup Language format.";
        category = "Data for Programming";
    }
}