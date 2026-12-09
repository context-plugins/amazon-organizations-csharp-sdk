using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsResourcePolicyApi>))]
public sealed class XAmzTargetAwsOrganizationsResourcePolicyApi : OpenStringEnum<XAmzTargetAwsOrganizationsResourcePolicyApi>
{
    private XAmzTargetAwsOrganizationsResourcePolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsResourcePolicyApi AwsOrganizationsV20161128DeleteResourcePolicy = new(
        "AWSOrganizationsV20161128.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeleteResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DeleteResourcePolicy => onAwsOrganizationsV20161128DeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DeleteResourcePolicy) onAwsOrganizationsV20161128DeleteResourcePolicy();
        else otherwise(Value);
    }
}
