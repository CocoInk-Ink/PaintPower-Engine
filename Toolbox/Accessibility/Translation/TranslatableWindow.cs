using System;
using Avalonia.Controls;

namespace Toolbox.Accessibility.Translation;

public class TranslatableWindow : Window
{
    public TranslatableWindow()
    {
        Opened += OnOpened;
        Closed += OnClosed;
        Translator.LanguageChanged += OnLanguageChanged;
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        Translator.TranslateTree(this);
    }

    private void OnLanguageChanged()
    {
        Translator.TranslateTree(this);
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        Translator.LanguageChanged -= OnLanguageChanged;
    }
}