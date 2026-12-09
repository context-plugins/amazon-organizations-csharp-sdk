using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateOrganizationalUnit>))]
public sealed class XAmzTargetUpdateOrganizationalUnit : OpenStringEnum<XAmzTargetUpdateOrganizationalUnit>
{
    private XAmzTargetUpdateOrganizationalUnit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateOrganizationalUnit AwsOrganizationsV20161128UpdateOrganizationalUnit = new(
        "AWSOrganizationsV20161128.UpdateOrganizationalUnit");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128UpdateOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128UpdateOrganizationalUnit => onAwsOrganizationsV20161128UpdateOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128UpdateOrganizationalUnit, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128UpdateOrganizationalUnit) onAwsOrganizationsV20161128UpdateOrganizationalUnit();
        else otherwise(Value);
    }
}
