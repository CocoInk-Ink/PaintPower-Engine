/*
    PaintPower/src/PaintPower_Engine.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using PaintPower.Editors;
using PaintPower.FileEditors;
using PaintPower.Templates.FileTemplates;
using PaintPower.Theming;
using Toolbox;
using Toolbox.Accessibility.Translation;
using Toolbox.Keyboard;
using Toolbox.Logging;
using Toolbox.Plumbing;
using Toolbox.Plumbing.Pipes;
using Toolbox.Sessions;
using Toolbox.SoundEffects;
using Toolbox.Time;

namespace PaintPower;


// Keep this, or else the compiler will complain about junk I don't want to hear right now.
#pragma warning disable CS8618

/// <summary>
/// This should become the main hook for the entire application.
/// </summary>
public partial class PaintPower_Engine
{

    public static PaintPower_Engine App { get; set; }

    // Main window and desktop lifetime references.
    private static MainWindow _window;
    private static IClassicDesktopStyleApplicationLifetime _desktop;

    // Public accessors for the main window and desktop lifetime.
    public static MainWindow Window { get => (_window != null) ? _window : throw new Exception("Window is null."); protected set => _window = value ?? throw new Exception("Window is null."); }
    public static IClassicDesktopStyleApplicationLifetime Desktop { get => (_desktop != null) ? _desktop : throw new InvalidOperationException("Desktop lifetime is null."); protected set => _desktop = value ?? throw new InvalidOperationException("Desktop lifetime is null."); }

    public static string Version => $"Alpha 1.0.0.0 build {new Time().getBuildTime()}";
    public static string? StartupProjectPath { get; set; }

    public static string SelectedLanguage => Translator.lang ?? "en";
    public static string DataFolderPath => Session.Current.AppDataFolder();
    public static string AppFolderPath => Session.Current.AppDir();

    /// <summary>
    /// Entry point method
    /// </summary>
    public virtual void Startup(string[] args)
    {

        /// Main setup section for the application.
        PaintPowerApp.Setup = desktop =>
        {
            Desktop = desktop;

            // Register built-in themes
            RegisterThemes();

            // If this is the first run, put the first run dialog.
            if (Session.Current.isFirstRunOrDamaged) CreateFirstRunWindow(Desktop.Args);
            else
            {
                Log.QuickLog("Normal startup detected.");
                Session.Current.Unpack();
                Desktop.MainWindow = CreateMainWindow(Desktop.Args);
            }

            // Window has been created. Start the Application now.
            string langPath = Path.Combine(Session.Current.AppDataFolder(), "lang.txt");
            if (!File.Exists(langPath))
            {
                File.Create(langPath);
                File.WriteAllText(langPath, "en");
            }

            Window.Cursor = CustomCursor.Pointer;

            SetupTranslation(File.ReadAllText(langPath));
        };

        // Startup section for the application.
#if DEBUG
        Session.InitializeSession<PaintPowerApp>(args, "Testing", "PaintPower-Engine");
#else
        	Session.InitializeSession<PaintPowerApp>(args, PaintPower_Engine.Version, "PaintPower-Engine");
#endif
    }

    public virtual void CreateFirstRunWindow(string[]? args)
    {
        Log.QuickLog("First run or damaged data detected.");
        var firstLaunchWindow = new FirstLaunchWindow();
        firstLaunchWindow.ProceedRequested += () =>
        {
            Session.Current.Unpack(); // Unpack resources on first run

            Desktop.MainWindow = CreateMainWindow(args);
            firstLaunchWindow.Close();
        };
        Desktop.MainWindow = firstLaunchWindow;
    }

    protected static MainWindow CreateMainWindow(string[]? args)
    {
        Window = new MainWindow();

        if (args != null && args.Length > 0 &&
            System.IO.File.Exists(args[0]))
        {
            StartupProjectPath = args[0];
        }

        return Window;
    }

    public static void RegisterThemes()
    {
        ThemeManager.RegisterBuiltInTheme("PaintPower", "PaintPowerTheme");
        ThemeManager.ApplyTheme("PaintPower");
    }

    public static void SetupTranslation(string lang)
    {
        Translator.Load(lang);

        if (Desktop.MainWindow is Window mainWindow)
            Translator.TranslateTree(mainWindow);
    }

    public static async Task BuildProject()
    {

        var logic = ProjectEditor.CurrentProjectEditor.Logic;

        if (logic == null)
        {
            Log.QuickLog("Logic is null.");
            return;
        }

        await logic.BuildProject();
        SoundEffects.Play(SoundEffects.Build);
    }

    public static async Task BuildAndRun()
    {
        await BuildProject();
        RunProject();
    }

    public static void RunProject()
    {
        ProjectEditor.CurrentProjectEditor.Logic.RunProject();
    }
}

#pragma warning restore CS8618