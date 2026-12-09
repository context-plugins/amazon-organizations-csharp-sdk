using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the CreatePolicy operation.
/// </summary>
public sealed record CreatePolicyOperationRequest
{
    public required XAmzTargetCreatePolicy XAmzTarget { get; init; }
}
