using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountsForParent>))]
public sealed class XAmzTargetListAccountsForParent : OpenStringEnum<XAmzTargetListAccountsForParent>
{
    private XAmzTargetListAccountsForParent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountsForParent AwsOrganizationsV20161128ListAccountsForParent = new(
        "AWSOrganizationsV20161128.ListAccountsForParent");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListAccountsForParent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListAccountsForParent => onAwsOrganizationsV20161128ListAccountsForParent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListAccountsForParent, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListAccountsForParent) onAwsOrganizationsV20161128ListAccountsForParent();
        else otherwise(Value);
    }
}
