using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record DescribeOrganizationalUnitResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnit")]
    public OrganizationalUnit? OrganizationalUnit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
