using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveAccountFromOrganization>))]
public sealed class XAmzTargetRemoveAccountFromOrganization : OpenStringEnum<XAmzTargetRemoveAccountFromOrganization>
{
    private XAmzTargetRemoveAccountFromOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveAccountFromOrganization AwsOrganizationsV20161128RemoveAccountFromOrganization = new(
        "AWSOrganizationsV20161128.RemoveAccountFromOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128RemoveAccountFromOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128RemoveAccountFromOrganization => onAwsOrganizationsV20161128RemoveAccountFromOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128RemoveAccountFromOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128RemoveAccountFromOrganization) onAwsOrganizationsV20161128RemoveAccountFromOrganization();
        else otherwise(Value);
    }
}
