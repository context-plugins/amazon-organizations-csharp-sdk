using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListHandshakesForAccount>))]
public sealed class XAmzTargetListHandshakesForAccount : OpenStringEnum<XAmzTargetListHandshakesForAccount>
{
    private XAmzTargetListHandshakesForAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListHandshakesForAccount AwsOrganizationsV20161128ListHandshakesForAccount = new(
        "AWSOrganizationsV20161128.ListHandshakesForAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListHandshakesForAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListHandshakesForAccount => onAwsOrganizationsV20161128ListHandshakesForAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListHandshakesForAccount, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListHandshakesForAccount) onAwsOrganizationsV20161128ListHandshakesForAccount();
        else otherwise(Value);
    }
}
