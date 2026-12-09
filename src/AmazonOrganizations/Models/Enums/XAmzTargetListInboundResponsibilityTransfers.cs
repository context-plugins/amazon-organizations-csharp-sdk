using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInboundResponsibilityTransfers>))]
public sealed class XAmzTargetListInboundResponsibilityTransfers : OpenStringEnum<XAmzTargetListInboundResponsibilityTransfers>
{
    private XAmzTargetListInboundResponsibilityTransfers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInboundResponsibilityTransfers AwsOrganizationsV20161128ListInboundResponsibilityTransfers = new(
        "AWSOrganizationsV20161128.ListInboundResponsibilityTransfers");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListInboundResponsibilityTransfers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListInboundResponsibilityTransfers => onAwsOrganizationsV20161128ListInboundResponsibilityTransfers(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListInboundResponsibilityTransfers, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListInboundResponsibilityTransfers) onAwsOrganizationsV20161128ListInboundResponsibilityTransfers();
        else otherwise(Value);
    }
}
