/*
    Toolbox/SoundEffects/SoundEffects.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using Toolbox.SoundEffects.Effects;

namespace Toolbox.SoundEffects;

public static class SoundEffects
{
    public static SoundEffect Click = new Click();
    public static SoundEffect Build = new BuildSound();
	public static SoundEffect Slam = new Slam();
	public static SoundEffect Open = new Open();

    public static void Play(SoundEffect soundEffect)
    {
        soundEffect.Play();
    }

    //public static SoundEffect Clank = new Clank();
}