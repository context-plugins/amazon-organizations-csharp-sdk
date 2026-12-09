using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;
using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Models;

public record DisablePolicyTypeRequest
{
    /// <summary>
    /// ID for the root in which you want to disable a policy type. You can get the ID from the ListRoots operation. The regex pattern for a root ID string requires "r-" followed by from 4 to 32 lowercase letters or digits.
    /// </summary>
    [JsonPropertyName("RootId")]
    public required string RootId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The policy type that you want to disable in this root. You can specify one of the following values: SERVICE_CONTROL_POLICY RESOURCE_CONTROL_POLICY DECLARATIVE_POLICY_EC2 BACKUP_POLICY TAG_POLICY CHATBOT_POLICY AISERVICES_OPT_OUT_POLICY SECURITYHUB_POLICY UPGRADE_ROLLOUT_POLICY INSPECTOR_POLICY BEDROCK_POLICY S3_POLICY NETWORK_SECURITY_DIRECTOR_POLICY GUARDDUTY_POLICY
    /// </summary>
    [JsonPropertyName("PolicyType")]
    public required PolicyTypeDisablePolicyTypeRequest PolicyType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
