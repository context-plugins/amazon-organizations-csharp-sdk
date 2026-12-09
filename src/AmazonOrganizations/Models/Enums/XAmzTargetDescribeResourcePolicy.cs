using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeResourcePolicy>))]
public sealed class XAmzTargetDescribeResourcePolicy : OpenStringEnum<XAmzTargetDescribeResourcePolicy>
{
    private XAmzTargetDescribeResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeResourcePolicy AwsOrganizationsV20161128DescribeResourcePolicy = new(
        "AWSOrganizationsV20161128.DescribeResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeResourcePolicy => onAwsOrganizationsV20161128DescribeResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeResourcePolicy, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DescribeResourcePolicy) onAwsOrganizationsV20161128DescribeResourcePolicy();
        else otherwise(Value);
    }
}
