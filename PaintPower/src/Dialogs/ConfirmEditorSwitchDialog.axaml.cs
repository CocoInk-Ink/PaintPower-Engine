/*
    PaintPower/src/Dialogs/ConfirmEditorSwitchDialog.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PaintPower.Dialogs;

public partial class ConfirmEditorSwitchDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public ConfirmEditorSwitchDialog()
    {
        InitializeComponent();
    }

    private void OnCancel(object? sender, RoutedEventArgs e) => Close(false);

    private void OnSwitch(object? sender, RoutedEventArgs e) => Close(true);
}
