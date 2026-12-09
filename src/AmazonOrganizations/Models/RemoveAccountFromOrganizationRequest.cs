using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record RemoveAccountFromOrganizationRequest
{
    /// <summary>
    /// ID for the member account that you want to remove from the organization. The regex pattern for an account ID string requires exactly 12 digits.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
