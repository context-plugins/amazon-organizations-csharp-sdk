using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.PolicyApi;

/// <summary>
/// The inputs of the DescribePolicy operation.
/// </summary>
public sealed record DescribePolicyOperationRequest
{
    public required XAmzTargetDescribePolicy XAmzTarget { get; init; }
}
