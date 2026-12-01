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
