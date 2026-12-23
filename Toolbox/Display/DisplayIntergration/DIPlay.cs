/*
    Toolbox/Display/DisplayIntergration/DIPlay.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Toolbox.Display.Sprites;
using Toolbox.Graphics;
using Toolbox.Logging;

namespace Toolbox.Display.DisplayIntegration;

// DIPlay or Diplay. You know, like Dip-lay, like "Display" with out the 's'. (Inspired by a typo while learning CSS)
public class DIPlay
{
	private readonly static List<PenPoint> penPath = new(); // For a pen tool, not like in a paint editor, but like in Scratch.

	public void AddPenPoint(PenPoint p)
	{
		penPath.Add(p);
	}

	public void RemoveLastPenPoint()
	{
		penPath.RemoveAt(penPath.Count - 1);
	}

	public void ClearPen()
	{
		penPath.Clear();
	}

	public GfxPane gfxPane;

	public Point StageSize;

	public List<DIItem> items = new();

	private List<DrawCommand> batch = new();

	private int _t = 0;

	public DIPlay(int width, int height, int stageWidth, int stageHeight)
	{
		gfxPane = new GfxPane(width, height);
		StageSize = new Point(stageWidth, stageHeight);
	}

	public void SetStageSize(int width, int height)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException(nameof(width), "Stage dimensions must be positive.");

		StageSize = new Point(width, height);
		gfxPane = new GfxPane(width, height);

		foreach (var item in items)
		{
			item.StageWidth = width;
			item.StageHeight = height;
			if (item is Sprite sprite)
				sprite.SnapshotDirty = true;
		}
	}

	public void Tick(Action<Bitmap> onFrame)
	{
		batch.Clear();

		var pane = gfxPane;

		/**/
		foreach (DIItem item in items)
		{
			if (!item.IsVisible)
				continue;

			double ix = item.x + StageSize.X / 2;
			double iy = StageSize.Y / 2.0 - item.y;


			// Snapshot-based sprites
			if (item is Sprite sprite)
			{
				if (sprite.HasPlayingVideo)
					sprite.SnapshotDirty = true;

				if (sprite.SnapshotDirty)
				{
					sprite.StageWidth = StageSize.X;
					sprite.StageHeight = StageSize.Y;
					sprite.RenderSnapshot();
				}

				var g = sprite.SnapshotGraphic;
				if (g == null)
					continue;

				if (IsCulled(
					g,
					ix,
					iy,
					sprite.ScaleX,
					sprite.ScaleY,
					sprite.Rotation))
				{
					continue;
				}

				double drawX = ix - (g.Width * sprite.ScaleX) / 2.0;
				double drawY = iy - (g.Height * sprite.ScaleY) / 2.0;

				batch.Add(new DrawCommand(
					g,
					drawX,
					drawY,
					sprite.Rotation,
					sprite.ScaleX,
					sprite.ScaleY,
					sprite.Z
				));

				continue;
			}

			// Other DIItems that return a Graphic directly
			var graphic = item.DrawAs() as Graphic;
			if (graphic != null)
			{
				if (IsCulled(
						graphic,
						ix,
						iy,
						item.ScaleX,
						item.ScaleY,
						item.Rotation))
				{
					continue;
				}

				double drawX = ix - (graphic.Width * item.ScaleX) / 2.0;
				double drawY = iy - (graphic.Height * item.ScaleY) / 2.0;

				batch.Add(new DrawCommand(
					graphic,
					drawX,
					drawY,
					item.Rotation,
					item.ScaleX,
					item.ScaleY,
					item.Z
				));
			}
		}
		/**/

		batch.Sort((a, b) => a.Z.CompareTo(b.Z));

		pane.Renderer.Clear(0xFFFFFFFF); // White

		// Draw pen first
		if (penPath.Count >= 2)
		{

			for (int i = 0; i < penPath.Count - 1; i++)
			{
				foreach (var p in GetPointsOnLine(penPath[i], penPath[i + 1]))
				{
					Log.QuickLog(p.X, p.Y);
					pane.Renderer.DrawPixel(
						p.X + StageSize.X / 2,
						StageSize.Y / 2 - p.Y,
						p.Color);
				}
			}
		}

		// Draw items next
		pane.Renderer.DrawBatch(batch);

		var bitmap = pane.Present();

		onFrame(bitmap);

		_t++;
	}

	public static IEnumerable<PenPoint> GetPointsOnLine(PenPoint p1, PenPoint p2)
	{
		int x = p1.X;
		int y = p1.Y;

		int dx = System.Math.Abs(p2.X - p1.X);
		int dy = System.Math.Abs(p2.Y - p1.Y);

		int sx = x < p2.X ? 1 : -1;
		int sy = y < p2.Y ? 1 : -1;

		int err = dx - dy;

		while (true)
		{
			yield return new PenPoint(x, y, p1.Color);

			if (x == p2.X && y == p2.Y)
				break;

			int e2 = 2 * err;

			if (e2 > -dy)
			{
				err -= dy;
				x += sx;
			}

			if (e2 < dx)
			{
				err += dx;
				y += sy;
			}
		}
	}

	private bool IsCulled(
	Graphic g,
	double x,
	double y,
	double scaleX,
	double scaleY,
	double rotationDegrees)
	{
		double w = g.Width * scaleX;
		double h = g.Height * scaleY;

		double radians = rotationDegrees * System.Math.PI / 180.0;
		double cos = System.Math.Abs(System.Math.Cos(radians));
		double sin = System.Math.Abs(System.Math.Sin(radians));

		// Rotated AABB dimensions
		double aabbW = w * cos + h * sin;
		double aabbH = w * sin + h * cos;

		double halfW = aabbW * 0.5;
		double halfH = aabbH * 0.5;

		double left = x - halfW;
		double right = x + halfW;
		double top = y - halfH;
		double bottom = y + halfH;

		return right < 0 ||
			   left > StageSize.X ||
			   bottom < 0 ||
			   top > StageSize.Y;
	}
	// Creates a Bitmap from the current graphics pane buffer.
	private Bitmap CreateBitmapFromPane()
	{
		return new Bitmap(
			PixelFormat.Bgra8888,
			AlphaFormat.Premul,
			gfxPane.BufferPtr,
			new Avalonia.PixelSize(gfxPane.Width, gfxPane.Height),
			new Avalonia.Vector(96, 96),
			gfxPane.Stride
		);
	}
}

public class PenPoint
{
	public int X;
	public int Y;
	public uint Color = 0x00000;

	public PenPoint(int X, int Y, uint Color)
	{
		this.X = X;
		this.Y = Y;
		this.Color = Color;
	}
}