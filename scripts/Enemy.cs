using Godot;
using System;

public partial class Enemy : AbstractEntity
{
    [Export]
    DirBool weakSides;
    [Export]
    DirBool strongSides;

    [Export]
    MovementType movesHow;
    [Export]
    Path2D path;
}
