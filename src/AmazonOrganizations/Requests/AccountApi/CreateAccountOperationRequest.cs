using AmazonOrganizations.Models.Enums;

namespace AmazonOrganizations.Requests.AccountApi;

/// <summary>
/// The inputs of the CreateAccount operation.
/// </summary>
public sealed record CreateAccountOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
