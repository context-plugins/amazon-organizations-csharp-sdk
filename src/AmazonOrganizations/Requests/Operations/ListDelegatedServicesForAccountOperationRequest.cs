using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListDelegatedServicesForAccount operation.
/// </summary>
public sealed record ListDelegatedServicesForAccountOperationRequest
{
    public required XAmzTargetListDelegatedServicesForAccount XAmzTarget { get; init; }
}
