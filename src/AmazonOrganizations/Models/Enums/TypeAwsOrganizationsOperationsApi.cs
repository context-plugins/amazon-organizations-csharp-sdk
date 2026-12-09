using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of this child entity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsOrganizationsOperationsApi>))]
public sealed class TypeAwsOrganizationsOperationsApi : OpenStringEnum<TypeAwsOrganizationsOperationsApi>
{
    private TypeAwsOrganizationsOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsOrganizationsOperationsApi Account = new("ACCOUNT");

    public static readonly TypeAwsOrganizationsOperationsApi OrganizationalUnit = new("ORGANIZATIONAL_UNIT");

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
