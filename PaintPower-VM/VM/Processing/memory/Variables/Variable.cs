/*
    PaintPower-VM/VM/Processing/memory/Variables/Variable.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

// Variable.cs

using System;
using System.Collections.Generic;
using PaintPower_VM.VM.Runtime;

namespace PaintPower_VM.VM.Processing.memory.Variables;

public class Variable : MemoryItem
{

    public bool IsReadonly = false;
    public bool HasBeenAssigned = false;

    public Variable(VarType? type = null, bool isMutable = true, object? initialValue = null)
    {
        Type = type;
        IsMutable = isMutable;
        Value = initialValue;
    }
}

public class VmFunction : MemoryItem
{
    public string Name { get; }
    public List<string> ParameterNames { get; }
    public VarType? ReturnType { get; }
    public List<Instruction> Body { get; }

    public VmFunction(
        string name,
        List<string> parameterNames,
        VarType? returnType,
        List<Instruction> body
    )
    {
        Name = name;
        ParameterNames = parameterNames;
        ReturnType = returnType;
        Body = body;

        // MemoryItem fields:
        Type = returnType;      // or a special "func" type
        IsMutable = false;      // usually functions are immutable
        Value = this;           // the value *is* the function object
    }
}

public class VmFuture : MemoryItem
{
    public bool IsCompleted { get; set; }
    public object? Result { get; set; }
    public VmThread Thread { get; }

    public VmFuture(VmThread thread)
    {
        Thread = thread;
        IsCompleted = false;
        Result = null;

        Type = new VarType("future");
        IsMutable = false;
        Value = this;
    }
}
