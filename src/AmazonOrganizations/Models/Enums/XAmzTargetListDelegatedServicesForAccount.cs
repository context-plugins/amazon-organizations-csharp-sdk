using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDelegatedServicesForAccount>))]
public sealed class XAmzTargetListDelegatedServicesForAccount : OpenStringEnum<XAmzTargetListDelegatedServicesForAccount>
{
    private XAmzTargetListDelegatedServicesForAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDelegatedServicesForAccount AwsOrganizationsV20161128ListDelegatedServicesForAccount = new(
        "AWSOrganizationsV20161128.ListDelegatedServicesForAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListDelegatedServicesForAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListDelegatedServicesForAccount => onAwsOrganizationsV20161128ListDelegatedServicesForAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListDelegatedServicesForAccount, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListDelegatedServicesForAccount) onAwsOrganizationsV20161128ListDelegatedServicesForAccount();
        else otherwise(Value);
    }
}
