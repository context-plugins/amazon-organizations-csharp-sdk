using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCancelHandshake>))]
public sealed class XAmzTargetCancelHandshake : OpenStringEnum<XAmzTargetCancelHandshake>
{
    private XAmzTargetCancelHandshake(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCancelHandshake AwsOrganizationsV20161128CancelHandshake = new(
        "AWSOrganizationsV20161128.CancelHandshake");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128CancelHandshake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128CancelHandshake => onAwsOrganizationsV20161128CancelHandshake(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128CancelHandshake, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128CancelHandshake) onAwsOrganizationsV20161128CancelHandshake();
        else otherwise(Value);
    }
}
