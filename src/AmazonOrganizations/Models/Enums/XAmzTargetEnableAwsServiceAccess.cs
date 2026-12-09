using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableAwsServiceAccess>))]
public sealed class XAmzTargetEnableAwsServiceAccess : OpenStringEnum<XAmzTargetEnableAwsServiceAccess>
{
    private XAmzTargetEnableAwsServiceAccess(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableAwsServiceAccess AwsOrganizationsV20161128EnableAwsServiceAccess = new(
        "AWSOrganizationsV20161128.EnableAWSServiceAccess");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128EnableAwsServiceAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128EnableAwsServiceAccess => onAwsOrganizationsV20161128EnableAwsServiceAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128EnableAwsServiceAccess, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128EnableAwsServiceAccess) onAwsOrganizationsV20161128EnableAwsServiceAccess();
        else otherwise(Value);
    }
}
