using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateResponsibilityTransfer>))]
public sealed class XAmzTargetUpdateResponsibilityTransfer : OpenStringEnum<XAmzTargetUpdateResponsibilityTransfer>
{
    private XAmzTargetUpdateResponsibilityTransfer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateResponsibilityTransfer AwsOrganizationsV20161128UpdateResponsibilityTransfer = new(
        "AWSOrganizationsV20161128.UpdateResponsibilityTransfer");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128UpdateResponsibilityTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128UpdateResponsibilityTransfer => onAwsOrganizationsV20161128UpdateResponsibilityTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128UpdateResponsibilityTransfer, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128UpdateResponsibilityTransfer) onAwsOrganizationsV20161128UpdateResponsibilityTransfer();
        else otherwise(Value);
    }
}
