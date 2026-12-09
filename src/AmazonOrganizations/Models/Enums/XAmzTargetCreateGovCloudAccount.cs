using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGovCloudAccount>))]
public sealed class XAmzTargetCreateGovCloudAccount : OpenStringEnum<XAmzTargetCreateGovCloudAccount>
{
    private XAmzTargetCreateGovCloudAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGovCloudAccount AwsOrganizationsV20161128CreateGovCloudAccount = new(
        "AWSOrganizationsV20161128.CreateGovCloudAccount");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CreateGovCloudAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128CreateGovCloudAccount => onAwsOrganizationsV20161128CreateGovCloudAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CreateGovCloudAccount, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CreateGovCloudAccount) onAwsOrganizationsV20161128CreateGovCloudAccount();
        else otherwise(Value);
    }
}
