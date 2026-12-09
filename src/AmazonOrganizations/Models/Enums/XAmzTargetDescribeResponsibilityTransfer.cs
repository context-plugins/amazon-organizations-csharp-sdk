using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeResponsibilityTransfer>))]
public sealed class XAmzTargetDescribeResponsibilityTransfer : OpenStringEnum<XAmzTargetDescribeResponsibilityTransfer>
{
    private XAmzTargetDescribeResponsibilityTransfer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeResponsibilityTransfer AwsOrganizationsV20161128DescribeResponsibilityTransfer = new(
        "AWSOrganizationsV20161128.DescribeResponsibilityTransfer");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeResponsibilityTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeResponsibilityTransfer => onAwsOrganizationsV20161128DescribeResponsibilityTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeResponsibilityTransfer, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DescribeResponsibilityTransfer) onAwsOrganizationsV20161128DescribeResponsibilityTransfer();
        else otherwise(Value);
    }
}
