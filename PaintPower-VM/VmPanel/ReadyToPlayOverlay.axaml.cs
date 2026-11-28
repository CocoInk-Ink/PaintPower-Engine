using System;
using Avalonia.Controls;
using Avalonia.Input;

namespace PaintPower_VM.VMPanel;

public partial class ReadyToPlayOverlay : UserControl
{
	public event EventHandler? PlayClicked;

	public ReadyToPlayOverlay()
	{
		InitializeComponent();

		OverlayRoot.PointerPressed += OnOverlayPressed;
	}

	private void OnOverlayPressed(object? sender, PointerPressedEventArgs e)
	{
		PlayClicked?.Invoke(this, EventArgs.Empty);
	}
}