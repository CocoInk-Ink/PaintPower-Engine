/*
    PaintPower/src/Templates/FileTemplates/yaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Yaml : FileTemplate
{
    public Yaml()
    {
        filetype = "yaml";
        name = "YAML File";
        description = "A YAML file used for storing and exchanging data in YAML Ain't Markup Language format.";
        category = "Data for Programming";
    }
}