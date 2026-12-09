using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the ListAccounts operation.
/// </summary>
public sealed record ListAccountsOperationRequest
{
    public required XAmzTargetListAccounts XAmzTarget { get; init; }
}
