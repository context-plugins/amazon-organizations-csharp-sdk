using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the ListEffectivePolicyValidationErrors operation.
/// </summary>
public sealed record ListEffectivePolicyValidationErrorsOperationRequest
{
    public required XAmzTargetListEffectivePolicyValidationErrors XAmzTarget { get; init; }
}
