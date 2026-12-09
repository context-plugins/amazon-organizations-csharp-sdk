using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the DeclineHandshake operation.
/// </summary>
public sealed record DeclineHandshakeOperationRequest
{
    public required XAmzTargetDeclineHandshake XAmzTarget { get; init; }
}
