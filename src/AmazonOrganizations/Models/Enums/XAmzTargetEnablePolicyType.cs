using System;
using System.Text.Json.Serialization;
using AmazonOrganizations.Core.Enum;

namespace AmazonOrganizations.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnablePolicyType>))]
public sealed class XAmzTargetEnablePolicyType : OpenStringEnum<XAmzTargetEnablePolicyType>
{
    private XAmzTargetEnablePolicyType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnablePolicyType AwsOrganizationsV20161128EnablePolicyType = new(
        "AWSOrganizationsV20161128.EnablePolicyType");

    public TResult Match<TResult>(Func<TResult> onAwsOrganizationsV20161128EnablePolicyType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOrganizationsV20161128EnablePolicyType => onAwsOrganizationsV20161128EnablePolicyType(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOrganizationsV20161128EnablePolicyType, Action<string> otherwise)
    {
        if (this == AwsOrganizationsV20161128EnablePolicyType) onAwsOrganizationsV20161128EnablePolicyType();
        else otherwise(Value);
    }
}
