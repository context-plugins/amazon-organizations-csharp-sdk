using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the DescribeResponsibilityTransfer operation.
/// </summary>
public sealed record DescribeResponsibilityTransferOperationRequest
{
    public required XAmzTargetDescribeResponsibilityTransfer XAmzTarget { get; init; }
}
