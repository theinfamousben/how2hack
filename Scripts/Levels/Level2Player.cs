using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level2Player : Player
{
	private Area2D nextLevelTrigger;
	private Level2 controller;

	public override void _Ready()
	{
		base._Ready();
		
		nextLevelTrigger = GetNode<Area2D>("../NextLevelTrigger");
		controller = GetNode<Level2>("../");
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		
		if (IsCollisionShapeInsideArea(nextLevelTrigger, this))
			controller.NextLevel();
		
	}
}
