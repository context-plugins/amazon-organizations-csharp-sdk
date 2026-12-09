using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.HandshakeApi;

/// <summary>
/// The inputs of the ListHandshakesForOrganization operation.
/// </summary>
public sealed record ListHandshakesForOrganizationOperationRequest
{
    public required XAmzTargetListHandshakesForOrganization XAmzTarget { get; init; }
}
