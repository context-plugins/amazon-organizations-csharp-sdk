using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPolicies>))]
public sealed class XAmzTargetListPolicies : OpenStringEnum<XAmzTargetListPolicies>
{
    private XAmzTargetListPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPolicies AwsOrganizationsV20161128ListPolicies = new(
        "AWSOrganizationsV20161128.ListPolicies");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128ListPolicies => onAwsOrganizationsV20161128ListPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListPolicies, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListPolicies) onAwsOrganizationsV20161128ListPolicies();
        else otherwise(Value);
    }
}
