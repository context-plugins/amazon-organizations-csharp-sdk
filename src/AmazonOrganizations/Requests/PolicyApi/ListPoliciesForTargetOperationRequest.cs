using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the ListPoliciesForTarget operation.
/// </summary>
public sealed record ListPoliciesForTargetOperationRequest
{
    public required XAmzTargetListPoliciesForTarget XAmzTarget { get; init; }
}
