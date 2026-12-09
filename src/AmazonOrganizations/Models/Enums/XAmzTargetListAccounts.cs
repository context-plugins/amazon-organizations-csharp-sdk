using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccounts>))]
public sealed class XAmzTargetListAccounts : OpenStringEnum<XAmzTargetListAccounts>
{
    private XAmzTargetListAccounts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccounts AwsOrganizationsV20161128ListAccounts = new(
        "AWSOrganizationsV20161128.ListAccounts");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128ListAccounts => onAwsOrganizationsV20161128ListAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListAccounts, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListAccounts) onAwsOrganizationsV20161128ListAccounts();
        else otherwise(Value);
    }
}
