using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEffectivePolicyValidationErrors>))]
public sealed class XAmzTargetListEffectivePolicyValidationErrors : OpenStringEnum<XAmzTargetListEffectivePolicyValidationErrors>
{
    private XAmzTargetListEffectivePolicyValidationErrors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEffectivePolicyValidationErrors AwsOrganizationsV20161128ListEffectivePolicyValidationErrors = new(
        "AWSOrganizationsV20161128.ListEffectivePolicyValidationErrors");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListEffectivePolicyValidationErrors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListEffectivePolicyValidationErrors => onAwsOrganizationsV20161128ListEffectivePolicyValidationErrors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListEffectivePolicyValidationErrors, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListEffectivePolicyValidationErrors) onAwsOrganizationsV20161128ListEffectivePolicyValidationErrors();
        else otherwise(Value);
    }
}
