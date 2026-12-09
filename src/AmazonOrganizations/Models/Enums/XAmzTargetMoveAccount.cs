using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMoveAccount>))]
public sealed class XAmzTargetMoveAccount : OpenStringEnum<XAmzTargetMoveAccount>
{
    private XAmzTargetMoveAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMoveAccount AwsOrganizationsV20161128MoveAccount = new(
        "AWSOrganizationsV20161128.MoveAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128MoveAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128MoveAccount => onAwsOrganizationsV20161128MoveAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128MoveAccount, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128MoveAccount) onAwsOrganizationsV20161128MoveAccount();
        else otherwise(Value);
    }
}
