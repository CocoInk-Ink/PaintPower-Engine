/*
    Toolbox/Controls.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Toolbox.Accessibility.Translation;
using Toolbox.Logging;
using Toolbox.Plumbing;

namespace Toolbox;

public interface ITranslatable
{
	void TranslateGUI();
	void Refresh();
}

public class TranslatableControl : UserControl, ITranslatable
{
	public TranslatableControl() : base()
	{

		this.AttachedToVisualTree += (_, __) =>
		{
			Refresh();
			Translator.LanguageChanged += Refresh;
		};

		this.DetachedFromVisualTree += (_, __) =>
		{
			Translator.LanguageChanged -= Refresh;
		};
	}

	public virtual void TranslateGUI()
	{
		Translator.LanguageChanged += () =>
		{
			Log.Info("Language changed, updating translations.");
		};
	}

	public void Refresh()
	{
		TranslateGUI();
		InvalidateVisual();
	}
}

public interface IControlWithImages
{
	void PipeAndLoadImages();
}

public class TranslatableButton : Button, ITranslatable
{
	public void TranslateGUI()
	{
		Translator.LanguageChanged += () =>
		{
			Log.Info("Language changed, updating translations.");
		};
	}

	public void Refresh()
	{
		TranslateGUI();
		InvalidateVisual();
	}

	public void AddTranslateHandler(Action? action)
	{
		Translator.LanguageChanged += action;
	}

	public void SetClasses(string[] classes)
	{
		ControlCreator.SetClasses(classes, this);
	}
}

public static class ControlCreator
{
	public static TranslatableButton CreateTranslatableButton(string text, bool? justTranslate = true, EventHandler<Avalonia.Interactivity.RoutedEventArgs>? onClick = null, string[]? classes = null)
	{
		var b = new TranslatableButton
		{
			Content = text
		};

		if (justTranslate == true)
		{
			Translator.LanguageChanged += () =>
			{
				b.Content = Translator.Translate(text);
			};
		}

		if (onClick != null) b.Click += onClick;

		if (classes != null)
		{
			b.Classes.Clear();

			foreach (var item in classes)
			{
				b.Classes.Add(item);
			}
		}

		return b;
	}

	public static T SetClasses<T>(string[] classes, T t)
	{
		if (t is Avalonia.StyledElement control)
		{
			control.Classes.Clear();
			foreach (var item in classes)
			{
				control.Classes.Add(item);
			}
		}
		return t;
	}
}

public interface IAnimatedSurface
{
	IReadOnlyDictionary<string, Bitmap[]> Animations { get; }

	void SetAnimation(string name, Bitmap[] animation);
	void PlayAnimation(string name);
	void StopAnimation();
	void SetFrame(string animation, int frameIndex);
}

public class AnimatedButton : Button, IAnimatedSurface
{
	private readonly Dictionary<string, Bitmap[]> animations = new();

	private readonly DispatcherTimer timer = new();
	private int currentFrame;
	private Bitmap[]? currentAnimation;

	private readonly Image image = new();

	public AnimatedButton()
	{
		Content = image;

		timer.Interval = TimeSpan.FromMilliseconds(100);
		timer.Tick += OnAnimationTick;
	}

	public IReadOnlyDictionary<string, Bitmap[]> Animations => animations;

	public void SetAnimation(string name, Bitmap[] animation)
	{
		animations[name] = animation;
	}

	public void StopAnimation()
	{
		timer.Stop();
		currentAnimation = null;
		currentFrame = 0;
	}

	public void SetFrame(string animation, int frameIndex)
	{
		image.Source = animations[animation][frameIndex];
	}

	public void PlayAnimation(string name)
	{
		if (!animations.TryGetValue(name, out var frames) ||
			frames.Length == 0)
		{
			return;
		}

		StopAnimation();

		currentAnimation = frames;

		image.Source = frames[0];

		currentFrame = 1;
		timer.Start();
	}

	private void OnAnimationTick(object? sender, EventArgs e)
	{
		if (currentAnimation is null)
			return;

		if (currentFrame >= currentAnimation.Length)
		{
			StopAnimation();
			return;
		}

		image.Source = currentAnimation[currentFrame];

		currentFrame++;
	}
}

public class AnimatedClapperboardButton : AnimatedButton
{

	public AnimatedClapperboardButton() : base()
	{
		SetAnimation("Open", new[]
		{
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardOpen.open1),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardOpen.open2),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardOpen.open3),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardOpen.open4)
		});

		SetAnimation("Close", new[]
		{
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardClose.close1),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardClose.close2),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardClose.close3),
			ResourceKit.AsBitmap(ResourceKit.Images.Animated.Clapperboard.ClapperboardClose.close4)
		});

		SetFrame("Open", 3);
	}
}