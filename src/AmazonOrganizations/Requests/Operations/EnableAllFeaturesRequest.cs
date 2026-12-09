using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the EnableAllFeatures operation.
/// </summary>
public sealed record EnableAllFeaturesRequest
{
    public required XAmzTargetEnableAllFeatures XAmzTarget { get; init; }
}
