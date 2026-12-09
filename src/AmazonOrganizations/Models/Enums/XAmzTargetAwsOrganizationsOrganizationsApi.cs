using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsOrganizationsApi>))]
public sealed class XAmzTargetAwsOrganizationsOrganizationsApi : OpenStringEnum<XAmzTargetAwsOrganizationsOrganizationsApi>
{
    private XAmzTargetAwsOrganizationsOrganizationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsOrganizationsApi AwsOrganizationsV20161128CreateOrganization = new(
        "AWSOrganizationsV20161128.CreateOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CreateOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128CreateOrganization => onAwsOrganizationsV20161128CreateOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CreateOrganization, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CreateOrganization) onAwsOrganizationsV20161128CreateOrganization();
        else otherwise(Value);
    }
}
