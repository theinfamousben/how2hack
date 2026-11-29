using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level3Lose : Control
{
	private void OnTryAgain() => GetTree().ChangeSceneToFile("res://Scenes/Levels/Level3.tscn");
}
