using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsAwsServiceAccessApi>))]
public sealed class XAmzTargetAwsOrganizationsAwsServiceAccessApi : OpenStringEnum<XAmzTargetAwsOrganizationsAwsServiceAccessApi>
{
    private XAmzTargetAwsOrganizationsAwsServiceAccessApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsAwsServiceAccessApi AwsOrganizationsV20161128DisableAwsServiceAccess = new(
        "AWSOrganizationsV20161128.DisableAWSServiceAccess");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DisableAwsServiceAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DisableAwsServiceAccess => onAwsOrganizationsV20161128DisableAwsServiceAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DisableAwsServiceAccess, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DisableAwsServiceAccess) onAwsOrganizationsV20161128DisableAwsServiceAccess();
        else otherwise(Value);
    }
}
