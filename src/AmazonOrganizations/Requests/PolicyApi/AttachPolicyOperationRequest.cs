using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the AttachPolicy operation.
/// </summary>
public sealed record AttachPolicyOperationRequest
{
    public required XAmzTargetAwsOrganizationsPolicyApi XAmzTarget { get; init; }
}
