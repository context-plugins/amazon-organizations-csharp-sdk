using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The status of the delegated administrator's account in the organization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOrganizationsDelegatedAdministratorApi>))]
public sealed class StatusAwsOrganizationsDelegatedAdministratorApi : OpenStringEnum<StatusAwsOrganizationsDelegatedAdministratorApi>
{
    private StatusAwsOrganizationsDelegatedAdministratorApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOrganizationsDelegatedAdministratorApi Active = new("ACTIVE");

    public static readonly StatusAwsOrganizationsDelegatedAdministratorApi Suspended = new("SUSPENDED");

    public static readonly StatusAwsOrganizationsDelegatedAdministratorApi PendingClosure = new("PENDING_CLOSURE");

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
