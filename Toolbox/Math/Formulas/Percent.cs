/*
    Toolbox/Math/Formulas/Percent.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

/* Percent.cs */

using System;

namespace Toolbox.Math.Formulas;

public static class Percent
{
    public static int calc(double part, double total)
    {
        return (int)System.Math.Round((part / total) * 100);
    }
}