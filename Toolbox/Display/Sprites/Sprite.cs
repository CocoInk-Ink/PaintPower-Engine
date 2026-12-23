/*
    Toolbox/Display/Sprites/Sprite.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

// Sprite.cs

using System;
using System.Linq;
using Toolbox.Display.DisplayIntegration;
using Toolbox.Graphics;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Toolbox.Logging;

namespace Toolbox.Display.Sprites
{
    public class Sprite : DIItem, IDisposable
    {
        private const double SkinElementBaseScale = 0.5;

        public string Name { get; set; } = "";
        public string InstanceName { get; set; } = "";

        // All skins (loaded from Skins.xml)
        public List<RuntimeSkin> Skins = new();
        public int CurrentSkinIndex = 0;

        // Snapshot graphic (what DIPlay draws)
        public Graphic SnapshotGraphic { get; private set; }

        // Whether the snapshot needs to be rebuilt
        public bool SnapshotDirty { get; set; } = true;
        public bool HasPlayingVideo =>
            CurrentSkin?.Elements
                .OfType<RuntimeVideoElement>()
                .Any(element => element.Player?.IsPlaying == true) == true;

        public RuntimeSkin? CurrentSkin
        {
            get
            {
                if (Skins.Count == 0)
                    return null;

                if (CurrentSkinIndex < 0 || CurrentSkinIndex >= Skins.Count)
                    CurrentSkinIndex = 0;

                return Skins[CurrentSkinIndex];
            }
        }

        public Sprite(double? x = null, double? y = null, int? skin = null)
        {
            if (x != null)
                this.x = (double)x;
            else
                this.x = Toolbox.Math.Random.calc((StageWidth / 2) * -1, (StageWidth / 2));

            if (y != null)
                this.y = (double)y;
            else
                this.y = Toolbox.Math.Random.calc((StageHeight / 2) * -1, (StageHeight / 2));

            if (skin != null)
                this.CurrentSkinIndex = (int)skin;
            else
                this.CurrentSkinIndex = 0;
        }

        public void SetSkin(int index)
        {
            if (index >= 0 && index < Skins.Count)
            {
                if (index == CurrentSkinIndex)
                {
                    SnapshotDirty = true;
                    return;
                }

                if (CurrentSkin is { } previousSkin)
                {
                    foreach (var video in previousSkin.Elements.OfType<RuntimeVideoElement>())
                        video.Player?.Stop();
                }

                CurrentSkinIndex = index;
                if (CurrentSkin is { } currentSkin)
                {
                    foreach (var video in currentSkin.Elements.OfType<RuntimeVideoElement>())
                    {
                        if (video.AutoPlay)
                            video.Player?.Play();
                    }
                }

                SnapshotDirty = true;
            }
        }

        public void Dispose()
        {
            foreach (var video in Skins.SelectMany(skin => skin.Elements).OfType<RuntimeVideoElement>())
                video.Player?.Dispose();
        }

        public static Sprite LoadFromBuildFolder(
            string spriteFolder,
            string name,
            string instanceName,
            int stageWidth = 640,
            int stageHeight = 450)
        {
            var sprite = new Sprite(0, 0)
            {
                Name = name,
                InstanceName = instanceName,
                StageWidth = stageWidth,
                StageHeight = stageHeight
            };

            string skinsPath = Path.Combine(spriteFolder, "Skins.xml");
            if (!File.Exists(skinsPath))
                return sprite;

            XDocument document = XDocument.Load(skinsPath);
            XElement? root = document.Root;
            if (root == null)
                throw new InvalidDataException($"Sprite skin file '{skinsPath}' has no root element.");

            foreach (XElement skinNode in root.Elements("Skin"))
            {
                var skin = new RuntimeSkin
                {
                    Name = (string?)skinNode.Attribute("name") ?? "Unnamed",
                    ScriptPath = (string?)skinNode.Attribute("script") ?? ""
                };

                foreach (XElement elementNode in skinNode.Elements())
                {
                    string assetPath = (string?)elementNode.Attribute("asset") ?? "";
                    RuntimeSkinElement? element = null;

                    if (elementNode.Name.LocalName == "Image")
                    {
                        string fullPath = Path.Combine(spriteFolder, assetPath);
                        if (!File.Exists(fullPath))
                            throw new FileNotFoundException($"Sprite image asset '{assetPath}' was not found.", fullPath);

                        object loaded = GraphicLoader.LoadCached(fullPath);
                        if (loaded is not Graphic graphic)
                            throw new InvalidDataException($"Sprite image asset '{fullPath}' did not load as a graphic.");

                        element = new RuntimeImageElement { Graphic = graphic };
                    }
                    else if (elementNode.Name.LocalName == "Video")
                    {
                        string fullPath = Path.Combine(spriteFolder, assetPath);
                        bool loop = (bool?)elementNode.Attribute("loop") ?? true;
                        bool autoPlay = (bool?)elementNode.Attribute("autoplay") ?? true;
                        element = new RuntimeVideoElement
                        {
                            Player = VideoPlayer.Load(fullPath, loop, autoPlay && sprite.Skins.Count == sprite.CurrentSkinIndex),
                            Loop = loop,
                            AutoPlay = autoPlay
                        };
                    }

                    if (element == null)
                        continue;

                    element.InstanceName = (string?)elementNode.Attribute("name") ?? "";
                    element.ZIndex = (int?)elementNode.Attribute("z") ?? 0;
                    element.x = (double?)elementNode.Attribute("x") ?? 0;
                    element.y = (double?)elementNode.Attribute("y") ?? 0;
                    element.Rotation = (double?)elementNode.Attribute("rotation") ?? 90;
                    element.ScaleX = (double?)elementNode.Attribute("scaleX") ?? 1;
                    element.ScaleY = (double?)elementNode.Attribute("scaleY") ?? 1;
                    skin.Elements.Add(element);
                }

                sprite.Skins.Add(skin);
            }

            return sprite;
        }


        // ---------------------------------------------------------
        // Snapshot Rendering
        // ---------------------------------------------------------

        // Drawing should be moved to each element, then the sprite puts it together.
        public void RenderSnapshot()
        {
            var skin = CurrentSkin;
            if (skin == null)
                return;

            var renderItems = new List<(RuntimeSkinElement Element, Graphic Graphic)>();
            foreach (var elem in skin.Elements.OrderBy(e => e.ZIndex))
            {
                if (elem is RuntimeImageElement img && img.Graphic != null)
                {
                    renderItems.Add((elem, img.Graphic));
                }
                else if (elem is RuntimeVideoElement vid)
                {
                    vid.Player?.WithCurrentFrame(frame => renderItems.Add((elem, frame)));
                }
            }

            double halfWidth = 0;
            double halfHeight = 0;
            foreach (var (elem, graphic) in renderItems)
            {
                double radians = (90.0 - elem.Rotation) * System.Math.PI / 180.0;
                double cos = System.Math.Abs(System.Math.Cos(radians));
                double sin = System.Math.Abs(System.Math.Sin(radians));
                double scaledWidth = graphic.Width * System.Math.Abs(elem.ScaleX * SkinElementBaseScale);
                double scaledHeight = graphic.Height * System.Math.Abs(elem.ScaleY * SkinElementBaseScale);
                double extentX = (scaledWidth * cos + scaledHeight * sin) / 2.0;
                double extentY = (scaledWidth * sin + scaledHeight * cos) / 2.0;

                halfWidth = System.Math.Max(halfWidth, System.Math.Abs(elem.x) + extentX);
                halfHeight = System.Math.Max(halfHeight, System.Math.Abs(elem.y) + extentY);
            }

            int w = System.Math.Max(1, (int)System.Math.Ceiling(halfWidth * 2));
            int h = System.Math.Max(1, (int)System.Math.Ceiling(halfHeight * 2));

            // Create a temporary render target
            var target = new RenderTarget2D(w, h);
            var renderer = new Renderer2D(target);

            // Clear transparent
            renderer.Clear(0x00000000);

            foreach (var (elem, graphic) in renderItems)
            {
                double finalX = elem.x + w / 2.0;
                double finalY = h / 2.0 - elem.y;

                renderer.DrawGraphic(
                    graphic,
                    (int)(finalX - graphic.Width / 2.0),
                    (int)(finalY - graphic.Height / 2.0),
                    (float)elem.Rotation,
                    (float)(elem.ScaleX * SkinElementBaseScale),
                    (float)(elem.ScaleY * SkinElementBaseScale)
                );
            }

            // Convert RenderTarget2D → Graphic
            SnapshotGraphic = new Graphic(w, h, target.Bitmap.CopyPixelsToArray());

            SnapshotDirty = false;
        }

        // ---------------------------------------------------------
        // DIPlay calls this to get the final rendered image
        // ---------------------------------------------------------
        public override object? DrawAs()
        {
            Log.QuickLog($"X: {x}, Y: {y}");
            return SnapshotGraphic;
        }
    }
}
