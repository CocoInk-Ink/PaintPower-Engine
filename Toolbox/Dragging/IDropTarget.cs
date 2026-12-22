/*
    Toolbox/Dragging/IDropTarget.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;

namespace Toolbox.Dragging;

public interface IDropTarget
{
    void OnDrop(object? payload);
}
