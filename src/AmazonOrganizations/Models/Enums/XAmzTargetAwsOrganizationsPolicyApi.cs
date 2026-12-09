using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsPolicyApi>))]
public sealed class XAmzTargetAwsOrganizationsPolicyApi : OpenStringEnum<XAmzTargetAwsOrganizationsPolicyApi>
{
    private XAmzTargetAwsOrganizationsPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsPolicyApi AwsOrganizationsV20161128AttachPolicy = new(
        "AWSOrganizationsV20161128.AttachPolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128AttachPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128AttachPolicy => onAwsOrganizationsV20161128AttachPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128AttachPolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128AttachPolicy) onAwsOrganizationsV20161128AttachPolicy();
        else otherwise(Value);
    }
}
