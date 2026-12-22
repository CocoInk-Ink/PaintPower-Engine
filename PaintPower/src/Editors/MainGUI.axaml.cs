/*
    PaintPower/src/Editors/MainGUI.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using PaintPower.Editors;
using PaintPower.Editors.Logic;
using PaintPower.ProjectSystem;
using System.Threading.Tasks;
using Toolbox;
using Toolbox.Accessibility.Translation;

namespace PaintPower.Editors;

public partial class MainGUI : TranslatableControl
{
    public static MainGUI mainGUI = null!;

    public Header Header { get; private set; }
    public ProjectEditor? projectEditor;
    public Editor? CurrentEditor { get; private set; }

    public MainGUI()
    {
        InitializeComponent();

        mainGUI = this;

        Header = new Header();
        ShowHeader();

        // Default view
        SetEditor(new HomeView());
    }

    // ------------------------------------------------------------
    // Header control
    // ------------------------------------------------------------
    public void HideHeader()
    {
        HeaderPart.Content = null;
    }

    public void ShowHeader()
    {
        HeaderPart.Content = Header;
    }

    public void SetStatus(string status)
    {
        if (CurrentEditor is ProjectEditor current)
        {
            current.SetStatus(status);
        }
    }

    // ------------------------------------------------------------
    // Editor switching
    // ------------------------------------------------------------
    public void SetEditor(Editor editorInstance)
    {
        CurrentEditor = editorInstance;
        MainPart.Content = editorInstance;

        if (editorInstance is ProjectEditor projectEditor1)
            projectEditor = projectEditor1;

        Header.LoadDefinition(editorInstance.GetHeaderDefinition());
        Translator.TranslateTree(this);
    }

    public void CloseEditor()
    {
        CurrentEditor = null;
        MainPart.Content = null;
        projectEditor = null;
        SetEditor(new HomeView());
    }

    // ------------------------------------------------------------
    // Project actions
    // ------------------------------------------------------------
    public async Task NewProject()
    {
        var editor = new ProjectEditor();
        projectEditor = editor;
        SetEditor(editor);

        ShowHeader();
    }

    public async Task OpenProject(string path)
    {
        var editor = new ProjectEditor();
        SetEditor(editor);

        await editor.Logic.LoadProject(path, false);
        ShowHeader();
    }

    public async Task SaveProject()
    {
        if (CurrentEditor is ProjectEditor projectEditor)
            await projectEditor.Logic.SaveProject();
    }

    public void CloseProject()
    {
        if (CurrentEditor is ProjectEditor projectEditor)
            projectEditor.Logic.CloseProject();

        SetEditor(new HomeView());
    }

    // ------------------------------------------------------------
    // File actions
    // ------------------------------------------------------------
    public async Task OpenFolder(string folderPath)
    {
        var editor = new FolderEditor(folderPath);
        SetEditor(editor);
        ShowHeader();
    }

    public async Task NewSingleFile()
    {
        var editor = new SingleFileEditor();
        SetEditor(editor);
        ShowHeader();
    }

    public async Task OpenSingleFile(string filePath)
    {
        var editor = new SingleFileEditor(filePath);
        SetEditor(editor);
        ShowHeader();
    }

    public void OpenFile(string path)
    {
        if (CurrentEditor is ProjectEditor projectEditor)
            projectEditor.Logic.OpenFile(path);
    }

    public void CloseCurrentEditor()
    {
        if (CurrentEditor is ProjectEditor projectEditor)
            projectEditor.Logic.CloseCurrentEditor();
    }

    // ------------------------------------------------------------
    // Login
    // ------------------------------------------------------------
    public async Task Login(string username, string password)
    {
        if (CurrentEditor is ProjectEditor projectEditor)
            await projectEditor.Logic.Login();
    }
}
