using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPoliciesForTarget>))]
public sealed class XAmzTargetListPoliciesForTarget : OpenStringEnum<XAmzTargetListPoliciesForTarget>
{
    private XAmzTargetListPoliciesForTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPoliciesForTarget AwsOrganizationsV20161128ListPoliciesForTarget = new(
        "AWSOrganizationsV20161128.ListPoliciesForTarget");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListPoliciesForTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListPoliciesForTarget => onAwsOrganizationsV20161128ListPoliciesForTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListPoliciesForTarget, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListPoliciesForTarget) onAwsOrganizationsV20161128ListPoliciesForTarget();
        else otherwise(Value);
    }
}
