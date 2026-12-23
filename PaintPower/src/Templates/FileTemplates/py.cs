/*
    PaintPower/src/Templates/FileTemplates/py.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Py : FileTemplate
{
    public Py()
    {
        filetype = "py";
        name = "Python Script File";
        description = "A Python script file used for writing Python programming code.";
        category = "Programming";
    }
}