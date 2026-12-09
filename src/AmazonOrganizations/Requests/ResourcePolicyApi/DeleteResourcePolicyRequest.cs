using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the DeleteResourcePolicy operation.
/// </summary>
public sealed record DeleteResourcePolicyRequest
{
    public required XAmzTargetAwsOrganizationsResourcePolicyApi XAmzTarget { get; init; }
}
