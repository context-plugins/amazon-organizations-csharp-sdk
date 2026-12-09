using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListHandshakesForOrganization>))]
public sealed class XAmzTargetListHandshakesForOrganization : OpenStringEnum<XAmzTargetListHandshakesForOrganization>
{
    private XAmzTargetListHandshakesForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListHandshakesForOrganization AwsOrganizationsV20161128ListHandshakesForOrganization = new(
        "AWSOrganizationsV20161128.ListHandshakesForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListHandshakesForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListHandshakesForOrganization => onAwsOrganizationsV20161128ListHandshakesForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListHandshakesForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListHandshakesForOrganization) onAwsOrganizationsV20161128ListHandshakesForOrganization();
        else otherwise(Value);
    }
}
