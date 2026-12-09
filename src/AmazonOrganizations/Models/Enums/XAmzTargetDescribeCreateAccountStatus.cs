using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCreateAccountStatus>))]
public sealed class XAmzTargetDescribeCreateAccountStatus : OpenStringEnum<XAmzTargetDescribeCreateAccountStatus>
{
    private XAmzTargetDescribeCreateAccountStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCreateAccountStatus AwsOrganizationsV20161128DescribeCreateAccountStatus = new(
        "AWSOrganizationsV20161128.DescribeCreateAccountStatus");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeCreateAccountStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeCreateAccountStatus => onAwsOrganizationsV20161128DescribeCreateAccountStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeCreateAccountStatus, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DescribeCreateAccountStatus) onAwsOrganizationsV20161128DescribeCreateAccountStatus();
        else otherwise(Value);
    }
}
