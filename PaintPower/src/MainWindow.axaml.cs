/*
    PaintPower/src/MainWindow.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Toolbox.Keyboard;
using System;
using Avalonia.Controls.ApplicationLifetimes;

namespace PaintPower;

public partial class MainWindow : Toolbox.Accessibility.Translation.TranslatableWindow
{

#pragma warning disable CS8618
    public static MainWindow window => PaintPower_Engine.Window;
#pragma warning restore CS8618

    public MainWindow()
    {
        InitializeComponent();
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        // Initialize keyboard system
        KeyPress.init();

        // Attach MainGUI to the engine wrapper
        //App?.attachMainGUI(mainGui);

        // Key handlers
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, OnKeyUp, RoutingStrategies.Tunnel);

        // Load project if opened via double-click / OS association
        /*if (!string.IsNullOrWhiteSpace(StartupProjectPath))
        {
            await App.OpenProjectFile(StartupProjectPath);
        }*/
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        KeyPress.RegisterKeyDown(e.Key);
        //App.HandleKeyDown(e);
    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        KeyPress.RegisterKeyUp(e.Key);
        //App.HandleKeyUp(e);
    }
}
