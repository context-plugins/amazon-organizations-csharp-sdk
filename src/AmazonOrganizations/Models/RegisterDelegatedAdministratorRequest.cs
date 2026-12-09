using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record RegisterDelegatedAdministratorRequest
{
    /// <summary>
    /// The account ID number of the member account in the organization to register as a delegated administrator.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The service principal of the Amazon Web Services service for which you want to make the member account a delegated administrator.
    /// </summary>
    [JsonPropertyName("ServicePrincipal")]
    public required string ServicePrincipal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
