using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInviteAccountToOrganization>))]
public sealed class XAmzTargetInviteAccountToOrganization : OpenStringEnum<XAmzTargetInviteAccountToOrganization>
{
    private XAmzTargetInviteAccountToOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInviteAccountToOrganization AwsOrganizationsV20161128InviteAccountToOrganization = new(
        "AWSOrganizationsV20161128.InviteAccountToOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128InviteAccountToOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128InviteAccountToOrganization => onAwsOrganizationsV20161128InviteAccountToOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128InviteAccountToOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128InviteAccountToOrganization) onAwsOrganizationsV20161128InviteAccountToOrganization();
        else otherwise(Value);
    }
}
