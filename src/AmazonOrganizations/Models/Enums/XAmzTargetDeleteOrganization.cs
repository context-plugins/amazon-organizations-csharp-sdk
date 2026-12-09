using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteOrganization>))]
public sealed class XAmzTargetDeleteOrganization : OpenStringEnum<XAmzTargetDeleteOrganization>
{
    private XAmzTargetDeleteOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteOrganization AwsOrganizationsV20161128DeleteOrganization = new(
        "AWSOrganizationsV20161128.DeleteOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeleteOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DeleteOrganization => onAwsOrganizationsV20161128DeleteOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeleteOrganization, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DeleteOrganization) onAwsOrganizationsV20161128DeleteOrganization();
        else otherwise(Value);
    }
}
