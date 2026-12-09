using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the CreateGovCloudAccount operation.
/// </summary>
public sealed record CreateGovCloudAccountOperationRequest
{
    public required XAmzTargetCreateGovCloudAccount XAmzTarget { get; init; }
}
