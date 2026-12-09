using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record TerminateResponsibilityTransferResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResponsibilityTransfer")]
    public ResponsibilityTransfer? ResponsibilityTransfer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
