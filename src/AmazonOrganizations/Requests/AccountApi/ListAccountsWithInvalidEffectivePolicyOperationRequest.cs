using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the ListAccountsWithInvalidEffectivePolicy operation.
/// </summary>
public sealed record ListAccountsWithInvalidEffectivePolicyOperationRequest
{
    public required XAmzTargetListAccountsWithInvalidEffectivePolicy XAmzTarget { get; init; }
}
