using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsOrganizationsV20161128TagResource = new(
        "AWSOrganizationsV20161128.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128TagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128TagResource => onAwsOrganizationsV20161128TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128TagResource, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128TagResource) onAwsOrganizationsV20161128TagResource();
        else otherwise(Value);
    }
}
