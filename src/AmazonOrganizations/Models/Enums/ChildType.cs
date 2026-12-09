using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// Filters the output to include only the specified child type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChildType>))]
public sealed class ChildType : OpenStringEnum<ChildType>
{
    private ChildType(string value) : base(value)
    {
    }

    public static readonly ChildType Account = new("ACCOUNT");

    public static readonly ChildType OrganizationalUnit = new("ORGANIZATIONAL_UNIT");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == OrganizationalUnit => onOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onOrganizationalUnit, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == OrganizationalUnit) onOrganizationalUnit();
        else otherwise(Value);
    }
}
