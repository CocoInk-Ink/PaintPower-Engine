/*
    PaintPower/src/ProjectSystem/ProjectLoader.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PaintPower.Editors;
using PaintPower.Editors.Logic;
using Toolbox.Logging;
using Avalonia.Platform;
using Toolbox.Plumbing;
using Toolbox.Plumbing.Pipes;

namespace PaintPower.ProjectSystem;

public class ProjectLoader
{
    public static Uri? DefaultProjectAsset { get; set; }

    public async Task LoadDefaultProject(PaintProject project, ProjectEditorLogic logic)
    {
        // Embedded ZIP inside the application
        string path = DefaultProjectAsset is null
            ? ResourceKit.Other.Paths.DefaultProject_1
            : ResourceKit.Plumber.AssetPipe.PipeOut(DefaultProjectAsset);

        Log.QuickLog($"Project path: {path}");

        // Try to open the embedded ZIP
        if (path == string.Empty || path == null)
        {
            Log.QuickLog("Default Project does not exist!");
            project.Metadata = new ProjectMetadata { name = "Untitled Project" };
            return;
        }

        logic.RefreshUI();

        if (path != null)
        {
            await logic.LoadProject(path, true);
        }

        // IMPORTANT: Reset path so Save asks for a location
        project.ProjectPath = "";
    }

    public void LoadProjectFromSystem() { }
}