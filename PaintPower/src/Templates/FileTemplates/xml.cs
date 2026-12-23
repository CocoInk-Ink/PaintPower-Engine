/*
    PaintPower/src/Templates/FileTemplates/xml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Xml : FileTemplate
{
    public Xml()
    {
        filetype = "xml";
        name = "XML File";
        description = "An XML file used for storing and exchanging data in eXtensible Markup Language format.";
        category = "Data for Programming";
    }
}