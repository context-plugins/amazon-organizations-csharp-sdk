using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.HandshakeApi;

/// <summary>
/// The inputs of the AcceptHandshake operation.
/// </summary>
public sealed record AcceptHandshakeOperationRequest
{
    public required XAmzTargetAwsOrganizationsHandshakeApi XAmzTarget { get; init; }
}
