using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsDelegatedAdministratorApi>))]
public sealed class XAmzTargetAwsOrganizationsDelegatedAdministratorApi : OpenStringEnum<XAmzTargetAwsOrganizationsDelegatedAdministratorApi>
{
    private XAmzTargetAwsOrganizationsDelegatedAdministratorApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsDelegatedAdministratorApi AwsOrganizationsV20161128DeregisterDelegatedAdministrator = new(
        "AWSOrganizationsV20161128.DeregisterDelegatedAdministrator");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeregisterDelegatedAdministrator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DeregisterDelegatedAdministrator => onAwsOrganizationsV20161128DeregisterDelegatedAdministrator(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeregisterDelegatedAdministrator, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DeregisterDelegatedAdministrator) onAwsOrganizationsV20161128DeregisterDelegatedAdministrator();
        else otherwise(Value);
    }
}
