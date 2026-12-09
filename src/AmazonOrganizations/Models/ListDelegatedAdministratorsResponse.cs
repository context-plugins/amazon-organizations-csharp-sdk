using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Extensions;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record ListDelegatedAdministratorsResponse
{
    /// <summary>
    /// The list of delegated administrators in your organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DelegatedAdministrators")]
    public IReadOnlyList<DelegatedAdministrator>? DelegatedAdministrators { get; init; }

    /// <summary>
    /// If present, indicates that more output is available than is included in the current response. Use this value in the NextToken request parameter in a subsequent call to the operation to get the next part of the output. You should repeat this until the NextToken response element comes back as null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDelegatedAdministratorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DelegatedAdministrators.ValueEquals(other.DelegatedAdministrators)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DelegatedAdministrators);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
