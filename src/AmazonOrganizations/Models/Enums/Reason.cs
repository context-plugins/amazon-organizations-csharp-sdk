using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason AccountNumberLimitExceeded = new("ACCOUNT_NUMBER_LIMIT_EXCEEDED");

    public static readonly Reason HandshakeRateLimitExceeded = new("HANDSHAKE_RATE_LIMIT_EXCEEDED");

    public static readonly Reason OuNumberLimitExceeded = new("OU_NUMBER_LIMIT_EXCEEDED");

    public static readonly Reason OuDepthLimitExceeded = new("OU_DEPTH_LIMIT_EXCEEDED");

    public static readonly Reason PolicyNumberLimitExceeded = new("POLICY_NUMBER_LIMIT_EXCEEDED");

    public static readonly Reason PolicyContentLimitExceeded = new("POLICY_CONTENT_LIMIT_EXCEEDED");

    public static readonly Reason MaxPolicyTypeAttachmentLimitExceeded = new(
        "MAX_POLICY_TYPE_ATTACHMENT_LIMIT_EXCEEDED");

    public static readonly Reason MinPolicyTypeAttachmentLimitExceeded = new(
        "MIN_POLICY_TYPE_ATTACHMENT_LIMIT_EXCEEDED");

    public static readonly Reason AccountCannotLeaveOrganization = new("ACCOUNT_CANNOT_LEAVE_ORGANIZATION");

    public static readonly Reason AccountCannotLeaveWithoutEula = new("ACCOUNT_CANNOT_LEAVE_WITHOUT_EULA");

    public static readonly Reason AccountCannotLeaveWithoutPhoneVerification = new(
        "ACCOUNT_CANNOT_LEAVE_WITHOUT_PHONE_VERIFICATION");

    public static readonly Reason MasterAccountPaymentInstrumentRequired = new(
        "MASTER_ACCOUNT_PAYMENT_INSTRUMENT_REQUIRED");

    public static readonly Reason MemberAccountPaymentInstrumentRequired = new(
        "MEMBER_ACCOUNT_PAYMENT_INSTRUMENT_REQUIRED");

    public static readonly Reason AccountCreationRateLimitExceeded = new("ACCOUNT_CREATION_RATE_LIMIT_EXCEEDED");

    public static readonly Reason MasterAccountAddressDoesNotMatchMarketplace = new(
        "MASTER_ACCOUNT_ADDRESS_DOES_NOT_MATCH_MARKETPLACE");

    public static readonly Reason MasterAccountMissingContactInfo = new("MASTER_ACCOUNT_MISSING_CONTACT_INFO");

    public static readonly Reason MasterAccountNotGovcloudEnabled = new("MASTER_ACCOUNT_NOT_GOVCLOUD_ENABLED");

    public static readonly Reason OrganizationNotInAllFeaturesMode = new("ORGANIZATION_NOT_IN_ALL_FEATURES_MODE");

    public static readonly Reason CreateOrganizationInBillingModeUnsupportedRegion = new(
        "CREATE_ORGANIZATION_IN_BILLING_MODE_UNSUPPORTED_REGION");

    public static readonly Reason EmailVerificationCodeExpired = new("EMAIL_VERIFICATION_CODE_EXPIRED");

    public static readonly Reason WaitPeriodActive = new("WAIT_PERIOD_ACTIVE");

    public static readonly Reason MaxTagLimitExceeded = new("MAX_TAG_LIMIT_EXCEEDED");

    public static readonly Reason TagPolicyViolation = new("TAG_POLICY_VIOLATION");

    public static readonly Reason MaxDelegatedAdministratorsForServiceLimitExceeded = new(
        "MAX_DELEGATED_ADMINISTRATORS_FOR_SERVICE_LIMIT_EXCEEDED");

    public static readonly Reason CannotRegisterMasterAsDelegatedAdministrator = new(
        "CANNOT_REGISTER_MASTER_AS_DELEGATED_ADMINISTRATOR");

    public static readonly Reason CannotRemoveDelegatedAdministratorFromOrg = new(
        "CANNOT_REMOVE_DELEGATED_ADMINISTRATOR_FROM_ORG");

    public static readonly Reason DelegatedAdministratorExistsForThisService = new(
        "DELEGATED_ADMINISTRATOR_EXISTS_FOR_THIS_SERVICE");

    public static readonly Reason PolicyTypeEnabledForThisService = new("POLICY_TYPE_ENABLED_FOR_THIS_SERVICE");

    public static readonly Reason MasterAccountMissingBusinessLicense = new("MASTER_ACCOUNT_MISSING_BUSINESS_LICENSE");

    public static readonly Reason CannotCloseManagementAccount = new("CANNOT_CLOSE_MANAGEMENT_ACCOUNT");

    public static readonly Reason CloseAccountQuotaExceeded = new("CLOSE_ACCOUNT_QUOTA_EXCEEDED");

    public static readonly Reason CloseAccountRequestsLimitExceeded = new("CLOSE_ACCOUNT_REQUESTS_LIMIT_EXCEEDED");

    public static readonly Reason ServiceAccessNotEnabled = new("SERVICE_ACCESS_NOT_ENABLED");

    public static readonly Reason InvalidPaymentInstrument = new("INVALID_PAYMENT_INSTRUMENT");

    public static readonly Reason AccountCreationNotComplete = new("ACCOUNT_CREATION_NOT_COMPLETE");

    public static readonly Reason CannotRegisterSuspendedAccountAsDelegatedAdministrator = new(
        "CANNOT_REGISTER_SUSPENDED_ACCOUNT_AS_DELEGATED_ADMINISTRATOR");

    public static readonly Reason AllFeaturesMigrationOrganizationSizeLimitExceeded = new(
        "ALL_FEATURES_MIGRATION_ORGANIZATION_SIZE_LIMIT_EXCEEDED");

    public static readonly Reason ResponsibilityTransferMaxLevelViolation = new(
        "RESPONSIBILITY_TRANSFER_MAX_LEVEL_VIOLATION");

    public static readonly Reason ResponsibilityTransferMaxInboundQuotaViolation = new(
        "RESPONSIBILITY_TRANSFER_MAX_INBOUND_QUOTA_VIOLATION");

    public static readonly Reason ResponsibilityTransferMaxOutboundQuotaViolation = new(
        "RESPONSIBILITY_TRANSFER_MAX_OUTBOUND_QUOTA_VIOLATION");

    public static readonly Reason ResponsibilityTransferMaxTransfersQuotaViolation = new(
        "RESPONSIBILITY_TRANSFER_MAX_TRANSFERS_QUOTA_VIOLATION");

    public static readonly Reason ActiveResponsibilityTransferProcess = new("ACTIVE_RESPONSIBILITY_TRANSFER_PROCESS");

    public static readonly Reason TransferResponsibilityTargetDeletionInProgress = new(
        "TRANSFER_RESPONSIBILITY_TARGET_DELETION_IN_PROGRESS");

    public static readonly Reason TransferResponsibilitySourceDeletionInProgress = new(
        "TRANSFER_RESPONSIBILITY_SOURCE_DELETION_IN_PROGRESS");

    public static readonly Reason UnsupportedPricing = new("UNSUPPORTED_PRICING");

    public static readonly Reason UnmetBillingPrerequisite = new("UNMET_BILLING_PREREQUISITE");

    public static readonly Reason AccountNotActiveForTransferResponsibility = new(
        "ACCOUNT_NOT_ACTIVE_FOR_TRANSFER_RESPONSIBILITY");

    public static readonly Reason TransferResponsibilityUpdateNotAllowed = new(
        "TRANSFER_RESPONSIBILITY_UPDATE_NOT_ALLOWED");

    public TResult Match<TResult>(Func<TResult> onAccountNumberLimitExceeded,
        Func<TResult> onHandshakeRateLimitExceeded,
        Func<TResult> onOuNumberLimitExceeded,
        Func<TResult> onOuDepthLimitExceeded,
        Func<TResult> onPolicyNumberLimitExceeded,
        Func<TResult> onPolicyContentLimitExceeded,
        Func<TResult> onMaxPolicyTypeAttachmentLimitExceeded,
        Func<TResult> onMinPolicyTypeAttachmentLimitExceeded,
        Func<TResult> onAccountCannotLeaveOrganization,
        Func<TResult> onAccountCannotLeaveWithoutEula,
        Func<TResult> onAccountCannotLeaveWithoutPhoneVerification,
        Func<TResult> onMasterAccountPaymentInstrumentRequired,
        Func<TResult> onMemberAccountPaymentInstrumentRequired,
        Func<TResult> onAccountCreationRateLimitExceeded,
        Func<TResult> onMasterAccountAddressDoesNotMatchMarketplace,
        Func<TResult> onMasterAccountMissingContactInfo,
        Func<TResult> onMasterAccountNotGovcloudEnabled,
        Func<TResult> onOrganizationNotInAllFeaturesMode,
        Func<TResult> onCreateOrganizationInBillingModeUnsupportedRegion,
        Func<TResult> onEmailVerificationCodeExpired,
        Func<TResult> onWaitPeriodActive,
        Func<TResult> onMaxTagLimitExceeded,
        Func<TResult> onTagPolicyViolation,
        Func<TResult> onMaxDelegatedAdministratorsForServiceLimitExceeded,
        Func<TResult> onCannotRegisterMasterAsDelegatedAdministrator,
        Func<TResult> onCannotRemoveDelegatedAdministratorFromOrg,
        Func<TResult> onDelegatedAdministratorExistsForThisService,
        Func<TResult> onPolicyTypeEnabledForThisService,
        Func<TResult> onMasterAccountMissingBusinessLicense,
        Func<TResult> onCannotCloseManagementAccount,
        Func<TResult> onCloseAccountQuotaExceeded,
        Func<TResult> onCloseAccountRequestsLimitExceeded,
        Func<TResult> onServiceAccessNotEnabled,
        Func<TResult> onInvalidPaymentInstrument,
        Func<TResult> onAccountCreationNotComplete,
        Func<TResult> onCannotRegisterSuspendedAccountAsDelegatedAdministrator,
        Func<TResult> onAllFeaturesMigrationOrganizationSizeLimitExceeded,
        Func<TResult> onResponsibilityTransferMaxLevelViolation,
        Func<TResult> onResponsibilityTransferMaxInboundQuotaViolation,
        Func<TResult> onResponsibilityTransferMaxOutboundQuotaViolation,
        Func<TResult> onResponsibilityTransferMaxTransfersQuotaViolation,
        Func<TResult> onActiveResponsibilityTransferProcess,
        Func<TResult> onTransferResponsibilityTargetDeletionInProgress,
        Func<TResult> onTransferResponsibilitySourceDeletionInProgress,
        Func<TResult> onUnsupportedPricing,
        Func<TResult> onUnmetBillingPrerequisite,
        Func<TResult> onAccountNotActiveForTransferResponsibility,
        Func<TResult> onTransferResponsibilityUpdateNotAllowed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountNumberLimitExceeded => onAccountNumberLimitExceeded(),
            _ when this == HandshakeRateLimitExceeded => onHandshakeRateLimitExceeded(),
            _ when this == OuNumberLimitExceeded => onOuNumberLimitExceeded(),
            _ when this == OuDepthLimitExceeded => onOuDepthLimitExceeded(),
            _ when this == PolicyNumberLimitExceeded => onPolicyNumberLimitExceeded(),
            _ when this == PolicyContentLimitExceeded => onPolicyContentLimitExceeded(),
            _ when this == MaxPolicyTypeAttachmentLimitExceeded => onMaxPolicyTypeAttachmentLimitExceeded(),
            _ when this == MinPolicyTypeAttachmentLimitExceeded => onMinPolicyTypeAttachmentLimitExceeded(),
            _ when this == AccountCannotLeaveOrganization => onAccountCannotLeaveOrganization(),
            _ when this == AccountCannotLeaveWithoutEula => onAccountCannotLeaveWithoutEula(),
            _ when this == AccountCannotLeaveWithoutPhoneVerification => onAccountCannotLeaveWithoutPhoneVerification(),
            _ when this == MasterAccountPaymentInstrumentRequired => onMasterAccountPaymentInstrumentRequired(),
            _ when this == MemberAccountPaymentInstrumentRequired => onMemberAccountPaymentInstrumentRequired(),
            _ when this == AccountCreationRateLimitExceeded => onAccountCreationRateLimitExceeded(),
            _ when this ==
                MasterAccountAddressDoesNotMatchMarketplace => onMasterAccountAddressDoesNotMatchMarketplace(),
            _ when this == MasterAccountMissingContactInfo => onMasterAccountMissingContactInfo(),
            _ when this == MasterAccountNotGovcloudEnabled => onMasterAccountNotGovcloudEnabled(),
            _ when this == OrganizationNotInAllFeaturesMode => onOrganizationNotInAllFeaturesMode(),
            _ when this ==
                CreateOrganizationInBillingModeUnsupportedRegion => onCreateOrganizationInBillingModeUnsupportedRegion(),
            _ when this == EmailVerificationCodeExpired => onEmailVerificationCodeExpired(),
            _ when this == WaitPeriodActive => onWaitPeriodActive(),
            _ when this == MaxTagLimitExceeded => onMaxTagLimitExceeded(),
            _ when this == TagPolicyViolation => onTagPolicyViolation(),
            _ when this ==
                MaxDelegatedAdministratorsForServiceLimitExceeded => onMaxDelegatedAdministratorsForServiceLimitExceeded(),
            _ when this ==
                CannotRegisterMasterAsDelegatedAdministrator => onCannotRegisterMasterAsDelegatedAdministrator(),
            _ when this == CannotRemoveDelegatedAdministratorFromOrg => onCannotRemoveDelegatedAdministratorFromOrg(),
            _ when this == DelegatedAdministratorExistsForThisService => onDelegatedAdministratorExistsForThisService(),
            _ when this == PolicyTypeEnabledForThisService => onPolicyTypeEnabledForThisService(),
            _ when this == MasterAccountMissingBusinessLicense => onMasterAccountMissingBusinessLicense(),
            _ when this == CannotCloseManagementAccount => onCannotCloseManagementAccount(),
            _ when this == CloseAccountQuotaExceeded => onCloseAccountQuotaExceeded(),
            _ when this == CloseAccountRequestsLimitExceeded => onCloseAccountRequestsLimitExceeded(),
            _ when this == ServiceAccessNotEnabled => onServiceAccessNotEnabled(),
            _ when this == InvalidPaymentInstrument => onInvalidPaymentInstrument(),
            _ when this == AccountCreationNotComplete => onAccountCreationNotComplete(),
            _ when this ==
                CannotRegisterSuspendedAccountAsDelegatedAdministrator => onCannotRegisterSuspendedAccountAsDelegatedAdministrator(),
            _ when this ==
                AllFeaturesMigrationOrganizationSizeLimitExceeded => onAllFeaturesMigrationOrganizationSizeLimitExceeded(),
            _ when this == ResponsibilityTransferMaxLevelViolation => onResponsibilityTransferMaxLevelViolation(),
            _ when this ==
                ResponsibilityTransferMaxInboundQuotaViolation => onResponsibilityTransferMaxInboundQuotaViolation(),
            _ when this ==
                ResponsibilityTransferMaxOutboundQuotaViolation => onResponsibilityTransferMaxOutboundQuotaViolation(),
            _ when this ==
                ResponsibilityTransferMaxTransfersQuotaViolation => onResponsibilityTransferMaxTransfersQuotaViolation(),
            _ when this == ActiveResponsibilityTransferProcess => onActiveResponsibilityTransferProcess(),
            _ when this ==
                TransferResponsibilityTargetDeletionInProgress => onTransferResponsibilityTargetDeletionInProgress(),
            _ when this ==
                TransferResponsibilitySourceDeletionInProgress => onTransferResponsibilitySourceDeletionInProgress(),
            _ when this == UnsupportedPricing => onUnsupportedPricing(),
            _ when this == UnmetBillingPrerequisite => onUnmetBillingPrerequisite(),
            _ when this == AccountNotActiveForTransferResponsibility => onAccountNotActiveForTransferResponsibility(),
            _ when this == TransferResponsibilityUpdateNotAllowed => onTransferResponsibilityUpdateNotAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountNumberLimitExceeded,
        Action onHandshakeRateLimitExceeded,
        Action onOuNumberLimitExceeded,
        Action onOuDepthLimitExceeded,
        Action onPolicyNumberLimitExceeded,
        Action onPolicyContentLimitExceeded,
        Action onMaxPolicyTypeAttachmentLimitExceeded,
        Action onMinPolicyTypeAttachmentLimitExceeded,
        Action onAccountCannotLeaveOrganization,
        Action onAccountCannotLeaveWithoutEula,
        Action onAccountCannotLeaveWithoutPhoneVerification,
        Action onMasterAccountPaymentInstrumentRequired,
        Action onMemberAccountPaymentInstrumentRequired,
        Action onAccountCreationRateLimitExceeded,
        Action onMasterAccountAddressDoesNotMatchMarketplace,
        Action onMasterAccountMissingContactInfo,
        Action onMasterAccountNotGovcloudEnabled,
        Action onOrganizationNotInAllFeaturesMode,
        Action onCreateOrganizationInBillingModeUnsupportedRegion,
        Action onEmailVerificationCodeExpired,
        Action onWaitPeriodActive,
        Action onMaxTagLimitExceeded,
        Action onTagPolicyViolation,
        Action onMaxDelegatedAdministratorsForServiceLimitExceeded,
        Action onCannotRegisterMasterAsDelegatedAdministrator,
        Action onCannotRemoveDelegatedAdministratorFromOrg,
        Action onDelegatedAdministratorExistsForThisService,
        Action onPolicyTypeEnabledForThisService,
        Action onMasterAccountMissingBusinessLicense,
        Action onCannotCloseManagementAccount,
        Action onCloseAccountQuotaExceeded,
        Action onCloseAccountRequestsLimitExceeded,
        Action onServiceAccessNotEnabled,
        Action onInvalidPaymentInstrument,
        Action onAccountCreationNotComplete,
        Action onCannotRegisterSuspendedAccountAsDelegatedAdministrator,
        Action onAllFeaturesMigrationOrganizationSizeLimitExceeded,
        Action onResponsibilityTransferMaxLevelViolation,
        Action onResponsibilityTransferMaxInboundQuotaViolation,
        Action onResponsibilityTransferMaxOutboundQuotaViolation,
        Action onResponsibilityTransferMaxTransfersQuotaViolation,
        Action onActiveResponsibilityTransferProcess,
        Action onTransferResponsibilityTargetDeletionInProgress,
        Action onTransferResponsibilitySourceDeletionInProgress,
        Action onUnsupportedPricing,
        Action onUnmetBillingPrerequisite,
        Action onAccountNotActiveForTransferResponsibility,
        Action onTransferResponsibilityUpdateNotAllowed,
        Action<string> otherwise)
    {
        if (this == AccountNumberLimitExceeded) onAccountNumberLimitExceeded();
        else if (this == HandshakeRateLimitExceeded) onHandshakeRateLimitExceeded();
        else if (this == OuNumberLimitExceeded) onOuNumberLimitExceeded();
        else if (this == OuDepthLimitExceeded) onOuDepthLimitExceeded();
        else if (this == PolicyNumberLimitExceeded) onPolicyNumberLimitExceeded();
        else if (this == PolicyContentLimitExceeded) onPolicyContentLimitExceeded();
        else if (this == MaxPolicyTypeAttachmentLimitExceeded) onMaxPolicyTypeAttachmentLimitExceeded();
        else if (this == MinPolicyTypeAttachmentLimitExceeded) onMinPolicyTypeAttachmentLimitExceeded();
        else if (this == AccountCannotLeaveOrganization) onAccountCannotLeaveOrganization();
        else if (this == AccountCannotLeaveWithoutEula) onAccountCannotLeaveWithoutEula();
        else if (this == AccountCannotLeaveWithoutPhoneVerification) onAccountCannotLeaveWithoutPhoneVerification();
        else if (this == MasterAccountPaymentInstrumentRequired) onMasterAccountPaymentInstrumentRequired();
        else if (this == MemberAccountPaymentInstrumentRequired) onMemberAccountPaymentInstrumentRequired();
        else if (this == AccountCreationRateLimitExceeded) onAccountCreationRateLimitExceeded();
        else if (this == MasterAccountAddressDoesNotMatchMarketplace) onMasterAccountAddressDoesNotMatchMarketplace();
        else if (this == MasterAccountMissingContactInfo) onMasterAccountMissingContactInfo();
        else if (this == MasterAccountNotGovcloudEnabled) onMasterAccountNotGovcloudEnabled();
        else if (this == OrganizationNotInAllFeaturesMode) onOrganizationNotInAllFeaturesMode();
        else if (this ==
            CreateOrganizationInBillingModeUnsupportedRegion) onCreateOrganizationInBillingModeUnsupportedRegion();
        else if (this == EmailVerificationCodeExpired) onEmailVerificationCodeExpired();
        else if (this == WaitPeriodActive) onWaitPeriodActive();
        else if (this == MaxTagLimitExceeded) onMaxTagLimitExceeded();
        else if (this == TagPolicyViolation) onTagPolicyViolation();
        else if (this ==
            MaxDelegatedAdministratorsForServiceLimitExceeded) onMaxDelegatedAdministratorsForServiceLimitExceeded();
        else if (this == CannotRegisterMasterAsDelegatedAdministrator) onCannotRegisterMasterAsDelegatedAdministrator();
        else if (this == CannotRemoveDelegatedAdministratorFromOrg) onCannotRemoveDelegatedAdministratorFromOrg();
        else if (this == DelegatedAdministratorExistsForThisService) onDelegatedAdministratorExistsForThisService();
        else if (this == PolicyTypeEnabledForThisService) onPolicyTypeEnabledForThisService();
        else if (this == MasterAccountMissingBusinessLicense) onMasterAccountMissingBusinessLicense();
        else if (this == CannotCloseManagementAccount) onCannotCloseManagementAccount();
        else if (this == CloseAccountQuotaExceeded) onCloseAccountQuotaExceeded();
        else if (this == CloseAccountRequestsLimitExceeded) onCloseAccountRequestsLimitExceeded();
        else if (this == ServiceAccessNotEnabled) onServiceAccessNotEnabled();
        else if (this == InvalidPaymentInstrument) onInvalidPaymentInstrument();
        else if (this == AccountCreationNotComplete) onAccountCreationNotComplete();
        else if (this ==
            CannotRegisterSuspendedAccountAsDelegatedAdministrator) onCannotRegisterSuspendedAccountAsDelegatedAdministrator();
        else if (this ==
            AllFeaturesMigrationOrganizationSizeLimitExceeded) onAllFeaturesMigrationOrganizationSizeLimitExceeded();
        else if (this == ResponsibilityTransferMaxLevelViolation) onResponsibilityTransferMaxLevelViolation();
        else if (this ==
            ResponsibilityTransferMaxInboundQuotaViolation) onResponsibilityTransferMaxInboundQuotaViolation();
        else if (this ==
            ResponsibilityTransferMaxOutboundQuotaViolation) onResponsibilityTransferMaxOutboundQuotaViolation();
        else if (this ==
            ResponsibilityTransferMaxTransfersQuotaViolation) onResponsibilityTransferMaxTransfersQuotaViolation();
        else if (this == ActiveResponsibilityTransferProcess) onActiveResponsibilityTransferProcess();
        else if (this ==
            TransferResponsibilityTargetDeletionInProgress) onTransferResponsibilityTargetDeletionInProgress();
        else if (this ==
            TransferResponsibilitySourceDeletionInProgress) onTransferResponsibilitySourceDeletionInProgress();
        else if (this == UnsupportedPricing) onUnsupportedPricing();
        else if (this == UnmetBillingPrerequisite) onUnmetBillingPrerequisite();
        else if (this == AccountNotActiveForTransferResponsibility) onAccountNotActiveForTransferResponsibility();
        else if (this == TransferResponsibilityUpdateNotAllowed) onTransferResponsibilityUpdateNotAllowed();
        else otherwise(Value);
    }
}
