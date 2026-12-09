using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of the policy target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePolicyTargetSummary>))]
public sealed class TypePolicyTargetSummary : OpenStringEnum<TypePolicyTargetSummary>
{
    private TypePolicyTargetSummary(string value) : base(value)
    {
    }

    public static readonly TypePolicyTargetSummary Account = new("ACCOUNT");

    public static readonly TypePolicyTargetSummary OrganizationalUnit = new("ORGANIZATIONAL_UNIT");

    public static readonly TypePolicyTargetSummary Root = new("ROOT");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onOrganizationalUnit,
        Func<TResult> onRoot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == OrganizationalUnit => onOrganizationalUnit(),
            _ when this == Root => onRoot(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onOrganizationalUnit, Action onRoot, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == OrganizationalUnit) onOrganizationalUnit();
        else if (this == Root) onRoot();
        else otherwise(Value);
    }
}
