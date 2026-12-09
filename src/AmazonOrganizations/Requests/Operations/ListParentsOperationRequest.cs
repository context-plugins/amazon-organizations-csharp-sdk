using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListParents operation.
/// </summary>
public sealed record ListParentsOperationRequest
{
    public required XAmzTargetListParents XAmzTarget { get; init; }
}
