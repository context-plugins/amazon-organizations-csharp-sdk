using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListTargetsForPolicy operation.
/// </summary>
public sealed record ListTargetsForPolicyOperationRequest
{
    public required XAmzTargetListTargetsForPolicy XAmzTarget { get; init; }
}
