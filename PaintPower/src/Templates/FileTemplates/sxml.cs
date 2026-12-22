/*
    PaintPower/src/Templates/FileTemplates/sxml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Sxml : FileTemplate
{
    public Sxml()
    {
        filetype = "sxml";
        name = "Sparkle XML File";
        description = "A Sparkle XML file used for storing and exchanging data in Sparkle XML format.";
        category = "Data for Programming";
    }
}