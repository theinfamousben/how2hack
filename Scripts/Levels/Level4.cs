using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Godot;

namespace How2Hack.Scripts.Levels;

public partial class Level4 : Node2D
{
	private RichTextLabel label;
	private Button button;

	public override void _Ready()
	{
		label = GetNode<RichTextLabel>("RichTextLabel");
		button = GetNode<Button>("Button");
		
		RunScriptedScene();
	}

	[SuppressMessage("ReSharper", "AsyncVoidMethod")]
	private async void RunScriptedScene()
	{
		button.Text = "Quit";
		await TextCycle("(this is just a tech demo for the game I'm going to turn this into) \n More levels coming soon!");
		
		// await TextCycle("...");
		// await TextCycle("Gotcha! Of course it's not that easy!");
		// await TextCycle("You know, you're really getting on my nerves..");
		// await TextCycle("How about...");
		// await TextCycle("We raise the stakes a little!");
		// await TextCycle("You wanted a game, didn't you? ;P");
		// await TextCycle("Since you've been enjoying hacking my beautiful code, how about you do exactly that!");
		// await TextCycle("Except... If you fail, you have to start over from the beginning :3");
		// await TextCycle("Maybe then you'll finally leave me in peace...");

		// GetTree().ChangeSceneToFile("");
		GetTree().Quit();
	}

	private async Task TextCycle(string text)
	{
		label.Text = text;
		await WaitForButton();
	}
	
	private async Task WaitForButton() 
		=> await ToSignal(button, BaseButton.SignalName.Pressed);
}
