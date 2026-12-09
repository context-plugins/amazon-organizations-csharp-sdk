using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteOrganizationalUnit>))]
public sealed class XAmzTargetDeleteOrganizationalUnit : OpenStringEnum<XAmzTargetDeleteOrganizationalUnit>
{
    private XAmzTargetDeleteOrganizationalUnit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteOrganizationalUnit AwsOrganizationsV20161128DeleteOrganizationalUnit = new(
        "AWSOrganizationsV20161128.DeleteOrganizationalUnit");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeleteOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128DeleteOrganizationalUnit => onAwsOrganizationsV20161128DeleteOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeleteOrganizationalUnit, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128DeleteOrganizationalUnit) onAwsOrganizationsV20161128DeleteOrganizationalUnit();
        else otherwise(Value);
    }
}
