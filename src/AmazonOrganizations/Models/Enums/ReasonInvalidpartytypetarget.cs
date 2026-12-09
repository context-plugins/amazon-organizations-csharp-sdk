using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ReasonInvalidpartytypetarget>))]
public sealed class ReasonInvalidpartytypetarget : OpenStringEnum<ReasonInvalidpartytypetarget>
{
    private ReasonInvalidpartytypetarget(string value) : base(value)
    {
    }

    public static readonly ReasonInvalidpartytypetarget InvalidPartyTypeTarget = new("INVALID_PARTY_TYPE_TARGET");

    public static readonly ReasonInvalidpartytypetarget InvalidSyntaxOrganizationArn = new(
        "INVALID_SYNTAX_ORGANIZATION_ARN");

    public static readonly ReasonInvalidpartytypetarget InvalidSyntaxPolicyId = new("INVALID_SYNTAX_POLICY_ID");

    public static readonly ReasonInvalidpartytypetarget InvalidEnum = new("INVALID_ENUM");

    public static readonly ReasonInvalidpartytypetarget InvalidEnumPolicyType = new("INVALID_ENUM_POLICY_TYPE");

    public static readonly ReasonInvalidpartytypetarget InvalidListMember = new("INVALID_LIST_MEMBER");

    public static readonly ReasonInvalidpartytypetarget MaxLengthExceeded = new("MAX_LENGTH_EXCEEDED");

    public static readonly ReasonInvalidpartytypetarget MaxValueExceeded = new("MAX_VALUE_EXCEEDED");

    public static readonly ReasonInvalidpartytypetarget MinLengthExceeded = new("MIN_LENGTH_EXCEEDED");

    public static readonly ReasonInvalidpartytypetarget MinValueExceeded = new("MIN_VALUE_EXCEEDED");

    public static readonly ReasonInvalidpartytypetarget ImmutablePolicy = new("IMMUTABLE_POLICY");

    public static readonly ReasonInvalidpartytypetarget InvalidPattern = new("INVALID_PATTERN");

    public static readonly ReasonInvalidpartytypetarget InvalidPatternTargetId = new("INVALID_PATTERN_TARGET_ID");

    public static readonly ReasonInvalidpartytypetarget InputRequired = new("INPUT_REQUIRED");

    public static readonly ReasonInvalidpartytypetarget InvalidNextToken = new("INVALID_NEXT_TOKEN");

    public static readonly ReasonInvalidpartytypetarget MaxLimitExceededFilter = new("MAX_LIMIT_EXCEEDED_FILTER");

    public static readonly ReasonInvalidpartytypetarget MovingAccountBetweenDifferentRoots = new(
        "MOVING_ACCOUNT_BETWEEN_DIFFERENT_ROOTS");

    public static readonly ReasonInvalidpartytypetarget InvalidFullNameTarget = new("INVALID_FULL_NAME_TARGET");

    public static readonly ReasonInvalidpartytypetarget UnrecognizedServicePrincipal = new(
        "UNRECOGNIZED_SERVICE_PRINCIPAL");

    public static readonly ReasonInvalidpartytypetarget InvalidRoleName = new("INVALID_ROLE_NAME");

    public static readonly ReasonInvalidpartytypetarget InvalidSystemTagsParameter = new(
        "INVALID_SYSTEM_TAGS_PARAMETER");

    public static readonly ReasonInvalidpartytypetarget DuplicateTagKey = new("DUPLICATE_TAG_KEY");

    public static readonly ReasonInvalidpartytypetarget TargetNotSupported = new("TARGET_NOT_SUPPORTED");

    public static readonly ReasonInvalidpartytypetarget InvalidEmailAddressTarget = new("INVALID_EMAIL_ADDRESS_TARGET");

    public static readonly ReasonInvalidpartytypetarget InvalidResourcePolicyJson = new("INVALID_RESOURCE_POLICY_JSON");

    public static readonly ReasonInvalidpartytypetarget InvalidPrincipal = new("INVALID_PRINCIPAL");

    public static readonly ReasonInvalidpartytypetarget UnsupportedActionInResourcePolicy = new(
        "UNSUPPORTED_ACTION_IN_RESOURCE_POLICY");

    public static readonly ReasonInvalidpartytypetarget UnsupportedPolicyTypeInResourcePolicy = new(
        "UNSUPPORTED_POLICY_TYPE_IN_RESOURCE_POLICY");

    public static readonly ReasonInvalidpartytypetarget UnsupportedResourceInResourcePolicy = new(
        "UNSUPPORTED_RESOURCE_IN_RESOURCE_POLICY");

    public static readonly ReasonInvalidpartytypetarget NonDetachablePolicy = new("NON_DETACHABLE_POLICY");

    public static readonly ReasonInvalidpartytypetarget CallerRequiredFieldMissing = new(
        "CALLER_REQUIRED_FIELD_MISSING");

    public static readonly ReasonInvalidpartytypetarget UnsupportedActionInResponsibilityTransfer = new(
        "UNSUPPORTED_ACTION_IN_RESPONSIBILITY_TRANSFER");

    public static readonly ReasonInvalidpartytypetarget StartDateNotBeginningOfMonth = new(
        "START_DATE_NOT_BEGINNING_OF_MONTH");

    public static readonly ReasonInvalidpartytypetarget StartDateNotBeginningOfDay = new(
        "START_DATE_NOT_BEGINNING_OF_DAY");

    public static readonly ReasonInvalidpartytypetarget StartDateTooEarly = new("START_DATE_TOO_EARLY");

    public static readonly ReasonInvalidpartytypetarget StartDateTooLate = new("START_DATE_TOO_LATE");

    public static readonly ReasonInvalidpartytypetarget InvalidStartDate = new("INVALID_START_DATE");

    public static readonly ReasonInvalidpartytypetarget EndDateNotEndOfMonth = new("END_DATE_NOT_END_OF_MONTH");

    public static readonly ReasonInvalidpartytypetarget EndDateTooEarly = new("END_DATE_TOO_EARLY");

    public static readonly ReasonInvalidpartytypetarget EndDateTooLate = new("END_DATE_TOO_LATE");

    public static readonly ReasonInvalidpartytypetarget InvalidEndDate = new("INVALID_END_DATE");

    public TResult Match<TResult>(Func<TResult> onInvalidPartyTypeTarget,
        Func<TResult> onInvalidSyntaxOrganizationArn,
        Func<TResult> onInvalidSyntaxPolicyId,
        Func<TResult> onInvalidEnum,
        Func<TResult> onInvalidEnumPolicyType,
        Func<TResult> onInvalidListMember,
        Func<TResult> onMaxLengthExceeded,
        Func<TResult> onMaxValueExceeded,
        Func<TResult> onMinLengthExceeded,
        Func<TResult> onMinValueExceeded,
        Func<TResult> onImmutablePolicy,
        Func<TResult> onInvalidPattern,
        Func<TResult> onInvalidPatternTargetId,
        Func<TResult> onInputRequired,
        Func<TResult> onInvalidNextToken,
        Func<TResult> onMaxLimitExceededFilter,
        Func<TResult> onMovingAccountBetweenDifferentRoots,
        Func<TResult> onInvalidFullNameTarget,
        Func<TResult> onUnrecognizedServicePrincipal,
        Func<TResult> onInvalidRoleName,
        Func<TResult> onInvalidSystemTagsParameter,
        Func<TResult> onDuplicateTagKey,
        Func<TResult> onTargetNotSupported,
        Func<TResult> onInvalidEmailAddressTarget,
        Func<TResult> onInvalidResourcePolicyJson,
        Func<TResult> onInvalidPrincipal,
        Func<TResult> onUnsupportedActionInResourcePolicy,
        Func<TResult> onUnsupportedPolicyTypeInResourcePolicy,
        Func<TResult> onUnsupportedResourceInResourcePolicy,
        Func<TResult> onNonDetachablePolicy,
        Func<TResult> onCallerRequiredFieldMissing,
        Func<TResult> onUnsupportedActionInResponsibilityTransfer,
        Func<TResult> onStartDateNotBeginningOfMonth,
        Func<TResult> onStartDateNotBeginningOfDay,
        Func<TResult> onStartDateTooEarly,
        Func<TResult> onStartDateTooLate,
        Func<TResult> onInvalidStartDate,
        Func<TResult> onEndDateNotEndOfMonth,
        Func<TResult> onEndDateTooEarly,
        Func<TResult> onEndDateTooLate,
        Func<TResult> onInvalidEndDate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InvalidPartyTypeTarget => onInvalidPartyTypeTarget(),
            _ when this == InvalidSyntaxOrganizationArn => onInvalidSyntaxOrganizationArn(),
            _ when this == InvalidSyntaxPolicyId => onInvalidSyntaxPolicyId(),
            _ when this == InvalidEnum => onInvalidEnum(),
            _ when this == InvalidEnumPolicyType => onInvalidEnumPolicyType(),
            _ when this == InvalidListMember => onInvalidListMember(),
            _ when this == MaxLengthExceeded => onMaxLengthExceeded(),
            _ when this == MaxValueExceeded => onMaxValueExceeded(),
            _ when this == MinLengthExceeded => onMinLengthExceeded(),
            _ when this == MinValueExceeded => onMinValueExceeded(),
            _ when this == ImmutablePolicy => onImmutablePolicy(),
            _ when this == InvalidPattern => onInvalidPattern(),
            _ when this == InvalidPatternTargetId => onInvalidPatternTargetId(),
            _ when this == InputRequired => onInputRequired(),
            _ when this == InvalidNextToken => onInvalidNextToken(),
            _ when this == MaxLimitExceededFilter => onMaxLimitExceededFilter(),
            _ when this == MovingAccountBetweenDifferentRoots => onMovingAccountBetweenDifferentRoots(),
            _ when this == InvalidFullNameTarget => onInvalidFullNameTarget(),
            _ when this == UnrecognizedServicePrincipal => onUnrecognizedServicePrincipal(),
            _ when this == InvalidRoleName => onInvalidRoleName(),
            _ when this == InvalidSystemTagsParameter => onInvalidSystemTagsParameter(),
            _ when this == DuplicateTagKey => onDuplicateTagKey(),
            _ when this == TargetNotSupported => onTargetNotSupported(),
            _ when this == InvalidEmailAddressTarget => onInvalidEmailAddressTarget(),
            _ when this == InvalidResourcePolicyJson => onInvalidResourcePolicyJson(),
            _ when this == InvalidPrincipal => onInvalidPrincipal(),
            _ when this == UnsupportedActionInResourcePolicy => onUnsupportedActionInResourcePolicy(),
            _ when this == UnsupportedPolicyTypeInResourcePolicy => onUnsupportedPolicyTypeInResourcePolicy(),
            _ when this == UnsupportedResourceInResourcePolicy => onUnsupportedResourceInResourcePolicy(),
            _ when this == NonDetachablePolicy => onNonDetachablePolicy(),
            _ when this == CallerRequiredFieldMissing => onCallerRequiredFieldMissing(),
            _ when this == UnsupportedActionInResponsibilityTransfer => onUnsupportedActionInResponsibilityTransfer(),
            _ when this == StartDateNotBeginningOfMonth => onStartDateNotBeginningOfMonth(),
            _ when this == StartDateNotBeginningOfDay => onStartDateNotBeginningOfDay(),
            _ when this == StartDateTooEarly => onStartDateTooEarly(),
            _ when this == StartDateTooLate => onStartDateTooLate(),
            _ when this == InvalidStartDate => onInvalidStartDate(),
            _ when this == EndDateNotEndOfMonth => onEndDateNotEndOfMonth(),
            _ when this == EndDateTooEarly => onEndDateTooEarly(),
            _ when this == EndDateTooLate => onEndDateTooLate(),
            _ when this == InvalidEndDate => onInvalidEndDate(),
            _ => otherwise(Value)
        };

    public void Match(Action onInvalidPartyTypeTarget,
        Action onInvalidSyntaxOrganizationArn,
        Action onInvalidSyntaxPolicyId,
        Action onInvalidEnum,
        Action onInvalidEnumPolicyType,
        Action onInvalidListMember,
        Action onMaxLengthExceeded,
        Action onMaxValueExceeded,
        Action onMinLengthExceeded,
        Action onMinValueExceeded,
        Action onImmutablePolicy,
        Action onInvalidPattern,
        Action onInvalidPatternTargetId,
        Action onInputRequired,
        Action onInvalidNextToken,
        Action onMaxLimitExceededFilter,
        Action onMovingAccountBetweenDifferentRoots,
        Action onInvalidFullNameTarget,
        Action onUnrecognizedServicePrincipal,
        Action onInvalidRoleName,
        Action onInvalidSystemTagsParameter,
        Action onDuplicateTagKey,
        Action onTargetNotSupported,
        Action onInvalidEmailAddressTarget,
        Action onInvalidResourcePolicyJson,
        Action onInvalidPrincipal,
        Action onUnsupportedActionInResourcePolicy,
        Action onUnsupportedPolicyTypeInResourcePolicy,
        Action onUnsupportedResourceInResourcePolicy,
        Action onNonDetachablePolicy,
        Action onCallerRequiredFieldMissing,
        Action onUnsupportedActionInResponsibilityTransfer,
        Action onStartDateNotBeginningOfMonth,
        Action onStartDateNotBeginningOfDay,
        Action onStartDateTooEarly,
        Action onStartDateTooLate,
        Action onInvalidStartDate,
        Action onEndDateNotEndOfMonth,
        Action onEndDateTooEarly,
        Action onEndDateTooLate,
        Action onInvalidEndDate,
        Action<string> otherwise)
    {
        if (this == InvalidPartyTypeTarget) onInvalidPartyTypeTarget();
        else if (this == InvalidSyntaxOrganizationArn) onInvalidSyntaxOrganizationArn();
        else if (this == InvalidSyntaxPolicyId) onInvalidSyntaxPolicyId();
        else if (this == InvalidEnum) onInvalidEnum();
        else if (this == InvalidEnumPolicyType) onInvalidEnumPolicyType();
        else if (this == InvalidListMember) onInvalidListMember();
        else if (this == MaxLengthExceeded) onMaxLengthExceeded();
        else if (this == MaxValueExceeded) onMaxValueExceeded();
        else if (this == MinLengthExceeded) onMinLengthExceeded();
        else if (this == MinValueExceeded) onMinValueExceeded();
        else if (this == ImmutablePolicy) onImmutablePolicy();
        else if (this == InvalidPattern) onInvalidPattern();
        else if (this == InvalidPatternTargetId) onInvalidPatternTargetId();
        else if (this == InputRequired) onInputRequired();
        else if (this == InvalidNextToken) onInvalidNextToken();
        else if (this == MaxLimitExceededFilter) onMaxLimitExceededFilter();
        else if (this == MovingAccountBetweenDifferentRoots) onMovingAccountBetweenDifferentRoots();
        else if (this == InvalidFullNameTarget) onInvalidFullNameTarget();
        else if (this == UnrecognizedServicePrincipal) onUnrecognizedServicePrincipal();
        else if (this == InvalidRoleName) onInvalidRoleName();
        else if (this == InvalidSystemTagsParameter) onInvalidSystemTagsParameter();
        else if (this == DuplicateTagKey) onDuplicateTagKey();
        else if (this == TargetNotSupported) onTargetNotSupported();
        else if (this == InvalidEmailAddressTarget) onInvalidEmailAddressTarget();
        else if (this == InvalidResourcePolicyJson) onInvalidResourcePolicyJson();
        else if (this == InvalidPrincipal) onInvalidPrincipal();
        else if (this == UnsupportedActionInResourcePolicy) onUnsupportedActionInResourcePolicy();
        else if (this == UnsupportedPolicyTypeInResourcePolicy) onUnsupportedPolicyTypeInResourcePolicy();
        else if (this == UnsupportedResourceInResourcePolicy) onUnsupportedResourceInResourcePolicy();
        else if (this == NonDetachablePolicy) onNonDetachablePolicy();
        else if (this == CallerRequiredFieldMissing) onCallerRequiredFieldMissing();
        else if (this == UnsupportedActionInResponsibilityTransfer) onUnsupportedActionInResponsibilityTransfer();
        else if (this == StartDateNotBeginningOfMonth) onStartDateNotBeginningOfMonth();
        else if (this == StartDateNotBeginningOfDay) onStartDateNotBeginningOfDay();
        else if (this == StartDateTooEarly) onStartDateTooEarly();
        else if (this == StartDateTooLate) onStartDateTooLate();
        else if (this == InvalidStartDate) onInvalidStartDate();
        else if (this == EndDateNotEndOfMonth) onEndDateNotEndOfMonth();
        else if (this == EndDateTooEarly) onEndDateTooEarly();
        else if (this == EndDateTooLate) onEndDateTooLate();
        else if (this == InvalidEndDate) onInvalidEndDate();
        else otherwise(Value);
    }
}
