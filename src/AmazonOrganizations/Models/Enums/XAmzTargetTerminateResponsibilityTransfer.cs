using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTerminateResponsibilityTransfer>))]
public sealed class XAmzTargetTerminateResponsibilityTransfer : OpenStringEnum<XAmzTargetTerminateResponsibilityTransfer>
{
    private XAmzTargetTerminateResponsibilityTransfer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTerminateResponsibilityTransfer AwsOrganizationsV20161128TerminateResponsibilityTransfer = new(
        "AWSOrganizationsV20161128.TerminateResponsibilityTransfer");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128TerminateResponsibilityTransfer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128TerminateResponsibilityTransfer => onAwsOrganizationsV20161128TerminateResponsibilityTransfer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128TerminateResponsibilityTransfer, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128TerminateResponsibilityTransfer) onAwsOrganizationsV20161128TerminateResponsibilityTransfer();
        else otherwise(Value);
    }
}
