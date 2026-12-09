using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the DescribeResourcePolicy operation.
/// </summary>
public sealed record DescribeResourcePolicyRequest
{
    public required XAmzTargetDescribeResourcePolicy XAmzTarget { get; init; }
}
