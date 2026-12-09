using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListChildren>))]
public sealed class XAmzTargetListChildren : OpenStringEnum<XAmzTargetListChildren>
{
    private XAmzTargetListChildren(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListChildren AwsOrganizationsV20161128ListChildren = new(
        "AWSOrganizationsV20161128.ListChildren");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListChildren,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128ListChildren => onAwsOrganizationsV20161128ListChildren(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListChildren, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListChildren) onAwsOrganizationsV20161128ListChildren();
        else otherwise(Value);
    }
}
