using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRoots>))]
public sealed class XAmzTargetListRoots : OpenStringEnum<XAmzTargetListRoots>
{
    private XAmzTargetListRoots(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRoots AwsOrganizationsV20161128ListRoots = new(
        "AWSOrganizationsV20161128.ListRoots");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListRoots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128ListRoots => onAwsOrganizationsV20161128ListRoots(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListRoots, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListRoots) onAwsOrganizationsV20161128ListRoots();
        else otherwise(Value);
    }
}
