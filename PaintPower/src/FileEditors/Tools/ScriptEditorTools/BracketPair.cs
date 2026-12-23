/*
    PaintPower/src/FileEditors/Tools/ScriptEditorTools/BracketPair.cs
    Copyright (c) 2026 CocoInk Software.

    The xPaint Project, PaintPower Engine/PaintPower.
*/

namespace PaintPower.FileEditors.Tools.ScriptEditorTools;

public class BracketPair
{
    public int OpenOffset;
    public int CloseOffset;
    public int Depth;
}