using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;
using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Models;

public record DescribeEffectivePolicyRequest
{
    /// <summary>
    /// The type of policy that you want information about. You can specify one of the following values: DECLARATIVE_POLICY_EC2 BACKUP_POLICY TAG_POLICY CHATBOT_POLICY AISERVICES_OPT_OUT_POLICY SECURITYHUB_POLICY UPGRADE_ROLLOUT_POLICY INSPECTOR_POLICY BEDROCK_POLICY S3_POLICY NETWORK_SECURITY_DIRECTOR_POLICY GUARDDUTY_POLICY
    /// </summary>
    [JsonPropertyName("PolicyType")]
    public required PolicyType PolicyType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When you're signed in as the management account, specify the ID of the account that you want details about. Specifying an organization root or organizational unit (OU) as the target is not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetId")]
    public string? TargetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
