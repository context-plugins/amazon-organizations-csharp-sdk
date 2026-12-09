using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsOrganizationalUnitApi>))]
public sealed class XAmzTargetAwsOrganizationsOrganizationalUnitApi : OpenStringEnum<XAmzTargetAwsOrganizationsOrganizationalUnitApi>
{
    private XAmzTargetAwsOrganizationsOrganizationalUnitApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsOrganizationalUnitApi AwsOrganizationsV20161128CreateOrganizationalUnit = new(
        "AWSOrganizationsV20161128.CreateOrganizationalUnit");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CreateOrganizationalUnit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128CreateOrganizationalUnit => onAwsOrganizationsV20161128CreateOrganizationalUnit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CreateOrganizationalUnit, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128CreateOrganizationalUnit) onAwsOrganizationsV20161128CreateOrganizationalUnit();
        else otherwise(Value);
    }
}
