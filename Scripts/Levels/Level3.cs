using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level3 : Node2D
{
	public Level3Player Player;
	
	public override void _Ready()
	{
		Player = GetNode<Level3Player>("Player");
		GD.Print(Player.GlobalPosition);
	}

	public void Die()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Levels/Level3Lose.tscn");
	}
}
