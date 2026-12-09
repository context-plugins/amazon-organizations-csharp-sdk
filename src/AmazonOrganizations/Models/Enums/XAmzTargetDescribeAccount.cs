using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccount>))]
public sealed class XAmzTargetDescribeAccount : OpenStringEnum<XAmzTargetDescribeAccount>
{
    private XAmzTargetDescribeAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccount AwsOrganizationsV20161128DescribeAccount = new(
        "AWSOrganizationsV20161128.DescribeAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DescribeAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DescribeAccount => onAwsOrganizationsV20161128DescribeAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DescribeAccount, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DescribeAccount) onAwsOrganizationsV20161128DescribeAccount();
        else otherwise(Value);
    }
}
