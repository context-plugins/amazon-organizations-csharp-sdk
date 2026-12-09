using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the DisablePolicyType operation.
/// </summary>
public sealed record DisablePolicyTypeOperationRequest
{
    public required XAmzTargetDisablePolicyType XAmzTarget { get; init; }
}
