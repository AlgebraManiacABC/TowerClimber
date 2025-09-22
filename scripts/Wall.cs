using Godot;
using System;

public partial class Wall : Node2D
{
    [Export]
    DirBool hollowDirs;
    [Export]
    DirBool spikedDirs;

    [Export]
    Path2D path = null;
}
