using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Specifies the functionality that currently is available to the organization. If set to "ALL", then all features are enabled and policies can be applied to accounts in the organization. If set to "CONSOLIDATED_BILLING", then only consolidated billing functionality is available. For more information, see Enabling all features in your organization in the Organizations User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureSetOrganization>))]
public sealed class FeatureSetOrganization : OpenStringEnum<FeatureSetOrganization>
{
    private FeatureSetOrganization(string value) : base(value)
    {
    }

    public static readonly FeatureSetOrganization All = new("ALL");

    public static readonly FeatureSetOrganization ConsolidatedBilling = new("CONSOLIDATED_BILLING");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onConsolidatedBilling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == ConsolidatedBilling => onConsolidatedBilling(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onConsolidatedBilling, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == ConsolidatedBilling) onConsolidatedBilling();
        else otherwise(Value);
    }
}
