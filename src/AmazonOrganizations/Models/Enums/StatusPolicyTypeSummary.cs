using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The status of the policy type as it relates to the associated root. To attach a policy of the specified type to a root or to an OU or account in that root, it must be available in the organization and enabled for that root.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPolicyTypeSummary>))]
public sealed class StatusPolicyTypeSummary : OpenStringEnum<StatusPolicyTypeSummary>
{
    private StatusPolicyTypeSummary(string value) : base(value)
    {
    }

    public static readonly StatusPolicyTypeSummary Enabled = new("ENABLED");

    public static readonly StatusPolicyTypeSummary PendingEnable = new("PENDING_ENABLE");

    public static readonly StatusPolicyTypeSummary PendingDisable = new("PENDING_DISABLE");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onPendingEnable,
        Func<TResult> onPendingDisable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == PendingEnable => onPendingEnable(),
            _ when this == PendingDisable => onPendingDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onPendingEnable, Action onPendingDisable, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == PendingEnable) onPendingEnable();
        else if (this == PendingDisable) onPendingDisable();
        else otherwise(Value);
    }
}
