using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Extensions;
using AmazonOrganizations.Core.Models;

namespace AmazonOrganizations.Models;

public record InviteOrganizationToTransferResponsibilityRequest
{
    /// <summary>
    /// The type of responsibility you want to designate to your organization. Currently, only BILLING is supported.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "BILLING";

    [JsonPropertyName("Target")]
    public required HandshakePartyAwsOrganizationsOperationsApi Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional information that you want to include in the invitation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// Timestamp when the recipient will begin managing the specified responsibilities.
    /// </summary>
    [JsonPropertyName("StartTimestamp")]
    public required DateTimeOffset StartTimestamp { get; init; }

    /// <summary>
    /// Name you want to assign to the transfer.
    /// </summary>
    [JsonPropertyName("SourceName")]
    public required string SourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of tags that you want to attach to the transfer. For each tag in the list, you must specify both a tag key and a value. You can set the value to an empty string, but you can't set it to null. For more information about tagging, see Tagging Organizations resources in the Organizations User Guide. Any tags in the request are checked for compliance with any applicable tag policies when the request is made. The request is rejected if the tags in the request don't match the requirements of the policy at that time. Tag policy compliance is not checked again when the invitation is accepted and
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InviteOrganizationToTransferResponsibilityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Target.ValueEquals(other.Target)
            && Notes.ValueEquals(other.Notes)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && SourceName.ValueEquals(other.SourceName)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Target);
        hash.AddValue(Notes);
        hash.AddValue(StartTimestamp);
        hash.AddValue(SourceName);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
