using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsOrganizationsV20161128UntagResource = new(
        "AWSOrganizationsV20161128.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128UntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128UntagResource => onAwsOrganizationsV20161128UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128UntagResource, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128UntagResource) onAwsOrganizationsV20161128UntagResource();
        else otherwise(Value);
    }
}
