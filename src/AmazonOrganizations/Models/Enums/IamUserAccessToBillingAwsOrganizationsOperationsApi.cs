using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

/// <summary>
/// If set to ALLOW, the new linked account in the commercial Region enables IAM users to access account billing information if they have the required permissions. If set to DENY, only the root user of the new account can access account billing information. For more information, see About IAM access to the Billing and Cost Management console in the Amazon Web Services Billing and Cost Management User Guide. If you don't specify this parameter, the value defaults to ALLOW, and IAM users and roles with the required permissions can access billing information for the new account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IamUserAccessToBillingAwsOrganizationsOperationsApi>))]
public sealed class IamUserAccessToBillingAwsOrganizationsOperationsApi : OpenStringEnum<IamUserAccessToBillingAwsOrganizationsOperationsApi>
{
    private IamUserAccessToBillingAwsOrganizationsOperationsApi(string value) : base(value)
    {
    }

    public static readonly IamUserAccessToBillingAwsOrganizationsOperationsApi Allow = new("ALLOW");

    public static readonly IamUserAccessToBillingAwsOrganizationsOperationsApi Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onDeny, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
