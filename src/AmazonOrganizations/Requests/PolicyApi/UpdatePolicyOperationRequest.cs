using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the UpdatePolicy operation.
/// </summary>
public sealed record UpdatePolicyOperationRequest
{
    public required XAmzTargetUpdatePolicy XAmzTarget { get; init; }
}
