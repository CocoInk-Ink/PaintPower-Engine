/*
    PaintPower-VM/Program.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using Avalonia;
using Avalonia.Diagnostics;
using System;
using Toolbox;
using Toolbox.Sessions;

namespace PaintPower_VM;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) { 
		PaintApplication.State = ApplicationState.VM;

		Session.InitializeSession<App>(args, "1.0", "PaintPower Player");
	}

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
