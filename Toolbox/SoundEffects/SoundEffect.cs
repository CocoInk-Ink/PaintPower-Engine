/*
    Toolbox/SoundEffects/SoundEffect.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using System.Collections.Generic;
using Toolbox.Media.Sound.Player;
using Toolbox.Plumbing;

namespace Toolbox.SoundEffects;

public class SoundEffect
{
    private readonly List<Media.Media> MediaList = new();

    public SoundEffect(params string[] names)
    {
        foreach (var name in names)
        {
            try
            {
                var media = new Media.Media(Plumber.MainPlumber.AssetPipe.GetExtractedPath("Sounds/" + name + ".wav"));
                media.Load();
                MediaList.Add(media);
            }
            catch { }
        }
    }

    public async void Play()
    {
        foreach (var media in MediaList)
        {
            // Create a NEW player for each sound
            var player = new SoundPlayer(media);

            // Fire and forget
            player.Play();
        }
    }

    public void Stop()
    {
        // Optional: stop all players if you track them
    }
}
