/*
    PaintPower/src/Dialogs/InputDialog.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Threading.Tasks;

using Toolbox.Accessibility.Translation;

namespace PaintPower.Dialogs;

public partial class InputDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public InputDialog(string title, string prompt, string placeholder = "")
    {
        InitializeComponent();
        Title = Translator.Map(title);
        PromptText.Text = Translator.Map(prompt);
        InputBox.Text = placeholder;
    }

    public Task<string?> ShowAsync(Window parent)
    {
        return this.ShowDialog<string?>(parent);
    }

    private void OnOk(object? sender, RoutedEventArgs e)
    {
        Close(InputBox.Text);
    }
}