using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDelegatedAdministrators>))]
public sealed class XAmzTargetListDelegatedAdministrators : OpenStringEnum<XAmzTargetListDelegatedAdministrators>
{
    private XAmzTargetListDelegatedAdministrators(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDelegatedAdministrators AwsOrganizationsV20161128ListDelegatedAdministrators = new(
        "AWSOrganizationsV20161128.ListDelegatedAdministrators");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128ListDelegatedAdministrators,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsOrganizationsV20161128ListDelegatedAdministrators => onAwsOrganizationsV20161128ListDelegatedAdministrators(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128ListDelegatedAdministrators, Action<string> otherwise)
    {
        if (this ==
            AwsOrganizationsV20161128ListDelegatedAdministrators) onAwsOrganizationsV20161128ListDelegatedAdministrators();
        else otherwise(Value);
    }
}
