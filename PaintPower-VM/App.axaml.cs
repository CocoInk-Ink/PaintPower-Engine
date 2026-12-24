/*
    PaintPower-VM/App.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Toolbox;
using Toolbox.Plumbing;

namespace PaintPower_VM;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        _ = new Toolkit();
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    public void SetupMousePointer()
    {
        Resources["PointerCursor"] = CustomCursor.Pointer;
        Resources["HandCursor"] = CustomCursor.Hand;
        Resources["TextCursor"] = CustomCursor.Text;
    }
}