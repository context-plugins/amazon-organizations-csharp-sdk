using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsOrganizationsV20161128CreateAccount = new(
        "AWSOrganizationsV20161128.CreateAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CreateAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128CreateAccount => onAwsOrganizationsV20161128CreateAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CreateAccount, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CreateAccount) onAwsOrganizationsV20161128CreateAccount();
        else otherwise(Value);
    }
}
