using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level2Player : Player
{
	private Area2D _nextLevelTrigger;
	private Level2 _controller;

	public override void _Ready()
	{
		base._Ready();
		
		_nextLevelTrigger = GetNode<Area2D>("../NextLevelTrigger");
		_controller = GetNode<Level2>("../");
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		
		if (IsCollisionShapeInsideArea(_nextLevelTrigger, this))
			_controller.NextLevel();
		
	}
}
