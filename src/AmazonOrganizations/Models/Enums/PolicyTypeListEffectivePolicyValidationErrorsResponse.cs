using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The specified policy type. One of the following values: DECLARATIVE_POLICY_EC2 BACKUP_POLICY TAG_POLICY CHATBOT_POLICY AISERVICES_OPT_OUT_POLICY SECURITYHUB_POLICY UPGRADE_ROLLOUT_POLICY INSPECTOR_POLICY BEDROCK_POLICY S3_POLICY NETWORK_SECURITY_DIRECTOR_POLICY GUARDDUTY_POLICY
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTypeListEffectivePolicyValidationErrorsResponse>))]
public sealed class PolicyTypeListEffectivePolicyValidationErrorsResponse : OpenStringEnum<PolicyTypeListEffectivePolicyValidationErrorsResponse>
{
    private PolicyTypeListEffectivePolicyValidationErrorsResponse(string value) : base(value)
    {
    }

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse TagPolicy = new("TAG_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse BackupPolicy = new("BACKUP_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse AiservicesOptOutPolicy = new(
        "AISERVICES_OPT_OUT_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse ChatbotPolicy = new("CHATBOT_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse DeclarativePolicyEc2 = new(
        "DECLARATIVE_POLICY_EC2");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse SecurityhubPolicy = new(
        "SECURITYHUB_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse InspectorPolicy = new(
        "INSPECTOR_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse UpgradeRolloutPolicy = new(
        "UPGRADE_ROLLOUT_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse BedrockPolicy = new("BEDROCK_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse S3Policy = new("S3_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse NetworkSecurityDirectorPolicy = new(
        "NETWORK_SECURITY_DIRECTOR_POLICY");

    public static readonly PolicyTypeListEffectivePolicyValidationErrorsResponse GuarddutyPolicy = new(
        "GUARDDUTY_POLICY");

    public TResult Match<TResult>(Func<TResult> onTagPolicy,
        Func<TResult> onBackupPolicy,
        Func<TResult> onAiservicesOptOutPolicy,
        Func<TResult> onChatbotPolicy,
        Func<TResult> onDeclarativePolicyEc2,
        Func<TResult> onSecurityhubPolicy,
        Func<TResult> onInspectorPolicy,
        Func<TResult> onUpgradeRolloutPolicy,
        Func<TResult> onBedrockPolicy,
        Func<TResult> onS3Policy,
        Func<TResult> onNetworkSecurityDirectorPolicy,
        Func<TResult> onGuarddutyPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TagPolicy => onTagPolicy(),
            _ when this == BackupPolicy => onBackupPolicy(),
            _ when this == AiservicesOptOutPolicy => onAiservicesOptOutPolicy(),
            _ when this == ChatbotPolicy => onChatbotPolicy(),
            _ when this == DeclarativePolicyEc2 => onDeclarativePolicyEc2(),
            _ when this == SecurityhubPolicy => onSecurityhubPolicy(),
            _ when this == InspectorPolicy => onInspectorPolicy(),
            _ when this == UpgradeRolloutPolicy => onUpgradeRolloutPolicy(),
            _ when this == BedrockPolicy => onBedrockPolicy(),
            _ when this == S3Policy => onS3Policy(),
            _ when this == NetworkSecurityDirectorPolicy => onNetworkSecurityDirectorPolicy(),
            _ when this == GuarddutyPolicy => onGuarddutyPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onTagPolicy,
        Action onBackupPolicy,
        Action onAiservicesOptOutPolicy,
        Action onChatbotPolicy,
        Action onDeclarativePolicyEc2,
        Action onSecurityhubPolicy,
        Action onInspectorPolicy,
        Action onUpgradeRolloutPolicy,
        Action onBedrockPolicy,
        Action onS3Policy,
        Action onNetworkSecurityDirectorPolicy,
        Action onGuarddutyPolicy,
        Action<string> otherwise)
    {
        if (this == TagPolicy) onTagPolicy();
        else if (this == BackupPolicy) onBackupPolicy();
        else if (this == AiservicesOptOutPolicy) onAiservicesOptOutPolicy();
        else if (this == ChatbotPolicy) onChatbotPolicy();
        else if (this == DeclarativePolicyEc2) onDeclarativePolicyEc2();
        else if (this == SecurityhubPolicy) onSecurityhubPolicy();
        else if (this == InspectorPolicy) onInspectorPolicy();
        else if (this == UpgradeRolloutPolicy) onUpgradeRolloutPolicy();
        else if (this == BedrockPolicy) onBedrockPolicy();
        else if (this == S3Policy) onS3Policy();
        else if (this == NetworkSecurityDirectorPolicy) onNetworkSecurityDirectorPolicy();
        else if (this == GuarddutyPolicy) onGuarddutyPolicy();
        else otherwise(Value);
    }
}
