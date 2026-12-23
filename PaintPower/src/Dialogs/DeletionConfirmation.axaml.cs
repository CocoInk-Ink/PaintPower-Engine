/*
    PaintPower/src/Dialogs/DeletionConfirmation.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

using Toolbox.Accessibility.Translation;

namespace PaintPower.Dialogs;

public partial class DeletionConfirmationDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public DeletionConfirmationDialog(string? itemName = null)
    {
        InitializeComponent();
        Title = Translator.Map("Delete this item?!");
        PromptText.Text = string.IsNullOrWhiteSpace(itemName)
            ? Translator.Map("Are you sure you want to this item?")
            : Translator.Format("Are you sure you want to delete {0}?", itemName);
        PromptText2.Text = string.IsNullOrWhiteSpace(itemName)
            ? Translator.Map("(You may not be able to recover this after deletion!)")
            : Translator.Map("This cannot be recovered after deletion.");
    }

    public Task<string?> ShowAsync(Window parent)
    {
        // This returns a Task<string?> that completes when Close(result) is called
        return this.ShowDialog<string?>(parent);
    }

    private void OnDelete(object? sender, RoutedEventArgs e)
    {
        Close("delete");
    }

    private void OnCancel(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}