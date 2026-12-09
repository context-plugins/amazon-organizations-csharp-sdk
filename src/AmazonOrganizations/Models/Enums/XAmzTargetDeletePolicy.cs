using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePolicy>))]
public sealed class XAmzTargetDeletePolicy : OpenStringEnum<XAmzTargetDeletePolicy>
{
    private XAmzTargetDeletePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePolicy AwsOrganizationsV20161128DeletePolicy = new(
        "AWSOrganizationsV20161128.DeletePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeletePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DeletePolicy => onAwsOrganizationsV20161128DeletePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeletePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DeletePolicy) onAwsOrganizationsV20161128DeletePolicy();
        else otherwise(Value);
    }
}
