using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListChildren operation.
/// </summary>
public sealed record ListChildrenOperationRequest
{
    public required XAmzTargetListChildren XAmzTarget { get; init; }
}
