using System.Collections.Generic;
using Godot;

namespace How2Hack.Scripts;

public class ErrorHelper
{
    private const string PlaceholderCaller = "[not set]";
    
    public readonly List<Error> Errors = 
    [
        new("Command Check Failed", Scripts.Errors.CommandCheckFailedUnknown),
        new("Command Check Failed: Blocked Keyword", Scripts.Errors.CommandCheckFailedBlockedKeyword),
        new("Command Check Failed: Syntax Error", Scripts.Errors.CommandCheckFailedSyntaxError)
    ];
    
    public void ThrowOnce(Error e, string caller = PlaceholderCaller, string messageOverride = null, bool display = false)
    {
        if (e.thrown) return;
        Throw(e, caller, messageOverride, display);
        GetError(e.errorEnum).thrown = true;
    }

    public void ThrowOnce(Errors errorEnum, string caller = PlaceholderCaller, string messageOverride = null, bool display = false) 
        => ThrowOnce(GetError(errorEnum), caller, messageOverride, display);

    public void Throw(Error e, string caller = PlaceholderCaller, string messageOverride = null, bool display = false)
    {
        string msg = e.msg;
        if (messageOverride != null)
            msg = messageOverride;
        GD.PrintErr($"{caller}: {msg}");
    }

    public void Throw(Errors errorEnum, string caller = PlaceholderCaller, string messageOverride = null, bool display = false) 
        => Throw(GetError(errorEnum), caller, messageOverride, display);

    public Error GetError(Errors e) => Errors.Find(error => error.errorEnum == e);
}

public class Error
{
    public Error(string msg, Errors errorEnum, bool thrown = false)
    {
        this.msg = msg;
        this.errorEnum = errorEnum;
        this.thrown = thrown;
    }

    public readonly Errors errorEnum;
    public readonly string msg;
    public bool thrown = false;
}
public enum Errors
{
    CommandCheckFailedUnknown,
    CommandCheckFailedBlockedKeyword,
    CommandCheckFailedSyntaxError,
}