using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level3Win : Control
{
	public void OnTryAgain() => GetTree().ChangeSceneToFile("");
}
