using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.OrganizationalUnitApi;

/// <summary>
/// The inputs of the DescribeOrganizationalUnit operation.
/// </summary>
public sealed record DescribeOrganizationalUnitOperationRequest
{
    public required XAmzTargetDescribeOrganizationalUnit XAmzTarget { get; init; }
}
