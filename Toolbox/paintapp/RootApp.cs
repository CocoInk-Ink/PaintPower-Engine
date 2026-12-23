/*
    Toolbox/paintapp/RootApp.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using Avalonia.Controls;
using Toolbox.paintapp.elements;

namespace Toolbox.paintapp;

///
/// <summary>The root application controller</summary>
///
public class RootApp
{
    public static RootApp App { get; } = new();

    private RootApp() {}

    public Dictionary<string, AppElement> Elements = new();

    public bool NeedsRefresh = false;

	/// <summary>
	/// Used to refresh the application without a reset, like when changing the language.
	/// </summary>
    public void RefreshApp()
    {
        foreach (var el in Elements)
        {
            el.Value.Refresh();
        }
    }

	/// <summary>
	/// Registers an element to the application
	/// </summary>
	/// <param name="ObjName"></param>
	/// <param name="element"></param>
	/// <exception cref="Exception">Throws if the value of 'name' is "default"</exception>
	public void RegisterElement(string ObjName, AppElement element)
	{
		if (ObjName == "default") throw new Exception("Give element a ObjName to continue.");
		Elements[ObjName] = element;
	}

	/// <summary>
	/// Used for switching language
	/// </summary>
	/// <param name="name"></param>
	public void SwitchLanguage(string name, string shortName) {}
}