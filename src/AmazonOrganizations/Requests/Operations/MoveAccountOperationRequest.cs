using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the MoveAccount operation.
/// </summary>
public sealed record MoveAccountOperationRequest
{
    public required XAmzTargetMoveAccount XAmzTarget { get; init; }
}
