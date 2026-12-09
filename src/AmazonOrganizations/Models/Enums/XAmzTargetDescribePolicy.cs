using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePolicy>))]
public sealed class XAmzTargetDescribePolicy : OpenStringEnum<XAmzTargetDescribePolicy>
{
    private XAmzTargetDescribePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePolicy AwsOrganizationsV20161128DescribePolicy = new(
        "AWSOrganizationsV20161128.DescribePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DescribePolicy => onAwsOrganizationsV20161128DescribePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DescribePolicy) onAwsOrganizationsV20161128DescribePolicy();
        else otherwise(Value);
    }
}
