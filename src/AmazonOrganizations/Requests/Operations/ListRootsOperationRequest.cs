using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListRoots operation.
/// </summary>
public sealed record ListRootsOperationRequest
{
    public required XAmzTargetListRoots XAmzTarget { get; init; }
}
