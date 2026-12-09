using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInviteOrganizationToTransferResponsibility>))]
public sealed class XAmzTargetInviteOrganizationToTransferResponsibility : OpenStringEnum<XAmzTargetInviteOrganizationToTransferResponsibility>
{
    private XAmzTargetInviteOrganizationToTransferResponsibility(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInviteOrganizationToTransferResponsibility AwsOrganizationsV20161128InviteOrganizationToTransferResponsibility = new(
        "AWSOrganizationsV20161128.InviteOrganizationToTransferResponsibility");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128InviteOrganizationToTransferResponsibility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128InviteOrganizationToTransferResponsibility => onAwsOrganizationsV20161128InviteOrganizationToTransferResponsibility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128InviteOrganizationToTransferResponsibility,
        Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128InviteOrganizationToTransferResponsibility) onAwsOrganizationsV20161128InviteOrganizationToTransferResponsibility();
        else otherwise(Value);
    }
}
