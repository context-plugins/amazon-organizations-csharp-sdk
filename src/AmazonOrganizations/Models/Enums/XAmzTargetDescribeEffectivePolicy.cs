using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEffectivePolicy>))]
public sealed class XAmzTargetDescribeEffectivePolicy : OpenStringEnum<XAmzTargetDescribeEffectivePolicy>
{
    private XAmzTargetDescribeEffectivePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEffectivePolicy AwsOrganizationsV20161128DescribeEffectivePolicy = new(
        "AWSOrganizationsV20161128.DescribeEffectivePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeEffectivePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeEffectivePolicy => onAwsOrganizationsV20161128DescribeEffectivePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeEffectivePolicy, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DescribeEffectivePolicy) onAwsOrganizationsV20161128DescribeEffectivePolicy();
        else otherwise(Value);
    }
}
