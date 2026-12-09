using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The status of the asynchronous request to create an Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCreateAccountStatus>))]
public sealed class StateCreateAccountStatus : OpenStringEnum<StateCreateAccountStatus>
{
    private StateCreateAccountStatus(string value) : base(value)
    {
    }

    public static readonly StateCreateAccountStatus InProgress = new("IN_PROGRESS");

    public static readonly StateCreateAccountStatus Succeeded = new("SUCCEEDED");

    public static readonly StateCreateAccountStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
