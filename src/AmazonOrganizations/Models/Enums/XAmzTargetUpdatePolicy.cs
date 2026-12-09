using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePolicy>))]
public sealed class XAmzTargetUpdatePolicy : OpenStringEnum<XAmzTargetUpdatePolicy>
{
    private XAmzTargetUpdatePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePolicy AwsOrganizationsV20161128UpdatePolicy = new(
        "AWSOrganizationsV20161128.UpdatePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128UpdatePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128UpdatePolicy => onAwsOrganizationsV20161128UpdatePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128UpdatePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128UpdatePolicy) onAwsOrganizationsV20161128UpdatePolicy();
        else otherwise(Value);
    }
}
