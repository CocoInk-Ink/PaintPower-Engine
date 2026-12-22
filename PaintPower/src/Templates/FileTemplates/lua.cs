/*
    PaintPower/src/Templates/FileTemplates/lua.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.Templates.FileTemplates;

public class Lua : FileTemplate
{
    public Lua()
    {
        filetype = "lua";
        name = "Lua Script File";
        description = "A Lua script file used for writing Lua programming code.";
        category = "Programming";
    }
}