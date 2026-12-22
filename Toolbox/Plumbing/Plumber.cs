/*
    Toolbox/Plumbing/Plumber.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using System.Collections.Generic;
using System.IO;
using Toolbox.Plumbing.Pipes;
using Toolbox.Sessions;

namespace Toolbox.Plumbing;

public class Plumber
{
	// Don't make nullable, should throw if not initialized. Don't init in constructor.
	public static Plumber MainPlumber = null!;

	// Pipes and stuff
	private readonly Dictionary<string, Pipe> pipes = new();

	public Pipe GetPipe(string pipeName) => this.pipes[pipeName];

	public AssetPipe AssetPipe { get; private set; }
	public PluginPipe PluginPipe { get; private set; }

	public string path;

	string PipesPath => Path.Combine(this.path, "Pipes");

	public Plumber()
	{
		path = Path.Combine(Session.Current.AppDir(), "Plumber");

		if (!Directory.Exists(path)) Directory.CreateDirectory(path);

		Console.WriteLine(path);

		AssetPipe = makeAssetPipe();
		PluginPipe = makePluginPipe();
		pipes.Add("NetworkPipe", new Pipe("NetworkPipe", Path.Combine(PipesPath, "NetworkPipe")));
	}

	private AssetPipe makeAssetPipe()
	{
		var p = new AssetPipe("AssetPipe", Path.Combine(PipesPath, "Assets"));
		pipes.Add("AssetPipe", p); return p;
	}

	private PluginPipe makePluginPipe()
	{
		var p = new PluginPipe("PluginPipe", Path.Combine(PipesPath, "PluginPipe"));
		pipes.Add("PluginPipe", p);
		return p;
	}

	public void MakeMainPlumber()
	{
		MainPlumber = this;
	}
}