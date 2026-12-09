using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeclineHandshake>))]
public sealed class XAmzTargetDeclineHandshake : OpenStringEnum<XAmzTargetDeclineHandshake>
{
    private XAmzTargetDeclineHandshake(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeclineHandshake AwsOrganizationsV20161128DeclineHandshake = new(
        "AWSOrganizationsV20161128.DeclineHandshake");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128DeclineHandshake,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128DeclineHandshake => onAwsOrganizationsV20161128DeclineHandshake(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128DeclineHandshake, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128DeclineHandshake) onAwsOrganizationsV20161128DeclineHandshake();
        else otherwise(Value);
    }
}
