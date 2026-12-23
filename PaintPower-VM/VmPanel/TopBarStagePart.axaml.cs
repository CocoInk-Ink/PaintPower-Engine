/*
    PaintPower-VM/VmPanel/TopBarStagePart.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using System;
using Avalonia.Controls;
using Toolbox;

namespace PaintPower_VM.VMPanel;

public partial class TopBarStagePart : TranslatableControl
{

	private bool isRunning;
	public event Action? FullscreenClicked;

	public TopBarStagePart()
	{
		InitializeComponent();

		FullscreenButton.Click += (_, _) =>
			FullscreenClicked?.Invoke();
	}

	public void SetTouchable(bool isTouchable)
	{
		this.IsHitTestVisible = isTouchable;
	}
}
