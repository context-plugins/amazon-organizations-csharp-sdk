using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccountsWithInvalidEffectivePolicy>))]
public sealed class XAmzTargetListAccountsWithInvalidEffectivePolicy : OpenStringEnum<XAmzTargetListAccountsWithInvalidEffectivePolicy>
{
    private XAmzTargetListAccountsWithInvalidEffectivePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccountsWithInvalidEffectivePolicy AwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy = new(
        "AWSOrganizationsV20161128.ListAccountsWithInvalidEffectivePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy => onAwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy,
        Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy) onAwsOrganizationsV20161128ListAccountsWithInvalidEffectivePolicy();
        else otherwise(Value);
    }
}
