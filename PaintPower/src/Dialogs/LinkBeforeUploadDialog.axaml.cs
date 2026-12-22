/*
    PaintPower/src/Dialogs/LinkBeforeUploadDialog.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace PaintPower.Dialogs;

public partial class LinkBeforeUploadDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public LinkBeforeUploadDialog()
    {
        InitializeComponent();

        if (CreateNewButton != null) CreateNewButton.Click += (_, __) => this.Close("new");
        if (LinkExistingButton != null) LinkExistingButton.Click += (_, __) => this.Close("existing");
        if (CancelButton != null) CancelButton.Click += (_, __) => this.Close("cancel");
    }
}
