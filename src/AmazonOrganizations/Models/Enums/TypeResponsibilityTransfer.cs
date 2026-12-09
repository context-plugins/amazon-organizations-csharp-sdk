using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of transfer. Currently, only BILLING is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeResponsibilityTransfer>))]
public sealed class TypeResponsibilityTransfer : OpenStringEnum<TypeResponsibilityTransfer>
{
    private TypeResponsibilityTransfer(string value) : base(value)
    {
    }

    public static readonly TypeResponsibilityTransfer Billing = new("BILLING");

    public TResult Match<TResult>(Func<TResult> onBilling, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Billing => onBilling(),
            _ => otherwise(Value)
        };

    public void Match(Action onBilling, Action<string> otherwise)
    {
        if (this == Billing) onBilling();
        else otherwise(Value);
    }
}
