using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDetachPolicy>))]
public sealed class XAmzTargetDetachPolicy : OpenStringEnum<XAmzTargetDetachPolicy>
{
    private XAmzTargetDetachPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDetachPolicy AwsOrganizationsV20161128DetachPolicy = new(
        "AWSOrganizationsV20161128.DetachPolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DetachPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DetachPolicy => onAwsOrganizationsV20161128DetachPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DetachPolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DetachPolicy) onAwsOrganizationsV20161128DetachPolicy();
        else otherwise(Value);
    }
}
