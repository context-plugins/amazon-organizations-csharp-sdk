using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.HandshakeApi;

/// <summary>
/// The inputs of the DescribeHandshake operation.
/// </summary>
public sealed record DescribeHandshakeOperationRequest
{
    public required XAmzTargetDescribeHandshake XAmzTarget { get; init; }
}
