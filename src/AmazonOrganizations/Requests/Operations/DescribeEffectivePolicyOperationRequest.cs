using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEffectivePolicy operation.
/// </summary>
public sealed record DescribeEffectivePolicyOperationRequest
{
    public required XAmzTargetDescribeEffectivePolicy XAmzTarget { get; init; }
}
