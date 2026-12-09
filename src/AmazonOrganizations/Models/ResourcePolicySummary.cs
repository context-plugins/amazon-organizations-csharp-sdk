using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record ResourcePolicySummary
{
    /// <summary>
    /// The unique identifier (ID) of the resource policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
