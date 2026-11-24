using System;
using Avalonia.Threading;
using PaintPower_VM.VMPanel;
using Toolbox.Runtime;
using Toolbox.Sessions;

namespace PaintPower_VM.VM;

public class VmRuntime
{
	private PaintProjectRuntime? runtime;
	private DispatcherTimer _runtimeTimer;
	private readonly StageAreaPart stage;

	public VmRuntime(StageAreaPart stage)
	{
		this.stage = stage;

		NewRuntime();
	}
	private void NewRuntime()
	{
		runtime = new PaintProjectRuntime(Session.CurrentBuildSession);

		stage.SetRuntimeSprites(runtime.Sprites);
		// Start the project.
		runtime.Start();

		var _runtimeTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(16)
		};
		_runtimeTimer.Tick += (_, _) => stage.UpdateProjectState(runtime.Tick());
		_runtimeTimer.Start();
	}

	private void d() { }

	private void StopRuntime()
	{
		_runtimeTimer?.Stop();
		
	}

	private void ClearRuntime()
	{
		_runtimeTimer?.Stop();
		_runtimeTimer = null;
		if (runtime != null)
		{
			foreach (var sprite in runtime.Sprites.Values)
				sprite.Dispose();
			runtime = null;
		}
	}
}