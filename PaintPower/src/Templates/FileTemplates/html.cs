/*
    PaintPower/src/Templates/FileTemplates/html.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Html : FileTemplate
{
    public Html()
    {
        filetype = "html";
        name = "HTML File";
        description = "An HTML file";
        category = "Web Development";
    }
}