using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record DescribeCreateAccountStatusResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateAccountStatus")]
    public CreateAccountStatus? CreateAccountStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
