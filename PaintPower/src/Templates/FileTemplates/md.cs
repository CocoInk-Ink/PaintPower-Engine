/*
    PaintPower/src/Templates/FileTemplates/md.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Md : FileTemplate
{
    public Md()
    {
        filetype = "md";
        name = "Markdown File";
        description = "A Markdown file used for creating formatted text using a simple and lightweight syntax.";
        category = "Text Formatting";
    }
}