/*
    PaintPower-VM/VM/VmRuntime.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using System;
using Avalonia.Threading;
using PaintPower_VM.VMPanel;
using Toolbox.Runtime;
using Toolbox.Sessions;

namespace PaintPower_VM.VM;

public class VmRuntime
{
	private PaintProjectRuntime? runtime;
	private DispatcherTimer? _runtimeTimer;
	private readonly StageAreaPart stage;

	public static VmRuntime? current;

	public bool IsRuntimeOld => runtime == null;

	public VmRuntime(StageAreaPart stage)
	{
		this.stage = stage;

		current = this;
	}
	
	public void NewRuntime()
	{
		runtime = new PaintProjectRuntime(
			Session.CurrentBuildSession,
			stageWidth: stage.StageWidth,
			stageHeight: stage.StageHeight);

		stage.SetRuntimeSprites(runtime.Sprites);
		// Start the project.
		runtime.Start();

		_runtimeTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(16)
		};
		_runtimeTimer.Tick += (_, _) => stage.UpdateProjectState(runtime.Tick(stage.keysDown));
	}

	public void Start()
	{
		if (runtime == null || _runtimeTimer == null) throw new Exception("Runtime not created!");
		_runtimeTimer.Start();
		runtime.Start();
	}

	public void Stop()
	{
		_runtimeTimer?.Stop();
		
	}

	public void Clear()
	{
		_runtimeTimer?.Stop();
		_runtimeTimer = null;
		if (runtime != null)
		{
			foreach (var sprite in runtime.Sprites.Values)
				sprite.Dispose();
			runtime = null;
		}

		current = null;
	}
}