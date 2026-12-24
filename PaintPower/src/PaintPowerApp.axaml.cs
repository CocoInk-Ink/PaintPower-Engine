/*
    PaintPower/src/PaintPowerApp.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PaintPower.Theming;
using Toolbox.Logging;
using Toolbox.Sessions;
using Toolbox;

namespace PaintPower;

public class PaintPowerApp : Application
{

	public static Action<IClassicDesktopStyleApplicationLifetime>? Setup;

	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		
		base.OnFrameworkInitializationCompleted();
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			SetupMousePointer();
			Setup?.Invoke(desktop);
		}
	}

	public void SetupMousePointer()
	{
		Resources["PointerCursor"] = CustomCursor.Pointer;
		Resources["HandCursor"] = CustomCursor.Hand;
		Resources["TextCursor"] = CustomCursor.Text;
	}
}
