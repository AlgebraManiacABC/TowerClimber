using Godot;
using System;

public partial class Climber : Area2D
{
	[Export]
	// The height in pixels the climber can jump
	public int JumpHeight { get; set; } = 100;
	
	[Export]
	// The distance in pixels the climber can move horizontally each second
	public int HorizontalSpeed { get; set; } = 100;
	
	// Size of the game window
	public Vector2 ScreenSize;
	// Shape of the climber
	public Shape2D ClimberShape;
	
	// The player's current velocity
	private Vector2 _velocity;
	
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		ClimberShape = GetNode<CollisionShape2D>("ClimberHitbox").Shape;
		_velocity = Vector2.Zero;
	}
	
	public override void _Process(double delta)
	{
		_ProcessInputs(delta);
		_UpdateClimberVelocity();
		_MoveClimber(delta);
	}
	
	private void _ProcessInputs(double delta)
	{
		if(Input.IsActionPressed("move_right"))
		{
			_velocity.X++;
		}
		if(Input.IsActionPressed("move_left"))
		{
			_velocity.X--;
		}
		if(Input.IsActionPressed("jump"))
		{
			_velocity.Y--;
		}
	}
	
	private void _UpdateClimberVelocity()
	{
		var animatedSprite2D = GetNode<AnimatedSprite2D>("ClimberAnimatedSprite");
		
		if (_velocity.Length() > 0)
		{
			animatedSprite2D.Play();
		}
		else
		{
			animatedSprite2D.Stop();
		}

		// Apply Gravity if not on ground
		// No ground yet, so just jump
	}
	
	private void _MoveClimber(double delta)
	{
		Vector2 climberSize = new Vector2(ClimberShape.GetRect().Size.X, ClimberShape.GetRect().Size.Y);
		Position += _velocity * (float)delta;
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, climberSize.X / 2.0f, ScreenSize.X - (climberSize.X / 2.0f)),
			y: Mathf.Clamp(Position.Y, climberSize.Y / 2.0f, ScreenSize.Y - (climberSize.Y / 2.0f))
		);
	}

	[Signal]
	public delegate void HitEventHandler();

	private void OnBodyEntered(Node2D body)
	{
		Hide();
		EmitSignal(SignalName.Hit);
	}
}
