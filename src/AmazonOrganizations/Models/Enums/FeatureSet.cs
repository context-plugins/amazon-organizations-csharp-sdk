using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Specifies the feature set supported by the new organization. Each feature set supports different levels of functionality. CONSOLIDATED_BILLING: All member accounts have their bills consolidated to and paid by the management account. For more information, see Consolidated billing in the Organizations User Guide. The consolidated billing feature subset isn't available for organizations in the Amazon Web Services GovCloud (US) Region. ALL: In addition to all the features supported by the consolidated billing feature set, the management account can also apply any policy type to any member account
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeatureSet>))]
public sealed class FeatureSet : OpenStringEnum<FeatureSet>
{
    private FeatureSet(string value) : base(value)
    {
    }

    public static readonly FeatureSet All = new("ALL");

    public static readonly FeatureSet ConsolidatedBilling = new("CONSOLIDATED_BILLING");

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
