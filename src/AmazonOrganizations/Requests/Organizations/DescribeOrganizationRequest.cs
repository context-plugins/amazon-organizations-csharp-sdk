using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Organizations;

/// <summary>
/// The inputs of the DescribeOrganization operation.
/// </summary>
public sealed record DescribeOrganizationRequest
{
    public required XAmzTargetDescribeOrganization XAmzTarget { get; init; }
}
