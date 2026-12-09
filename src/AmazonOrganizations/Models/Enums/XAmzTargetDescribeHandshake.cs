using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHandshake>))]
public sealed class XAmzTargetDescribeHandshake : OpenStringEnum<XAmzTargetDescribeHandshake>
{
    private XAmzTargetDescribeHandshake(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHandshake AwsOrganizationsV20161128DescribeHandshake = new(
        "AWSOrganizationsV20161128.DescribeHandshake");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeHandshake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DescribeHandshake => onAwsOrganizationsV20161128DescribeHandshake(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeHandshake, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DescribeHandshake) onAwsOrganizationsV20161128DescribeHandshake();
        else otherwise(Value);
    }
}
