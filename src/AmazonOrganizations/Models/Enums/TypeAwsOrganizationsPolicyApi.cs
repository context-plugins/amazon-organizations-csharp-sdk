using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of policy to create. You can specify one of the following values: SERVICE_CONTROL_POLICY RESOURCE_CONTROL_POLICY DECLARATIVE_POLICY_EC2 BACKUP_POLICY TAG_POLICY CHATBOT_POLICY AISERVICES_OPT_OUT_POLICY SECURITYHUB_POLICY UPGRADE_ROLLOUT_POLICY INSPECTOR_POLICY BEDROCK_POLICY S3_POLICY NETWORK_SECURITY_DIRECTOR_POLICY GUARDDUTY_POLICY
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsOrganizationsPolicyApi>))]
public sealed class TypeAwsOrganizationsPolicyApi : OpenStringEnum<TypeAwsOrganizationsPolicyApi>
{
    private TypeAwsOrganizationsPolicyApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsOrganizationsPolicyApi ServiceControlPolicy = new("SERVICE_CONTROL_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi ResourceControlPolicy = new("RESOURCE_CONTROL_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi TagPolicy = new("TAG_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi BackupPolicy = new("BACKUP_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi AiservicesOptOutPolicy = new("AISERVICES_OPT_OUT_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi ChatbotPolicy = new("CHATBOT_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi DeclarativePolicyEc2 = new("DECLARATIVE_POLICY_EC2");

    public static readonly TypeAwsOrganizationsPolicyApi SecurityhubPolicy = new("SECURITYHUB_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi InspectorPolicy = new("INSPECTOR_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi UpgradeRolloutPolicy = new("UPGRADE_ROLLOUT_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi BedrockPolicy = new("BEDROCK_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi S3Policy = new("S3_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi NetworkSecurityDirectorPolicy = new(
        "NETWORK_SECURITY_DIRECTOR_POLICY");

    public static readonly TypeAwsOrganizationsPolicyApi GuarddutyPolicy = new("GUARDDUTY_POLICY");

    public TResult Match<TResult>(Func<TResult> onServiceControlPolicy,
        Func<TResult> onResourceControlPolicy,
        Func<TResult> onTagPolicy,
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
            _ when this == ServiceControlPolicy => onServiceControlPolicy(),
            _ when this == ResourceControlPolicy => onResourceControlPolicy(),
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

    public void Match(Action onServiceControlPolicy,
        Action onResourceControlPolicy,
        Action onTagPolicy,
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
        if (this == ServiceControlPolicy) onServiceControlPolicy();
        else if (this == ResourceControlPolicy) onResourceControlPolicy();
        else if (this == TagPolicy) onTagPolicy();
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
