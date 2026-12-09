using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the DetachPolicy operation.
/// </summary>
public sealed record DetachPolicyOperationRequest
{
    public required XAmzTargetDetachPolicy XAmzTarget { get; init; }
}
