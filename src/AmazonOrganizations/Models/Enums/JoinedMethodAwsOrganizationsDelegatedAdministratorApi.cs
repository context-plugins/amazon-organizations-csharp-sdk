using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The method by which the delegated administrator's account joined the organization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JoinedMethodAwsOrganizationsDelegatedAdministratorApi>))]
public sealed class JoinedMethodAwsOrganizationsDelegatedAdministratorApi : OpenStringEnum<JoinedMethodAwsOrganizationsDelegatedAdministratorApi>
{
    private JoinedMethodAwsOrganizationsDelegatedAdministratorApi(string value) : base(value)
    {
    }

    public static readonly JoinedMethodAwsOrganizationsDelegatedAdministratorApi Invited = new("INVITED");

    public static readonly JoinedMethodAwsOrganizationsDelegatedAdministratorApi Created = new("CREATED");

    public TResult Match<TResult>(Func<TResult> onInvited, Func<TResult> onCreated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Invited => onInvited(),
            _ when this == Created => onCreated(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvited, Action onCreated, Action<string> otherwise)
    {
        if (this == Invited) onInvited();
        else if (this == Created) onCreated();
        else otherwise(Value);
    }
}
