using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePolicy>))]
public sealed class XAmzTargetCreatePolicy : OpenStringEnum<XAmzTargetCreatePolicy>
{
    private XAmzTargetCreatePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePolicy AwsOrganizationsV20161128CreatePolicy = new(
        "AWSOrganizationsV20161128.CreatePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CreatePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128CreatePolicy => onAwsOrganizationsV20161128CreatePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CreatePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CreatePolicy) onAwsOrganizationsV20161128CreatePolicy();
        else otherwise(Value);
    }
}
