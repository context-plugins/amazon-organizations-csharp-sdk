using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.HandshakeApi;

/// <summary>
/// The inputs of the ListHandshakesForAccount operation.
/// </summary>
public sealed record ListHandshakesForAccountOperationRequest
{
    public required XAmzTargetListHandshakesForAccount XAmzTarget { get; init; }
}
