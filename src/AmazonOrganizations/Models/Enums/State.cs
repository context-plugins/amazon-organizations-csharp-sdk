using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Each state represents a specific phase in the account lifecycle. Use this information to manage account access, automate workflows, or trigger actions based on account state changes. For more information about account states and their implications, see Monitor the state of your Amazon Web Services accounts in the Organizations User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State PendingActivation = new("PENDING_ACTIVATION");

    public static readonly State Active = new("ACTIVE");

    public static readonly State Suspended = new("SUSPENDED");

    public static readonly State PendingClosure = new("PENDING_CLOSURE");

    public static readonly State Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onPendingActivation,
        Func<TResult> onActive,
        Func<TResult> onSuspended,
        Func<TResult> onPendingClosure,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingActivation => onPendingActivation(),
            _ when this == Active => onActive(),
            _ when this == Suspended => onSuspended(),
            _ when this == PendingClosure => onPendingClosure(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingActivation,
        Action onActive,
        Action onSuspended,
        Action onPendingClosure,
        Action onClosed,
        Action<string> otherwise)
    {
        if (this == PendingActivation) onPendingActivation();
        else if (this == Active) onActive();
        else if (this == Suspended) onSuspended();
        else if (this == PendingClosure) onPendingClosure();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
