/*
    PaintPower/src/Templates/FileTemplates/xs.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Xs : FileTemplate
{
    public Xs()
    {
        filetype = "xs";
        name = "XScript source File";
        description = "Used by Sparkle, like JavaScript for Sparkle. A source file for the XScript programming language, which is used for scripting in Sparkle XML files.";
        category = "Programming";
    }
}