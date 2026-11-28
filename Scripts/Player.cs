using Godot;
using How2Hack.Scripts.Levels;

namespace How2Hack.Scripts;

public partial class Player : CharacterBody2D
{
	private ScriptManager _scriptManager;
	private Area2D _nextLevelTrigger;
	private Level2 _controller;

	public override void _Ready()
	{
		_scriptManager = GetNode<ScriptManager>("/root/ScriptManager");
		_nextLevelTrigger = GetNode<Area2D>("../NextLevelTrigger");
		_controller = GetNode<Level2>("../");
		
		
		_scriptManager.RegisterRule("player");
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add Gravity
		velocity += (Vector2)_scriptManager
			.CallRule("player", "set_gravity", [(float)delta, this], 0);

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = (float)_scriptManager.CallRule("player", "get_jump_vel", [], 0);
		}

		var speed = (float)_scriptManager.CallRule("player", "get_speed", [], 0);
		
		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = 
			Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, speed);
		}

		Velocity = velocity;
		MoveAndSlide();

		if (Position.Y > 3000) Position = Vector2.Zero;
		
		if (IsCollisionShapeInsideArea(_nextLevelTrigger, this))
			_controller.NextLevel();
		
	}

	bool IsCollisionShapeInsideArea(Area2D area, Node2D target)
	{
		var overlapping = area.GetOverlappingBodies();
		return overlapping.Contains(target);
	}

}
