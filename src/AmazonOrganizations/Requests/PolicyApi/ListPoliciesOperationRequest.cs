using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the ListPolicies operation.
/// </summary>
public sealed record ListPoliciesOperationRequest
{
    public required XAmzTargetListPolicies XAmzTarget { get; init; }
}
