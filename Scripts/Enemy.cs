using Godot;
using How2Hack.Scripts.Levels;

namespace How2Hack.Scripts;

public partial class Enemy : CharacterBody2D
{
	public float DetectionRange { get; set; } = 600.0f;
	public float AttackRange { get; set; } = 40.0f;
	public float MoveSpeed { get; set; } = 150.0f;
	public float AttackCooldown { get; set; } = 2.0f;

	public bool HasTarget { get; private set; }

	private double attackTimer;
	private Level3 controller;
	private ScriptManager scriptManager;

	public override void _Ready()
	{
		scriptManager = GetNode<ScriptManager>("/root/ScriptManager");
		controller = GetNode<Level3>("/root/Level3");
		AddToGroup("Enemy");
		scriptManager.RegisterRule("enemy");
	}

	public override void _PhysicsProcess(double delta)
	{
		var physicsDelta = (float)delta;
		Velocity += GetGravity() * physicsDelta;
		attackTimer = Mathf.Max(0.0f, (float)(attackTimer - delta));
		ScoutPlayer();

		if (HasTarget)
		{
			TargetPlayer();
		}
		else
		{
			Velocity = new Vector2(Mathf.MoveToward(Velocity.X, 0.0f, MoveSpeed * physicsDelta), Velocity.Y);
		}

		if (HasTarget &&
			GlobalPosition.DistanceTo(controller.Player.GlobalPosition) <= AttackRange &&
			attackTimer <= 0.0)
		{
			Attack();
			attackTimer = Mathf.Max(0.01f, AttackCooldown);
		}

		MoveAndSlide();

		if (Position.Y > 5000)
		{
			GetTree().ChangeSceneToFile("res://Scenes/Levels/Level3Win.tscn");
		}
	}

	private void ScoutPlayer()
	{
		HasTarget = GlobalPosition.DistanceTo(controller.Player.GlobalPosition) <=
					Mathf.Max(0.0f, DetectionRange);
	}

	private void TargetPlayer()
	{
		if (!HasTarget) return;
		
		var playerPosition = controller.Player.GlobalPosition;
		if (GlobalPosition.DistanceTo(playerPosition) > AttackRange)
		{
			Velocity = new Vector2(
				Mathf.MoveToward(
					Velocity.X,
					Mathf.Sign(playerPosition.X - GlobalPosition.X) * Mathf.Max(0.0f, MoveSpeed),
					Mathf.Max(0.0f, MoveSpeed) * (float)GetPhysicsProcessDeltaTime()),
				Velocity.Y);
		}
		else
		{
			Velocity = new Vector2(0.0f, Velocity.Y);
		}
	}

	private void Attack()
	{
		if ((bool)scriptManager.CallRule("enemy", "damage", [true], false))
			controller.Die();
	}
}
