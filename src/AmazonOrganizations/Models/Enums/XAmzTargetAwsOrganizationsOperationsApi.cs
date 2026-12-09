using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsOperationsApi>))]
public sealed class XAmzTargetAwsOrganizationsOperationsApi : OpenStringEnum<XAmzTargetAwsOrganizationsOperationsApi>
{
    private XAmzTargetAwsOrganizationsOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsOperationsApi AwsOrganizationsV20161128CloseAccount = new(
        "AWSOrganizationsV20161128.CloseAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CloseAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128CloseAccount => onAwsOrganizationsV20161128CloseAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CloseAccount, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CloseAccount) onAwsOrganizationsV20161128CloseAccount();
        else otherwise(Value);
    }
}
