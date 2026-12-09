using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Status for the transfer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOrganizationsOperationsApi>))]
public sealed class StatusAwsOrganizationsOperationsApi : OpenStringEnum<StatusAwsOrganizationsOperationsApi>
{
    private StatusAwsOrganizationsOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOrganizationsOperationsApi Requested = new("REQUESTED");

    public static readonly StatusAwsOrganizationsOperationsApi Declined = new("DECLINED");

    public static readonly StatusAwsOrganizationsOperationsApi Canceled = new("CANCELED");

    public static readonly StatusAwsOrganizationsOperationsApi Expired = new("EXPIRED");

    public static readonly StatusAwsOrganizationsOperationsApi Accepted = new("ACCEPTED");

    public static readonly StatusAwsOrganizationsOperationsApi Withdrawn = new("WITHDRAWN");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onDeclined,
        Func<TResult> onCanceled,
        Func<TResult> onExpired,
        Func<TResult> onAccepted,
        Func<TResult> onWithdrawn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Declined => onDeclined(),
            _ when this == Canceled => onCanceled(),
            _ when this == Expired => onExpired(),
            _ when this == Accepted => onAccepted(),
            _ when this == Withdrawn => onWithdrawn(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onDeclined,
        Action onCanceled,
        Action onExpired,
        Action onAccepted,
        Action onWithdrawn,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Declined) onDeclined();
        else if (this == Canceled) onCanceled();
        else if (this == Expired) onExpired();
        else if (this == Accepted) onAccepted();
        else if (this == Withdrawn) onWithdrawn();
        else otherwise(Value);
    }
}
