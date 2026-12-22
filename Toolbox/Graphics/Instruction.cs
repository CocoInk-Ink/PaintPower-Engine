/*
    Toolbox/Graphics/Instruction.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using Avalonia.Media;

namespace Toolbox.Graphics
{
    public class GfxInstruction
    {
        public Color color { get; set; }
        
        public int xfrom { get; set; }
        public int yfrom { get; set; }

        public int xto { get; set; }
        public int yto { get; set; }

        public int thickness { get; set; }
    }
}