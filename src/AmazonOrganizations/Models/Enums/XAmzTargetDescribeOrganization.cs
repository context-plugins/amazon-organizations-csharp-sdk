using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeOrganization>))]
public sealed class XAmzTargetDescribeOrganization : OpenStringEnum<XAmzTargetDescribeOrganization>
{
    private XAmzTargetDescribeOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeOrganization AwsOrganizationsV20161128DescribeOrganization = new(
        "AWSOrganizationsV20161128.DescribeOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeOrganization => onAwsOrganizationsV20161128DescribeOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeOrganization, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DescribeOrganization) onAwsOrganizationsV20161128DescribeOrganization();
        else otherwise(Value);
    }
}
