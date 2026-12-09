using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListOutboundResponsibilityTransfers>))]
public sealed class XAmzTargetListOutboundResponsibilityTransfers : OpenStringEnum<XAmzTargetListOutboundResponsibilityTransfers>
{
    private XAmzTargetListOutboundResponsibilityTransfers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListOutboundResponsibilityTransfers AwsOrganizationsV20161128ListOutboundResponsibilityTransfers = new(
        "AWSOrganizationsV20161128.ListOutboundResponsibilityTransfers");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListOutboundResponsibilityTransfers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListOutboundResponsibilityTransfers => onAwsOrganizationsV20161128ListOutboundResponsibilityTransfers(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListOutboundResponsibilityTransfers, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListOutboundResponsibilityTransfers) onAwsOrganizationsV20161128ListOutboundResponsibilityTransfers();
        else otherwise(Value);
    }
}
