/*
    PaintPower/src/Dialogs/SelectServerProjectDialog.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System.Collections.Generic;
using Toolbox.Networking;

namespace PaintPower.Dialogs;

public partial class SelectServerProjectDialog : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public SelectServerProjectDialog(List<ProjectInfo> projects)
    {
        InitializeComponent();

        ProjectList.ItemsSource = projects;

        CancelButton.Click += (_, __) => Close(null);
        SelectButton.Click += OnSelectClicked;
    }

    private void OnSelectClicked(object? sender, RoutedEventArgs e)
    {
        if (ProjectList.SelectedItem is ProjectInfo info)
            Close(info.id);
        else
            Close(null);
    }
}
