using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Current state for the handshake. REQUESTED: Handshake awaiting a response from the recipient. OPEN: Handshake sent to multiple recipients and all recipients have responded. The sender can now complete the handshake action. CANCELED: Handshake canceled by the sender. ACCEPTED: Handshake accepted by the recipient. DECLINED: Handshake declined by the recipient. EXPIRED: Handshake has expired.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAwsOrganizationsHandshakeApi>))]
public sealed class StateAwsOrganizationsHandshakeApi : OpenStringEnum<StateAwsOrganizationsHandshakeApi>
{
    private StateAwsOrganizationsHandshakeApi(string value) : base(value)
    {
    }

    public static readonly StateAwsOrganizationsHandshakeApi Requested = new("REQUESTED");

    public static readonly StateAwsOrganizationsHandshakeApi Open = new("OPEN");

    public static readonly StateAwsOrganizationsHandshakeApi Canceled = new("CANCELED");

    public static readonly StateAwsOrganizationsHandshakeApi Accepted = new("ACCEPTED");

    public static readonly StateAwsOrganizationsHandshakeApi Declined = new("DECLINED");

    public static readonly StateAwsOrganizationsHandshakeApi Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onOpen,
        Func<TResult> onCanceled,
        Func<TResult> onAccepted,
        Func<TResult> onDeclined,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Open => onOpen(),
            _ when this == Canceled => onCanceled(),
            _ when this == Accepted => onAccepted(),
            _ when this == Declined => onDeclined(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onOpen,
        Action onCanceled,
        Action onAccepted,
        Action onDeclined,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Open) onOpen();
        else if (this == Canceled) onCanceled();
        else if (this == Accepted) onAccepted();
        else if (this == Declined) onDeclined();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
