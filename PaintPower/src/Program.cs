/*
    PaintPower/src/Program.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia;
using System;
using System.Runtime.InteropServices;
using Toolbox;
using Toolbox.Sessions;

namespace PaintPower;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) {
		PaintApplication.State = ApplicationState.PaintPower_Engine;

		#if DEBUG
			Session.InitializeSession<PaintPowerApp>(args, "Testing", "PaintPower-Engine");
		#else
        	Session.InitializeSession<PaintPowerApp>(args, PaintPower_Engine.Version, "PaintPower-Engine");
		#endif
    }


    [DllImport("kernel32.dll")]
    private static extern bool AllocConsole();

}
