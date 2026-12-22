/*
    PaintPower/src/ProjectSystem/PaintProject.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using Avalonia.Controls;
using Avalonia.Platform.Storage;
using PaintPower.Dialogs;
using PaintPower.Editors.Logic;
using PaintPower.Editors.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Threading.Tasks;
using Toolbox.Logging;

namespace PaintPower.ProjectSystem;

public class PaintProject
{
    public string ProjectPath { get; set; } = ""; // Path to .xPaint file
    public TempWorkspace Workspace { get; }
    public ProjectMetadata Metadata { get; set; }
    public static PaintProject? Current { get; private set; }

    public List<PaintSprite> Sprites { get; private set; } = new();

    public PaintProject()
    {
        Workspace = new TempWorkspace();
        Metadata = new ProjectMetadata();
        Current = this;
        ProjectSettingsView._project = this;
    }

    // ------------------------------------------------------------
    // CREATE NEW PROJECT
    // ------------------------------------------------------------
    public void CreateNew(ProjectEditorLogic logic)
    {
        var loader = new ProjectLoader();
        _ = loader.LoadDefaultProject(this, logic);

        ProjectPath = "";
        Metadata = new ProjectMetadata { name = "Untitled", OpenFile = null };

        SaveMetadata();
    }

    // ------------------------------------------------------------
    // LOAD EXISTING PROJECT
    // ------------------------------------------------------------
    public async Task Load(string projectPath, Action<int, int>? onProgress = null)
    {
        ProjectPath = projectPath;

        // Reset workspace
        if (Directory.Exists(Workspace.Root))
            Directory.Delete(Workspace.Root, recursive: true);

        Directory.CreateDirectory(Workspace.Root);
        Directory.CreateDirectory(Workspace.ItemsDir);

        // Extract ZIP
        using (var archive = ZipFile.OpenRead(projectPath))
        {
            int total = archive.Entries.Count;
            int processed = 0;

            foreach (var entry in archive.Entries)
            {
                string destinationPath = Path.Combine(Workspace.Root, entry.FullName);

                if (entry.FullName.EndsWith("/"))
                {
                    Directory.CreateDirectory(destinationPath);
                }
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);
                    entry.ExtractToFile(destinationPath, overwrite: true);
                }

                processed++;
                onProgress?.Invoke(processed, total);
            }
        }

        // Load metadata
        string metaPath = Path.Combine(Workspace.Root, "project.json");
        if (File.Exists(metaPath))
        {
            string json = File.ReadAllText(metaPath);
            Metadata = JsonSerializer.Deserialize<ProjectMetadata>(json) ?? new ProjectMetadata();
        }
        else
        {
            Metadata = new ProjectMetadata();
        }

        // Load sprites
        Sprites.Clear();
        LoadSprites();
    }

    // ------------------------------------------------------------
    // SAVE PROJECT
    // ------------------------------------------------------------
    public async Task SaveToDisk(string? outputPath = null, Action<int, int>? onProgress = null)
    {
        SaveMetadata();

        string target = outputPath ?? ProjectPath;

        if (string.IsNullOrWhiteSpace(target))
            throw new InvalidOperationException("ProjectPath is empty. UI must provide a save path.");

        await Task.Run(async () =>
        {
            if (File.Exists(target))
                File.Delete(target);

            // Count files
            var files = Directory.GetFiles(Workspace.Root, "*", SearchOption.AllDirectories);
            int total = files.Length;
            int processed = 0;

            Log.QuickLog($"Found {total} files");

            using (var zip = ZipFile.Open(target, ZipArchiveMode.Create))
            {
                foreach (var file in files)
                {
                    string entryName = Path.GetRelativePath(Workspace.Root, file);
                    zip.CreateEntryFromFile(file, entryName);

                    processed++;
                    if (processed % 10 == 0) onProgress?.Invoke(processed, total);
                }
            }
        });

        ProjectPath = target;
    }

    // ------------------------------------------------------------
    // METADATA
    // ------------------------------------------------------------
    public void SaveMetadata()
    {
        string json = JsonSerializer.Serialize(Metadata, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(Workspace.Root, "project.json"), json);
    }

    // ------------------------------------------------------------
    // SPRITES
    // ------------------------------------------------------------
    public void LoadSprites()
    {
        Sprites.Clear();

        string spritesDir = Path.Combine(Workspace.ItemsDir, "sprites");
        if (!Directory.Exists(spritesDir))
            return;

        foreach (var dir in Directory.GetDirectories(spritesDir))
        {
            var sprite = new PaintSprite
            {
                Name = Path.GetFileName(dir),
                SpriteFolder = dir
            };

            sprite.LoadSkins();
            Sprites.Add(sprite);
        }
    }
}

// ------------------------------------------------------------
// PROJECT METADATA
// ------------------------------------------------------------
public class ProjectMetadata
{
    public string MetadataVersion { get; set; } = "v1";
    public string ProjectVersion { get; set; } = "1.0";
    public string Author { get; set; } = "Unknown";
    public string Description { get; set; } = "";
    public string PaintPowerVersion { get; set; } = "Pre Alpha 2.0";
    public string PaintScriptVersion { get; set; } = "Version 0.1";
    public string name { get; set; } = "Untitled Project";
    public string? OpenFile { get; set; }

    public double? StageWidth { get; set; } = 640;
    public double? StageHeight { get; set; } = 450;

    public string? serverId { get; set; } = null;

    public bool IsLinked()
    {
        if (serverId == "0") return false;
        return !string.IsNullOrEmpty(serverId);
    }
}
