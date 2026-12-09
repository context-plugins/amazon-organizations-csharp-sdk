using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyOperationRequest
{
    public required XAmzTargetDeletePolicy XAmzTarget { get; init; }
}
