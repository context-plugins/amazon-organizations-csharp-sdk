using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsOrganizationsHandshakeApi>))]
public sealed class XAmzTargetAwsOrganizationsHandshakeApi : OpenStringEnum<XAmzTargetAwsOrganizationsHandshakeApi>
{
    private XAmzTargetAwsOrganizationsHandshakeApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsOrganizationsHandshakeApi AwsOrganizationsV20161128AcceptHandshake = new(
        "AWSOrganizationsV20161128.AcceptHandshake");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128AcceptHandshake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128AcceptHandshake => onAwsOrganizationsV20161128AcceptHandshake(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128AcceptHandshake, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128AcceptHandshake) onAwsOrganizationsV20161128AcceptHandshake();
        else otherwise(Value);
    }
}
