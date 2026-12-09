using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// If the request failed, a description of the reason for the failure. ACCOUNT_LIMIT_EXCEEDED: The account couldn't be created because you reached the limit on the number of accounts in your organization. CONCURRENT_ACCOUNT_MODIFICATION: You already submitted a request with the same information. EMAIL_ALREADY_EXISTS: The account could not be created because another Amazon Web Services account with that email address already exists. FAILED_BUSINESS_VALIDATION: The Amazon Web Services account that owns your organization failed to receive business license validation. GOVCLOUD_ACCOUNT_ALREADY_EXISTS:
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureReason>))]
public sealed class FailureReason : OpenStringEnum<FailureReason>
{
    private FailureReason(string value) : base(value)
    {
    }

    public static readonly FailureReason AccountLimitExceeded = new("ACCOUNT_LIMIT_EXCEEDED");

    public static readonly FailureReason EmailAlreadyExists = new("EMAIL_ALREADY_EXISTS");

    public static readonly FailureReason InvalidAddress = new("INVALID_ADDRESS");

    public static readonly FailureReason InvalidEmail = new("INVALID_EMAIL");

    public static readonly FailureReason ConcurrentAccountModification = new("CONCURRENT_ACCOUNT_MODIFICATION");

    public static readonly FailureReason InternalFailure = new("INTERNAL_FAILURE");

    public static readonly FailureReason GovcloudAccountAlreadyExists = new("GOVCLOUD_ACCOUNT_ALREADY_EXISTS");

    public static readonly FailureReason MissingBusinessValidation = new("MISSING_BUSINESS_VALIDATION");

    public static readonly FailureReason FailedBusinessValidation = new("FAILED_BUSINESS_VALIDATION");

    public static readonly FailureReason PendingBusinessValidation = new("PENDING_BUSINESS_VALIDATION");

    public static readonly FailureReason InvalidIdentityForBusinessValidation = new(
        "INVALID_IDENTITY_FOR_BUSINESS_VALIDATION");

    public static readonly FailureReason UnknownBusinessValidation = new("UNKNOWN_BUSINESS_VALIDATION");

    public static readonly FailureReason MissingPaymentInstrument = new("MISSING_PAYMENT_INSTRUMENT");

    public static readonly FailureReason InvalidPaymentInstrument = new("INVALID_PAYMENT_INSTRUMENT");

    public static readonly FailureReason UpdateExistingResourcePolicyWithTagsNotSupported = new(
        "UPDATE_EXISTING_RESOURCE_POLICY_WITH_TAGS_NOT_SUPPORTED");

    public TResult Match<TResult>(Func<TResult> onAccountLimitExceeded,
        Func<TResult> onEmailAlreadyExists,
        Func<TResult> onInvalidAddress,
        Func<TResult> onInvalidEmail,
        Func<TResult> onConcurrentAccountModification,
        Func<TResult> onInternalFailure,
        Func<TResult> onGovcloudAccountAlreadyExists,
        Func<TResult> onMissingBusinessValidation,
        Func<TResult> onFailedBusinessValidation,
        Func<TResult> onPendingBusinessValidation,
        Func<TResult> onInvalidIdentityForBusinessValidation,
        Func<TResult> onUnknownBusinessValidation,
        Func<TResult> onMissingPaymentInstrument,
        Func<TResult> onInvalidPaymentInstrument,
        Func<TResult> onUpdateExistingResourcePolicyWithTagsNotSupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountLimitExceeded => onAccountLimitExceeded(),
            _ when this == EmailAlreadyExists => onEmailAlreadyExists(),
            _ when this == InvalidAddress => onInvalidAddress(),
            _ when this == InvalidEmail => onInvalidEmail(),
            _ when this == ConcurrentAccountModification => onConcurrentAccountModification(),
            _ when this == InternalFailure => onInternalFailure(),
            _ when this == GovcloudAccountAlreadyExists => onGovcloudAccountAlreadyExists(),
            _ when this == MissingBusinessValidation => onMissingBusinessValidation(),
            _ when this == FailedBusinessValidation => onFailedBusinessValidation(),
            _ when this == PendingBusinessValidation => onPendingBusinessValidation(),
            _ when this == InvalidIdentityForBusinessValidation => onInvalidIdentityForBusinessValidation(),
            _ when this == UnknownBusinessValidation => onUnknownBusinessValidation(),
            _ when this == MissingPaymentInstrument => onMissingPaymentInstrument(),
            _ when this == InvalidPaymentInstrument => onInvalidPaymentInstrument(),
            _ when this ==
                UpdateExistingResourcePolicyWithTagsNotSupported => onUpdateExistingResourcePolicyWithTagsNotSupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountLimitExceeded,
        Action onEmailAlreadyExists,
        Action onInvalidAddress,
        Action onInvalidEmail,
        Action onConcurrentAccountModification,
        Action onInternalFailure,
        Action onGovcloudAccountAlreadyExists,
        Action onMissingBusinessValidation,
        Action onFailedBusinessValidation,
        Action onPendingBusinessValidation,
        Action onInvalidIdentityForBusinessValidation,
        Action onUnknownBusinessValidation,
        Action onMissingPaymentInstrument,
        Action onInvalidPaymentInstrument,
        Action onUpdateExistingResourcePolicyWithTagsNotSupported,
        Action<string> otherwise)
    {
        if (this == AccountLimitExceeded) onAccountLimitExceeded();
        else if (this == EmailAlreadyExists) onEmailAlreadyExists();
        else if (this == InvalidAddress) onInvalidAddress();
        else if (this == InvalidEmail) onInvalidEmail();
        else if (this == ConcurrentAccountModification) onConcurrentAccountModification();
        else if (this == InternalFailure) onInternalFailure();
        else if (this == GovcloudAccountAlreadyExists) onGovcloudAccountAlreadyExists();
        else if (this == MissingBusinessValidation) onMissingBusinessValidation();
        else if (this == FailedBusinessValidation) onFailedBusinessValidation();
        else if (this == PendingBusinessValidation) onPendingBusinessValidation();
        else if (this == InvalidIdentityForBusinessValidation) onInvalidIdentityForBusinessValidation();
        else if (this == UnknownBusinessValidation) onUnknownBusinessValidation();
        else if (this == MissingPaymentInstrument) onMissingPaymentInstrument();
        else if (this == InvalidPaymentInstrument) onInvalidPaymentInstrument();
        else if (this ==
            UpdateExistingResourcePolicyWithTagsNotSupported) onUpdateExistingResourcePolicyWithTagsNotSupported();
        else otherwise(Value);
    }
}
