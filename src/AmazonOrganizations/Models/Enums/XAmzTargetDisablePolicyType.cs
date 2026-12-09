using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisablePolicyType>))]
public sealed class XAmzTargetDisablePolicyType : OpenStringEnum<XAmzTargetDisablePolicyType>
{
    private XAmzTargetDisablePolicyType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisablePolicyType AwsOrganizationsV20161128DisablePolicyType = new(
        "AWSOrganizationsV20161128.DisablePolicyType");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DisablePolicyType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DisablePolicyType => onAwsOrganizationsV20161128DisablePolicyType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DisablePolicyType, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DisablePolicyType) onAwsOrganizationsV20161128DisablePolicyType();
        else otherwise(Value);
    }
}
