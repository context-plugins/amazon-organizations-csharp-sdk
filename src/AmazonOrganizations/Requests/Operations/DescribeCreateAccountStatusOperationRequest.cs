using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCreateAccountStatus operation.
/// </summary>
public sealed record DescribeCreateAccountStatusOperationRequest
{
    public required XAmzTargetDescribeCreateAccountStatus XAmzTarget { get; init; }
}
