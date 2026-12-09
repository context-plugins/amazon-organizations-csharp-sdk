using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterDelegatedAdministrator>))]
public sealed class XAmzTargetRegisterDelegatedAdministrator : OpenStringEnum<XAmzTargetRegisterDelegatedAdministrator>
{
    private XAmzTargetRegisterDelegatedAdministrator(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterDelegatedAdministrator AwsOrganizationsV20161128RegisterDelegatedAdministrator = new(
        "AWSOrganizationsV20161128.RegisterDelegatedAdministrator");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128RegisterDelegatedAdministrator,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128RegisterDelegatedAdministrator => onAwsOrganizationsV20161128RegisterDelegatedAdministrator(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128RegisterDelegatedAdministrator, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128RegisterDelegatedAdministrator) onAwsOrganizationsV20161128RegisterDelegatedAdministrator();
        else otherwise(Value);
    }
}
