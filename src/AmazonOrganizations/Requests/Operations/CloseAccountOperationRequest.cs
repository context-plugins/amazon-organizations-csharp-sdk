using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the CloseAccount operation.
/// </summary>
public sealed record CloseAccountOperationRequest
{
    public required XAmzTargetAwsOrganizationsOperationsApi XAmzTarget { get; init; }
}
