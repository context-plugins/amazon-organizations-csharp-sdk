using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAwsServiceAccessForOrganization>))]
public sealed class XAmzTargetListAwsServiceAccessForOrganization : OpenStringEnum<XAmzTargetListAwsServiceAccessForOrganization>
{
    private XAmzTargetListAwsServiceAccessForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAwsServiceAccessForOrganization AwsOrganizationsV20161128ListAwsServiceAccessForOrganization = new(
        "AWSOrganizationsV20161128.ListAWSServiceAccessForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListAwsServiceAccessForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListAwsServiceAccessForOrganization => onAwsOrganizationsV20161128ListAwsServiceAccessForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListAwsServiceAccessForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListAwsServiceAccessForOrganization) onAwsOrganizationsV20161128ListAwsServiceAccessForOrganization();
        else otherwise(Value);
    }
}
