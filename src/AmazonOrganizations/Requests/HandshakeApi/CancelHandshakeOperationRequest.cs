using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.HandshakeApi;

/// <summary>
/// The inputs of the CancelHandshake operation.
/// </summary>
public sealed record CancelHandshakeOperationRequest
{
    public required XAmzTargetCancelHandshake XAmzTarget { get; init; }
}
