/*
    PaintPower/src/FirstLaunchWindow.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Toolbox.Accessibility.Translation;

namespace PaintPower;

public partial class FirstLaunchWindow : Toolbox.Accessibility.Translation.TranslatableWindow
{
    public event Action? ProceedRequested;

    public FirstLaunchWindow()
    {
        InitializeComponent();
    }

    public void Proceed()
    {
        ProceedRequested?.Invoke();
    }

    private void Proceed_Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
	{
		Proceed();
	}

	protected override void OnOpened(EventArgs e)
	{
		base.OnOpened(e);

        var languages = Translator.GetAvailableLanguages().ToList();
        LangSelect.ItemsSource = languages.Select(language => language.Key).ToList();
        LangSelect.SelectedIndex = Math.Max(
            0,
            languages.FindIndex(language => language.Value == Translator.lang));
        LangSelect.SelectionChanged += OnLanguageSelectionChanged;
	}

    private void OnLanguageSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var languages = Translator.GetAvailableLanguages().ToList();
        int selectedIndex = LangSelect.SelectedIndex;
        if (selectedIndex < 0 || selectedIndex >= languages.Count)
            return;

        string languageCode = languages[selectedIndex].Value;
        File.WriteAllText(Path.Combine(PaintPower_Engine.DataFolderPath, "lang.txt"), languageCode);
        Translator.ChangeLang(languageCode);
    }
}