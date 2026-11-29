using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level2 : Node2D
{
	public void NextLevel()
	{
		GetNode<ScriptManager>("/root/ScriptManager").ResetRule("player");
		GetTree().ChangeSceneToFile("res://Scenes/Levels/Level3.tscn");
	}
}
