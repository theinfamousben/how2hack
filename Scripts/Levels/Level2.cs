using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level2 : Node2D
{
	public void NextLevel()
	{
		GetTree().ChangeSceneToFile($"res://Scenes/Levels/Level3.tscn");
	}
}
