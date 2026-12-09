using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Extensions;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record UntagResourceRequest
{
    /// <summary>
    /// The ID of the resource to remove a tag from. You can specify any of the following taggable resources. Amazon Web Services account – specify the account ID number. Organizational unit – specify the OU ID that begins with ou- and looks similar to: ou-1a2b-34uvwxyz Root – specify the root ID that begins with r- and looks similar to: r-1a2b Policy – specify the policy ID that begins with p- andlooks similar to: p-12abcdefg3
    /// </summary>
    [JsonPropertyName("ResourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of keys for tags to remove from the specified resource.
    /// </summary>
    [JsonPropertyName("TagKeys")]
    public required IReadOnlyList<string> TagKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UntagResourceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceId.ValueEquals(other.ResourceId)
            && TagKeys.ValueEquals(other.TagKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceId);
        hash.AddValue(TagKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
