/*
    PaintPower/src/FileExplorer/ExplorerRow.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

// ExplorerRow.cs

using System;

namespace PaintPower.FileExplorer;

public class ExplorerRow
{
    public ExplorerItem Item { get; set; }
    public int Depth { get; set; }
    public bool IsExpanded { get; set; }
    public bool IsRenaming { get; set; } = false;

    public bool IsDragHover { get; set; }
    public bool IsDraggingSelf { get; set; }

}