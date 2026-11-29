using System.Collections.Generic;
using Godot;

namespace How2Hack.Scripts;

public partial class ScriptManager : Node
{
	private static ErrorHelper E { get; } = new();
	
	[Signal]
	public delegate void ScriptReloadedEventHandler(string scriptName, bool success, string message);

	private static readonly string[] BannedTokens =
	[
		"OS", "FileAccess", "DirAccess", "ProjectSettings",
		"Engine", "ClassDB", "load(", "preload(", "while "
	];

	private string scriptsDir;
	private readonly Dictionary<string, GodotObject> instances = new();
	private readonly Dictionary<string, ulong> mtimes = new();
	private double pollTimer;
	private static readonly bool IsEditor = OS.HasFeature("editor");

	public override void _Ready()
	{
		var baseDir = IsEditor
			? ProjectSettings.GlobalizePath("res://")
			: OS.GetExecutablePath().GetBaseDir();

		scriptsDir = baseDir.PathJoin
		(IsEditor
			? "exposed_scripts"
			: "scripts"
		);
		DirAccess.MakeDirRecursiveAbsolute(scriptsDir);
	}

	public void RegisterRule(string scriptName)
	{
		instances.TryAdd(scriptName, null);
		
		string target = scriptsDir.PathJoin($"{scriptName}.gd");
		if (!FileAccess.FileExists(target))
			ResetRule(scriptName);
		else
			ReloadFromDisk(scriptName, target);
	}
	
	public void ResetRule(string scriptName)
	{
		string template = $"res://default_scripts/{scriptName}.gd.txt";
		string target = scriptsDir.PathJoin($"{scriptName}.gd");

		if (!FileAccess.FileExists(template))
		{
			GD.PushError($"Template not found: {template}");
			return;
		}

		string defaultCode = FileAccess.GetFileAsString(template);

		using (var file = FileAccess.Open(target, FileAccess.ModeFlags.Write))
		{
			file.StoreString(defaultCode);
		} // Flushes and closes the file on disk here

		ReloadFromDisk(scriptName, target);
	}

	public Variant CallRule(string scriptName, string method, Godot.Collections.Array args = null, Variant fallback = default)
	{
		if (instances.TryGetValue(scriptName, out GodotObject inst) && inst != null && inst.HasMethod(method))
		{
			return inst.Callv(method, args ?? new Godot.Collections.Array());
		}

		return fallback;
	}

	public override void _Process(double delta)
	{
		pollTimer += delta;
		if (pollTimer < 0.5)
			return;
		pollTimer = 0.0;

		foreach (string scriptName in instances.Keys)
		{
			string path = scriptsDir.PathJoin($"{scriptName}.gd");
			ulong mtime = FileAccess.GetModifiedTime(path);
			if (!mtimes.TryGetValue(scriptName, out ulong lastMtime) || mtime != lastMtime)
			{
				ReloadFromDisk(scriptName, path);
			}
		}
	}

	private void ReloadFromDisk(string scriptName, string path)
	{
		mtimes[scriptName] = FileAccess.GetModifiedTime(path);
		string code = FileAccess.GetFileAsString(path);

		foreach (string token in BannedTokens)
		{
			if (code.Contains(token))
			{
				EmitSignal(SignalName.ScriptReloaded, scriptName, false, $"Blocked keyword: {token}");
				E.ThrowOnce(Errors.CommandCheckFailedBlockedKeyword, this.ToString());
				return;
			}
		}

		var dyn = new GDScript();
		dyn.SourceCode = code;

		if (dyn.Reload() != Godot.Error.Ok)
		{
			EmitSignal(SignalName.ScriptReloaded, scriptName, false, $"Syntax error in {scriptName}.gd");
			E.ThrowOnce(Errors.CommandCheckFailedSyntaxError, this.ToString());
			return;
		}

		instances[scriptName] = dyn.New().AsGodotObject();
		EmitSignal(SignalName.ScriptReloaded, scriptName, true, $"Reloaded {scriptName}.gd");
	}
}
