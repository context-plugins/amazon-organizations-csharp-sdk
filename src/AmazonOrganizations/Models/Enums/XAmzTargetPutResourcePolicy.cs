using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourcePolicy>))]
public sealed class XAmzTargetPutResourcePolicy : OpenStringEnum<XAmzTargetPutResourcePolicy>
{
    private XAmzTargetPutResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourcePolicy AwsOrganizationsV20161128PutResourcePolicy = new(
        "AWSOrganizationsV20161128.PutResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128PutResourcePolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128PutResourcePolicy => onAwsOrganizationsV20161128PutResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128PutResourcePolicy, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128PutResourcePolicy) onAwsOrganizationsV20161128PutResourcePolicy();
        else otherwise(Value);
    }
}
