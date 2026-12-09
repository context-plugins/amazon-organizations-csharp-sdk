using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The status of the account in the organization. The Status parameter in the Account object will be retired on September 9, 2026. Although both the account State and account Status parameters are currently available in the Organizations APIs (DescribeAccount, ListAccounts, ListAccountsForParent), we recommend that you update your scripts or other code to use the State parameter instead of Status before September 9, 2026.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Active = new("ACTIVE");

    public static readonly Status Suspended = new("SUSPENDED");

    public static readonly Status PendingClosure = new("PENDING_CLOSURE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSuspended,
        Func<TResult> onPendingClosure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Suspended => onSuspended(),
            _ when this == PendingClosure => onPendingClosure(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onSuspended, Action onPendingClosure, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Suspended) onSuspended();
        else if (this == PendingClosure) onPendingClosure();
        else otherwise(Value);
    }
}
