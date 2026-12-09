using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.Operations;

/// <summary>
/// The inputs of the EnablePolicyType operation.
/// </summary>
public sealed record EnablePolicyTypeOperationRequest
{
    public required XAmzTargetEnablePolicyType XAmzTarget { get; init; }
}
