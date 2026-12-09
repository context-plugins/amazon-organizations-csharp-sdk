using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListOrganizationalUnitsForParent>))]
public sealed class XAmzTargetListOrganizationalUnitsForParent : OpenStringEnum<XAmzTargetListOrganizationalUnitsForParent>
{
    private XAmzTargetListOrganizationalUnitsForParent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListOrganizationalUnitsForParent AwsOrganizationsV20161128ListOrganizationalUnitsForParent = new(
        "AWSOrganizationsV20161128.ListOrganizationalUnitsForParent");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListOrganizationalUnitsForParent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListOrganizationalUnitsForParent => onAwsOrganizationsV20161128ListOrganizationalUnitsForParent(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListOrganizationalUnitsForParent, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListOrganizationalUnitsForParent) onAwsOrganizationsV20161128ListOrganizationalUnitsForParent();
        else otherwise(Value);
    }
}
