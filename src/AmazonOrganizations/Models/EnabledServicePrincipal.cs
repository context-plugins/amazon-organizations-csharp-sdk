using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record EnabledServicePrincipal
{
    /// <summary>
    /// The name of the service principal. This is typically in the form of a URL, such as: servicename.amazonaws.com.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServicePrincipal")]
    public string? ServicePrincipal { get; init; }

    /// <summary>
    /// The date that the service principal was enabled for integration with Organizations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateEnabled")]
    public DateTimeOffset? DateEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
