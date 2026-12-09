using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record CloseAccountRequest
{
    /// <summary>
    /// Retrieves the Amazon Web Services account Id for the current CloseAccount API request.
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
