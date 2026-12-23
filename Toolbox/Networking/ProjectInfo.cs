/*
    Toolbox/Networking/ProjectInfo.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/Toolbox.
*/

#pragma warning disable

namespace Toolbox.Networking;
public class ProjectInfo
{
    public string id { get; set; }
    public string title { get; set; }
    public override string ToString()
    {
        return $"{title}          ||          project id:{id}";
    }
}
