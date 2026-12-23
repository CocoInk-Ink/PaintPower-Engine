/*
    Toolbox/Display/Sprites/RuntimeSkin.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

// RuntimeElement.cs

using System.Collections.Generic;

namespace Toolbox.Display.Sprites
{
    public class RuntimeSkin
    {
        public string Name { get; set; } = "";
        public string ScriptPath { get; set; } = "";

        public List<RuntimeSkinElement> Elements { get; set; } = new();
    }
}
