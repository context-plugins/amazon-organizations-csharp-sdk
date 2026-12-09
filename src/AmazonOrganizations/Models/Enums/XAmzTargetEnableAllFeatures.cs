using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableAllFeatures>))]
public sealed class XAmzTargetEnableAllFeatures : OpenStringEnum<XAmzTargetEnableAllFeatures>
{
    private XAmzTargetEnableAllFeatures(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableAllFeatures AwsOrganizationsV20161128EnableAllFeatures = new(
        "AWSOrganizationsV20161128.EnableAllFeatures");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128EnableAllFeatures,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128EnableAllFeatures => onAwsOrganizationsV20161128EnableAllFeatures(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128EnableAllFeatures, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128EnableAllFeatures) onAwsOrganizationsV20161128EnableAllFeatures();
        else otherwise(Value);
    }
}
