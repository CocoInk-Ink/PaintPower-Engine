using System;
using Avalonia.Controls;

namespace PaintPower_VM.VMPanel;

public partial class ReadyToPlayOverlay : UserControl
{
    public event EventHandler? PlayClicked;

    public ReadyToPlayOverlay()
    {
        InitializeComponent();

        PlayButton.Click += (_, _) =>
        {
            PlayClicked?.Invoke(this, EventArgs.Empty);
        };
    }
}