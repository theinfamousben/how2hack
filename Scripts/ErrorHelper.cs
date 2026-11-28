using System.Collections.Generic;
using Godot;

namespace How2Hack.Scripts;

public class ErrorHelper
{
    public readonly List<Error> errors = 
    [
        new("Command Check Failed", Errors.CommandCheckFailedUnknown),
        new("Command Check Failed: Blocked Keyword", Errors.CommandCheckFailedBlockedKeyword),
        new("Command Check Failed: Syntax Error", Errors.CommandCheckFailedSyntaxError)
    ];

    public void ThrowOnce(Error e, string caller = "[not set]", string messageOverride = null, bool display = false)
    {
        if (e.thrown) return;
        Throw(e, caller, messageOverride, display);
        GetError(e.errorEnum).thrown = true;
    }

    public void ThrowOnce(Errors errorEnum, string caller = "[not set]", string messageOverride = null, bool display = false) 
        => ThrowOnce(GetError(errorEnum), caller, messageOverride, display);

    public void Throw(Error e, string caller = "[not set]", string messageOverride = null, bool display = false)
    {
        string msg = e.msg;
        if (messageOverride != null)
            msg = messageOverride;
        GD.PrintErr($"{caller}: {msg}");
    }

    public void Throw(Errors errorEnum, string caller = "[not set]", string messageOverride = null, bool display = false) 
        => Throw(GetError(errorEnum), caller, messageOverride, display);

    public Error GetError(Errors e) => errors.Find(error => error.errorEnum == e);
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