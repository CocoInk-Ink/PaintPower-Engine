/*
    Toolbox/paintapp/elements/AppElementTextbox.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using Avalonia.Controls;
using Toolbox.Accessibility.Translation;

namespace Toolbox.paintapp.elements;

public class AppElementTextbox : AppElement
{
    private readonly TextBox textbox;

    public override string ObjName => "textbox";

    public override string[] Strings => new[]
    {
        "textbox.placeholder"
    };

    public string Text
    {
        get => textbox.Text ?? "";
        set => textbox.Text = value;
    }

    public string Watermark
    {
        get => textbox.Watermark ?? "";
        set => textbox.Watermark = value;
    }

    public AppElementTextbox()
    {
        textbox = new TextBox();

        Content = textbox;
    }

    public override void SetTexts()
    {
        textbox.Watermark = Translator.Map(Strings[0]);
    }
}