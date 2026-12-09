using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTargetsForPolicy>))]
public sealed class XAmzTargetListTargetsForPolicy : OpenStringEnum<XAmzTargetListTargetsForPolicy>
{
    private XAmzTargetListTargetsForPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTargetsForPolicy AwsOrganizationsV20161128ListTargetsForPolicy = new(
        "AWSOrganizationsV20161128.ListTargetsForPolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListTargetsForPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListTargetsForPolicy => onAwsOrganizationsV20161128ListTargetsForPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListTargetsForPolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListTargetsForPolicy) onAwsOrganizationsV20161128ListTargetsForPolicy();
        else otherwise(Value);
    }
}
