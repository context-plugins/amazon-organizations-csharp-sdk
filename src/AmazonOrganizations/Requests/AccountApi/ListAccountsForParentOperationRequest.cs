using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the ListAccountsForParent operation.
/// </summary>
public sealed record ListAccountsForParentOperationRequest
{
    public required XAmzTargetListAccountsForParent XAmzTarget { get; init; }
}
