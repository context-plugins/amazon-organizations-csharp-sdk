using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of handshake: INVITE: Handshake sent to a standalone account requesting that it to join the sender's organization. ENABLE_ALL_FEATURES: Handshake sent to invited member accounts to enable all features for the organization. APPROVE_ALL_FEATURES: Handshake sent to the management account when all invited member accounts have approved to enable all features. TRANSFER_RESPONSIBILITY: Handshake sent to another organization's management account requesting that it designate the sender with the specified responsibilities for recipient's organization.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Invite = new("INVITE");

    public static readonly ActionEnum EnableAllFeatures = new("ENABLE_ALL_FEATURES");

    public static readonly ActionEnum ApproveAllFeatures = new("APPROVE_ALL_FEATURES");

    public static readonly ActionEnum AddOrganizationsServiceLinkedRole = new("ADD_ORGANIZATIONS_SERVICE_LINKED_ROLE");

    public static readonly ActionEnum TransferResponsibility = new("TRANSFER_RESPONSIBILITY");

    public TResult Match<TResult>(Func<TResult> onInvite,
        Func<TResult> onEnableAllFeatures,
        Func<TResult> onApproveAllFeatures,
        Func<TResult> onAddOrganizationsServiceLinkedRole,
        Func<TResult> onTransferResponsibility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Invite => onInvite(),
            _ when this == EnableAllFeatures => onEnableAllFeatures(),
            _ when this == ApproveAllFeatures => onApproveAllFeatures(),
            _ when this == AddOrganizationsServiceLinkedRole => onAddOrganizationsServiceLinkedRole(),
            _ when this == TransferResponsibility => onTransferResponsibility(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvite,
        Action onEnableAllFeatures,
        Action onApproveAllFeatures,
        Action onAddOrganizationsServiceLinkedRole,
        Action onTransferResponsibility,
        Action<string> otherwise)
    {
        if (this == Invite) onInvite();
        else if (this == EnableAllFeatures) onEnableAllFeatures();
        else if (this == ApproveAllFeatures) onApproveAllFeatures();
        else if (this == AddOrganizationsServiceLinkedRole) onAddOrganizationsServiceLinkedRole();
        else if (this == TransferResponsibility) onTransferResponsibility();
        else otherwise(Value);
    }
}
