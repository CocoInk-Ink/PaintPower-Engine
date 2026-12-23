/*
    PaintPower/src/ProjectSystem/SpriteEditor/SpriteManagerView.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Interactivity;
using Toolbox.Accessibility.Translation;
using PaintPower.ProjectSystem;
using System;
using System.Collections.ObjectModel;
using System.IO;
using PaintPower.Dialogs;
using System.Threading.Tasks;
using Toolbox;

namespace PaintPower.ProjectSystem.SpriteEditor;

public partial class SpriteManagerView : TranslatableControl
{
    public ObservableCollection<PaintSprite> Sprites { get; } = new();

    private PaintProject? _project;

    public event Action<PaintSprite>? SpriteSelected;

    public SpriteManagerView()
    {
        InitializeComponent();
        SpriteList.Sprites = Sprites;
        SpriteList.SpriteSelected += OnSpriteSelected;
        SpriteList.SpriteDoubleTapped += OnSpriteDoubleTapped;
    }

    private string translate(string s)
    {
        return Translator.Map(s);
    }

    public override void TranslateGUI()
    {
        DeleteSpriteButton.Content = translate("Delete");
        ExportSpriteButton.Content = translate("Export");
        ImportSpriteButton.Content = translate("Import");
        RenameSpriteButton.Content = translate("Rename");
        DuplicateSpriteButton.Content = translate("Duplicate");
        NewSpriteButton.Content = translate("New Sprite");

        InvalidateVisual();
    }

    public void Initialize(PaintProject project)
    {
        _project = project;
        Sprites.Clear();

        foreach (var sprite in project.Sprites)
            Sprites.Add(sprite);
    }

    public void RefreshThumbnail(PaintSprite sprite)
    {
        SpriteList.RefreshThumbnail(sprite);
    }

    private void OnSpriteSelected(PaintSprite sprite)
    {
        if (_project != null)
            SpriteSelected?.Invoke(sprite);
    }

    private void OnSpriteDoubleTapped(PaintSprite sprite)
    {
        if (_project != null)
            SpriteSelected?.Invoke(sprite);
    }

    private void OnNewSprite(object? sender, RoutedEventArgs e)
    {
        if (_project == null) return;
        var name = Translator.Map("Sprite") + " " + (Sprites.Count + 1);

        string spritesDir = Path.Combine(_project.Workspace.ItemsDir, "sprites");
        Directory.CreateDirectory(spritesDir);

        string folder = Path.Combine(spritesDir, name);
        Directory.CreateDirectory(folder);

        // Create default files
        File.WriteAllText(Path.Combine(folder, "Sprite.json"),
		@"{
			""x"": 0,
			""y"": 0,
			""z"": 0,
			""name"": ""{name}""
		}".Replace("{name}", name));
        File.WriteAllText(Path.Combine(folder, "Sprite.pss"), "");
        File.WriteAllBytes(Path.Combine(folder, "Sprite.png"), Array.Empty<byte>());
        File.WriteAllBytes(Path.Combine(folder, "Sprite.wxa"), Array.Empty<byte>());
        Directory.CreateDirectory(Path.Combine(folder, "items"));

        var sprite = new PaintSprite
        {
            Name = name,
            SpriteFolder = folder
        };

        _project.Sprites.Add(sprite);
        Sprites.Add(sprite);
    }

    private void OnImportSprite(object? sender, RoutedEventArgs e)
    {
        if (SpriteList.SelectedSprite is PaintSprite sprite)
        {
            // TODO: Implement .pSprite import
        }
    }

    private void OnExportSprite(object? sender, RoutedEventArgs e)
    {
        if (SpriteList.SelectedSprite is PaintSprite sprite)
        {
            // TODO: Implement .pSprite export
        }
    }

    private void OnDuplicateSprite(object? sender, RoutedEventArgs e)
    {
        if (_project == null) return;
        if (SpriteList.SelectedSprite is not PaintSprite sprite)
            return;

        // Duplicate the sprite
        var newSprite = PaintSprite.Duplicate(sprite);

        // Add to project + UI
        _project.Sprites.Add(newSprite);
        Sprites.Add(newSprite);
    }

    private async void OnDeleteSprite(object? sender, RoutedEventArgs e)
    {
        if (_project == null) return;
        if (SpriteList.SelectedSprite is PaintSprite sprite)
        {
            var dialog = new DeletionConfirmationDialog();
            var window = MainWindow.window;
            var doDelete = await dialog.ShowAsync(window);
            if (doDelete == "delete")
            {
                PaintSprite.Delete(sprite);
                Sprites.Remove(sprite);
                _project.Sprites.Remove(sprite);
            }
        }
    }

    private async void OnRenameSprite(object? sender, RoutedEventArgs e)
    {
        if (SpriteList.SelectedSprite is not PaintSprite sprite)
            return;

        bool isValid = false;

        do
        {

            var dialog = new InputDialog("Rename sprite", Translator.Format("Enter new name for \"{0}\":", sprite.Name), sprite.Name);
            var window = MainWindow.window;
            var name = await dialog.ShowAsync(window);

            if (string.IsNullOrWhiteSpace(name)) {
                isValid = true; // Cancelled, keep old name
                continue;
            }

            string parent = Directory.GetParent(sprite.SpriteFolder)!.FullName;

            string? safeName = PaintSprite.SafeRename(name, parent);

            if (safeName == null)
            {
                var errorDialog = new PopupWindowDialog(translate("Error"), translate("Invalid name"), "Please enter a different name.");
                await errorDialog.ShowAsync(window);
                continue;
            }

            isValid = true;

            PaintSprite.Rename(sprite, safeName);
        } while (isValid == false);

        // Refresh UI
        Sprites.Remove(sprite);
        Sprites.Add(sprite);
    }
}