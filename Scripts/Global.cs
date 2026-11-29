using Godot;

namespace How2Hack.Scripts;

public partial class Global : Node
{
	private AudioStreamPlayer2D song;

	public override void _Ready()
	{
		song = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
		
		song.Play();
	}

	private void OnFinished() => song.Play();
}
