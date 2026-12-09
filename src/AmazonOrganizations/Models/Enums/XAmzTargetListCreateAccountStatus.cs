using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCreateAccountStatus>))]
public sealed class XAmzTargetListCreateAccountStatus : OpenStringEnum<XAmzTargetListCreateAccountStatus>
{
    private XAmzTargetListCreateAccountStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCreateAccountStatus AwsOrganizationsV20161128ListCreateAccountStatus = new(
        "AWSOrganizationsV20161128.ListCreateAccountStatus");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListCreateAccountStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListCreateAccountStatus => onAwsOrganizationsV20161128ListCreateAccountStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListCreateAccountStatus, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListCreateAccountStatus) onAwsOrganizationsV20161128ListCreateAccountStatus();
        else otherwise(Value);
    }
}
