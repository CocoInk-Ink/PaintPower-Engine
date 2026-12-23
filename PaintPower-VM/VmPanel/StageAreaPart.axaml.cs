/*
    PaintPower-VM/VmPanel/StageAreaPart.axaml.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower-VM.
*/

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using PaintPower_VM.VM;
using Toolbox;
using Toolbox.Display.Sprites;
using Toolbox.Logging;
using Toolbox.Runtime;
using Toolbox.SoundEffects;

namespace PaintPower_VM.VMPanel;

public partial class StageAreaPart : TranslatableControl
{
	private readonly Dictionary<string, Sprite> _sprites = new();
	private readonly VmRuntime vmRuntime;
	private bool isRunning;
	internal List<string> keysDown;

	public enum StageMode
	{
		Editor,
		Loading,
		ReadyToPlay,
		Playing
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		base.OnKeyDown(e);

		keysDown.Add(e.Key.ToString());
	}

	protected override void OnKeyUp(KeyEventArgs e)
	{
		base.OnKeyUp(e);

		keysDown.Remove(e.Key.ToString());
	}

	private void StartRuntime()
	{
		TopbarStage.ClapperboardButton.PlayAnimation("Close");
		isRunning = true;

		Task.Run(async () =>
		{
			await Task.Delay(200);

			SoundEffects.Slam.Play();

			VmRuntime.current?.Start();
		});
	}

	private void StopRuntime()
	{
		TopbarStage.ClapperboardButton.PlayAnimation("Open");

		isRunning = false;

		SoundEffects.Open.Play();

		// VmRuntime.current?.Stop();
	}

	private void ToggleRuntime()
	{
		if (isRunning)
		{
			StopRuntime();
		}
		else
		{
			StartRuntime();
		}
	}

	public StageAreaPart()
	{
		InitializeComponent();

		vmRuntime = new(this);

		HideExtraControls();

		TopbarStage.ClapperboardButton.Click += (_, _) =>
		{
			HidePlayOverlay();
			ToggleRuntime();
		};

		PlayButtonOverlay.PlayClicked += (_, _) =>
		{
			NewRuntime();
			ToggleRuntime();

			HidePlayOverlay();
		};

		ExitButton.Click += (sender, e) =>
		{
			StopRuntime();
		};
	}

	public int StageWidth => (int)StageControl.Width;
	public int StageHeight => (int)StageControl.Height;

	public void SetStageSize(int width, int height)
	{
		StageControl.SetSize(width, height);
		if (StageControl.Diplay.items.Count > 0)
			StageControl.Diplay.Tick(StageControl.SetBitmap);
	}

	private void NewRuntime()
	{
		if (VmRuntime.current?.IsRuntimeOld != true)
		{
			VmRuntime.current?.Clear();
		}

		VmRuntime.current?.NewRuntime();
		VmRuntime.current?.Start();
	}

	public void ShowProcessingPanel()
	{
		LoadingPart.IsVisible = true;
		InvalidateVisual();
	}

	public void HideProcessingPanel()
	{
		LoadingPart.IsVisible = false;
		InvalidateVisual();
	}

	public void HideExtraControls()
	{
		ExtraControls.IsVisible = false;
		InvalidateVisual();
	}

	public void ShowExtraControls()
	{
		ExtraControls.IsVisible = true;
		InvalidateVisual();
	}

	public void UpdateProjectState(RuntimeState state)
	{
		// 1. Log new messages from the runtime state
		foreach (var log in state.NewLogs)
		{
			Log.QuickLog($"Message from Runtime: {log}");
		}

		// 2. Update positions of stage elements.
		foreach (var target in state.Targets)
		{
			string spriteKey = string.IsNullOrWhiteSpace(target.Instance) ? target.Name : target.Instance;
			if (_sprites.TryGetValue(spriteKey, out var sprite))
			{
				sprite.x = target.X;
				sprite.y = target.Y;
				sprite.IsVisible = target.Visible;
			}
		}

		// 3. Refresh the stage display if needed
		if (state.RefreshNeeded)
		{
			StageControl.Diplay.Tick((Bitmap b) => { this.StageControl.SetBitmap(b); });
		}
	}

	public void SetRuntimeSprites(IReadOnlyDictionary<string, Sprite> sprites)
	{
		_sprites.Clear();
		StageControl.Diplay.items.Clear();

		foreach (var (key, sprite) in sprites)
		{
			_sprites[key] = sprite;
			_sprites[sprite.Name] = sprite;
			if (!string.IsNullOrWhiteSpace(sprite.InstanceName))
				_sprites[sprite.InstanceName] = sprite;
			StageControl.Diplay.items.Add(sprite);
		}
	}

	public void ShowPlayOverlay()
	{
		PlayButtonOverlay.IsVisible = true;
	}

	public void HidePlayOverlay()
	{
		PlayButtonOverlay.IsVisible = false;
	}

	public void SetMode(StageMode mode)
	{
		PlayButtonOverlay.IsVisible = false;
		LoadingPart.IsVisible = false;
		TopbarStage.SetTouchable(false); // Disable touch interaction for the top bar
		TopbarStage.IsVisible = true;
		ExtraControls.IsVisible = false;

		switch (mode)
		{
			case StageMode.Editor:
				break;

			case StageMode.Loading:
				LoadingPart.IsVisible = true;
				TopbarStage.SetTouchable(false); // Disable touch interaction for the top bar
				break;

			case StageMode.ReadyToPlay:
				TopbarStage.IsVisible = true;
				PlayButtonOverlay.IsVisible = true;
				ExtraControls.IsVisible = true;
				TopbarStage.SetTouchable(true); // Enable touch interaction for the top bar
				break;

			case StageMode.Playing:
				TopbarStage.IsVisible = true;
				ExtraControls.IsVisible = true;
				TopbarStage.SetTouchable(true); // Enable touch interaction for the top bar
				break;
		}
	}
}
