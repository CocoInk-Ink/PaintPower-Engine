/*
    Toolbox/Display/Sprites/RuntimeVideoElement.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

// RuntimeVideoElement.cs

namespace Toolbox.Display.Sprites
{
    public class RuntimeVideoElement : RuntimeSkinElement
    {
        public VideoPlayer? Player { get; set; }
        public bool Loop { get; set; }
        public bool AutoPlay { get; set; }
    }
}
