/*
    PaintPower-VM/VM/Processing/memory/MemoryItem.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

// MemoryItem.cs

using System;
using PaintPower_VM.VM.Processing.memory.Variables;

namespace PaintPower_VM.VM.Processing.memory;

public class MemoryItem
{
    public object? Value { get; set; }
    public VarType? Type { get; set; }
    public bool IsMutable { get; set; } = true;

    public bool IsObject => Value is VmObject;
    public bool IsPrimitive => !(Value is VmObject);
}
