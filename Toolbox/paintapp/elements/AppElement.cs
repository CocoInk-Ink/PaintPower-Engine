/*
    Toolbox/paintapp/elements/AppElement.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using Avalonia.Controls;
using Toolbox;
using Toolbox.Accessibility.Translation;

namespace Toolbox.paintapp.elements;

public class AppElement : UserControl
{
	/// <summary>
	/// Mostly used for a parent element with text-supported children.
	/// But a single text-element or non-text-element will have to use it too.
	/// </summary>

	public virtual string[] Strings => Array.Empty<string>(); // Used in translation

	/// <summary>
	/// Name given to object
	/// </summary>
	/// <exception>Must override or a exception will be thrown.</exception
	public virtual string ObjName => "default";

	public AppElement()
	{
		RootApp.App.RegisterElement(ObjName, this);
	}

	/// <summary>
	/// The translation function. Non-overridable, this function translates.
	/// Translator.Map falls back to english by default.
	/// </summary>
	private void Translate()
	{
		for (int i = 0; i < Strings.Length; i++)
		{
			Strings[i] = Translator.Map(Strings[i]);
		}
	}

	/// <summary>
	/// Set text of element. Use this function instead of setting 'text' directly.
	/// </summary>
	public virtual void SetTexts() {}

	private void SetText(string text) {}

	public virtual void Refresh()
	{
		Translate();
		SetTexts();
	}
}