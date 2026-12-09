using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of the parent entity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeParent>))]
public sealed class TypeParent : OpenStringEnum<TypeParent>
{
    private TypeParent(string value) : base(value)
    {
    }

    public static readonly TypeParent Root = new("ROOT");

    public static readonly TypeParent OrganizationalUnit = new("ORGANIZATIONAL_UNIT");

    public TResult Match<TResult>(Func<TResult> onRoot,
        Func<TResult> onOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Root => onRoot(),
            _ when this == OrganizationalUnit => onOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onRoot, Action onOrganizationalUnit, Action<string> otherwise)
    {
        if (this == Root) onRoot();
        else if (this == OrganizationalUnit) onOrganizationalUnit();
        else otherwise(Value);
    }
}
