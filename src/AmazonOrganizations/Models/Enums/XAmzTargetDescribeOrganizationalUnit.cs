using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeOrganizationalUnit>))]
public sealed class XAmzTargetDescribeOrganizationalUnit : OpenStringEnum<XAmzTargetDescribeOrganizationalUnit>
{
    private XAmzTargetDescribeOrganizationalUnit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeOrganizationalUnit AwsOrganizationsV20161128DescribeOrganizationalUnit = new(
        "AWSOrganizationsV20161128.DescribeOrganizationalUnit");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DescribeOrganizationalUnit => onAwsOrganizationsV20161128DescribeOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeOrganizationalUnit, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DescribeOrganizationalUnit) onAwsOrganizationsV20161128DescribeOrganizationalUnit();
        else otherwise(Value);
    }
}
