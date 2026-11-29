using System;
using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level5 : Node2D
{
	private ProgressBar progressBar;
	
	public double Timer = 64;

	public override void _Ready()
	{
		progressBar = GetNode<ProgressBar>("ProgressBar");
	}

	public override void _Process(double delta)
	{
		Timer -= delta;

		progressBar.Value = Mathf.Clamp(Timer, 0, 60);
		
		if (Timer <= 0)
		{
			// TODO: Implement
		}
	}
}