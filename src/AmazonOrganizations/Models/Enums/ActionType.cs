using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of handshake. If you specify ActionType, you cannot also specify ParentHandshakeId.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionType>))]
public sealed class ActionType : OpenStringEnum<ActionType>
{
    private ActionType(string value) : base(value)
    {
    }

    public static readonly ActionType Invite = new("INVITE");

    public static readonly ActionType EnableAllFeatures = new("ENABLE_ALL_FEATURES");

    public static readonly ActionType ApproveAllFeatures = new("APPROVE_ALL_FEATURES");

    public static readonly ActionType AddOrganizationsServiceLinkedRole = new("ADD_ORGANIZATIONS_SERVICE_LINKED_ROLE");

    public static readonly ActionType TransferResponsibility = new("TRANSFER_RESPONSIBILITY");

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
