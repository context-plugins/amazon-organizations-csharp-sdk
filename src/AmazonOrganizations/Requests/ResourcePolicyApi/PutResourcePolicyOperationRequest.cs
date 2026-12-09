using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.ResourcePolicyApi;

/// <summary>
/// The inputs of the PutResourcePolicy operation.
/// </summary>
public sealed record PutResourcePolicyOperationRequest
{
    public required XAmzTargetPutResourcePolicy XAmzTarget { get; init; }
}
