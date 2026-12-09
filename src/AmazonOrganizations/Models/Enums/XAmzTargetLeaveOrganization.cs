using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetLeaveOrganization>))]
public sealed class XAmzTargetLeaveOrganization : OpenStringEnum<XAmzTargetLeaveOrganization>
{
    private XAmzTargetLeaveOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetLeaveOrganization AwsOrganizationsV20161128LeaveOrganization = new(
        "AWSOrganizationsV20161128.LeaveOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128LeaveOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128LeaveOrganization => onAwsOrganizationsV20161128LeaveOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128LeaveOrganization, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128LeaveOrganization) onAwsOrganizationsV20161128LeaveOrganization();
        else otherwise(Value);
    }
}
