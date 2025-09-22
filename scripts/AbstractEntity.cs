using Godot;
using System;

public abstract partial class AbstractEntity: CharacterBody2D
{
    [Export]
    bool obeyGravity;
    [Export]
    bool canJump;
    [Export]
    double jumpStrength;

    [Export]
    DirBool canMoveInDir;

    [Export]
    bool obeysWallCollision;

    [Export]
    Vector2 maxVelocity;

    [Export]
    CollisionObject2D Collider;

    [Export]
    Vector2 TowerPosition;

    public override void _PhysicsProcess(double delta)
    {
    }
}
