using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AwsOrganizationsV20161128ListTagsForResource = new(
        "AWSOrganizationsV20161128.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListTagsForResource => onAwsOrganizationsV20161128ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListTagsForResource, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListTagsForResource) onAwsOrganizationsV20161128ListTagsForResource();
        else otherwise(Value);
    }
}
