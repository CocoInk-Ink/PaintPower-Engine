/*
    Toolbox/PaintApplication.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using Avalonia.Controls;

namespace Toolbox;

#pragma warning disable IDE1006 // Naming Styles

public class PaintApplication
{
	public static ApplicationState State { get; set; }
	public static string xPaintVersion { get; set; } = "";
}

public enum ApplicationState
{
	VM,
	PaintPower_Engine,
	xPaint,
}

#pragma warning restore IDE1006 // Naming Styles