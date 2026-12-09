using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// The type of ID for the participant. ORGANIZATION is valid only in the response context (identifying the inviting organization). Valid input values for the Target parameter are ACCOUNT and EMAIL only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeHandshakeParty>))]
public sealed class TypeHandshakeParty : OpenStringEnum<TypeHandshakeParty>
{
    private TypeHandshakeParty(string value) : base(value)
    {
    }

    public static readonly TypeHandshakeParty Account = new("ACCOUNT");

    public static readonly TypeHandshakeParty Organization = new("ORGANIZATION");

    public static readonly TypeHandshakeParty Email = new("EMAIL");

    public TResult Match<TResult>(Func<TResult> onAccount,
        Func<TResult> onOrganization,
        Func<TResult> onEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Organization => onOrganization(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onOrganization, Action onEmail, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Organization) onOrganization();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
