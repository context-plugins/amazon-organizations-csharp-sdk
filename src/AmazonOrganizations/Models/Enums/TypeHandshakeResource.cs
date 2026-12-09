using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of information being passed, specifying how the value is to be interpreted by the other party: ACCOUNT: ID for an Amazon Web Services account. ORGANIZATION: ID for an organization. EMAIL: Email address for the recipient. OWNER_EMAIL: Email address for the sender. OWNER_NAME: Name of the sender. NOTES: Additional text included by the sender for the recipient.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHandshakeResource>))]
public sealed class TypeHandshakeResource : OpenStringEnum<TypeHandshakeResource>
{
    private TypeHandshakeResource(string value) : base(value)
    {
    }

    public static readonly TypeHandshakeResource Account = new("ACCOUNT");

    public static readonly TypeHandshakeResource Organization = new("ORGANIZATION");

    public static readonly TypeHandshakeResource OrganizationFeatureSet = new("ORGANIZATION_FEATURE_SET");

    public static readonly TypeHandshakeResource Email = new("EMAIL");

    public static readonly TypeHandshakeResource MasterEmail = new("MASTER_EMAIL");

    public static readonly TypeHandshakeResource MasterName = new("MASTER_NAME");

    public static readonly TypeHandshakeResource Notes = new("NOTES");

    public static readonly TypeHandshakeResource ParentHandshake = new("PARENT_HANDSHAKE");

    public static readonly TypeHandshakeResource ResponsibilityTransfer = new("RESPONSIBILITY_TRANSFER");

    public static readonly TypeHandshakeResource TransferStartTimestamp = new("TRANSFER_START_TIMESTAMP");

    public static readonly TypeHandshakeResource TransferType = new("TRANSFER_TYPE");

    public static readonly TypeHandshakeResource ManagementAccount = new("MANAGEMENT_ACCOUNT");

    public static readonly TypeHandshakeResource ManagementEmail = new("MANAGEMENT_EMAIL");

    public static readonly TypeHandshakeResource ManagementName = new("MANAGEMENT_NAME");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onOrganization,
        Func<TResult> onOrganizationFeatureSet,
        Func<TResult> onEmail,
        Func<TResult> onMasterEmail,
        Func<TResult> onMasterName,
        Func<TResult> onNotes,
        Func<TResult> onParentHandshake,
        Func<TResult> onResponsibilityTransfer,
        Func<TResult> onTransferStartTimestamp,
        Func<TResult> onTransferType,
        Func<TResult> onManagementAccount,
        Func<TResult> onManagementEmail,
        Func<TResult> onManagementName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Organization => onOrganization(),
            _ when this == OrganizationFeatureSet => onOrganizationFeatureSet(),
            _ when this == Email => onEmail(),
            _ when this == MasterEmail => onMasterEmail(),
            _ when this == MasterName => onMasterName(),
            _ when this == Notes => onNotes(),
            _ when this == ParentHandshake => onParentHandshake(),
            _ when this == ResponsibilityTransfer => onResponsibilityTransfer(),
            _ when this == TransferStartTimestamp => onTransferStartTimestamp(),
            _ when this == TransferType => onTransferType(),
            _ when this == ManagementAccount => onManagementAccount(),
            _ when this == ManagementEmail => onManagementEmail(),
            _ when this == ManagementName => onManagementName(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount,
        Action onOrganization,
        Action onOrganizationFeatureSet,
        Action onEmail,
        Action onMasterEmail,
        Action onMasterName,
        Action onNotes,
        Action onParentHandshake,
        Action onResponsibilityTransfer,
        Action onTransferStartTimestamp,
        Action onTransferType,
        Action onManagementAccount,
        Action onManagementEmail,
        Action onManagementName,
        Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Organization) onOrganization();
        else if (this == OrganizationFeatureSet) onOrganizationFeatureSet();
        else if (this == Email) onEmail();
        else if (this == MasterEmail) onMasterEmail();
        else if (this == MasterName) onMasterName();
        else if (this == Notes) onNotes();
        else if (this == ParentHandshake) onParentHandshake();
        else if (this == ResponsibilityTransfer) onResponsibilityTransfer();
        else if (this == TransferStartTimestamp) onTransferStartTimestamp();
        else if (this == TransferType) onTransferType();
        else if (this == ManagementAccount) onManagementAccount();
        else if (this == ManagementEmail) onManagementEmail();
        else if (this == ManagementName) onManagementName();
        else otherwise(Value);
    }
}
