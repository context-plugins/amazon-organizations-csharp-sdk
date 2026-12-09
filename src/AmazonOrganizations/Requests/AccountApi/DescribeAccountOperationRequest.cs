using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the DescribeAccount operation.
/// </summary>
public sealed record DescribeAccountOperationRequest
{
    public required XAmzTargetDescribeAccount XAmzTarget { get; init; }
}
