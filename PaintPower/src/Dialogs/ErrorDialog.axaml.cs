/*
    PaintPower/src/Dialogs/ErrorDialog.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PaintPower.Dialogs;

public partial class ErrorDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public ErrorDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
    }

    private void OnOk(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    public static async Task ShowAsync(Window parent, string message)
    {
        var dlg = new ErrorDialog(message);
        await dlg.ShowDialog(parent);
    }
}
