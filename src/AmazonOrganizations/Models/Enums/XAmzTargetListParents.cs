using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListParents>))]
public sealed class XAmzTargetListParents : OpenStringEnum<XAmzTargetListParents>
{
    private XAmzTargetListParents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListParents AwsOrganizationsV20161128ListParents = new(
        "AWSOrganizationsV20161128.ListParents");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListParents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128ListParents => onAwsOrganizationsV20161128ListParents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListParents, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128ListParents) onAwsOrganizationsV20161128ListParents();
        else otherwise(Value);
    }
}
