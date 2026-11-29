using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level3Win : Control
{
	private void OnTryAgain() => GetTree().ChangeSceneToFile("res://Scenes/Levels/Level4.tscn");
}
