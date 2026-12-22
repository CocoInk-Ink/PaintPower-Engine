/*
    PaintPower/src/Templates/FileTemplates/json.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Json : FileTemplate
{
    public Json()
    {
        filetype = "json";
        name = "JSON File";
        description = "A JSON file used for storing and exchanging data in JavaScript Object Notation format.";
        category = "Data for Programming";
    }
}