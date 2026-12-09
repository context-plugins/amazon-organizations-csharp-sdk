<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonOrganizations/Api/Operations.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CloseAccount

- **Auth**: `options.Sigv4`
- **Signature**: `CloseAccount(CloseAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CloseAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CloseAccountOperationRequest` | `src/AmazonOrganizations/Requests/Operations/CloseAccountOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsOperationsApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsOperationsApi.cs` |
| `CloseAccountError` | `src/AmazonOrganizations/Errors/CloseAccountError.cs` |

### CreateGovCloudAccount

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGovCloudAccount(CreateGovCloudAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGovCloudAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGovCloudAccountOperationRequest` | `src/AmazonOrganizations/Requests/Operations/CreateGovCloudAccountOperationRequest.cs` |
| `XAmzTargetCreateGovCloudAccount` | `src/AmazonOrganizations/Models/Enums/XAmzTargetCreateGovCloudAccount.cs` |
| `CreateGovCloudAccountError` | `src/AmazonOrganizations/Errors/CreateGovCloudAccountError.cs` |

### DeclineHandshake

- **Auth**: `options.Sigv4`
- **Signature**: `DeclineHandshake(DeclineHandshakeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeclineHandshakeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeclineHandshakeOperationRequest` | `src/AmazonOrganizations/Requests/Operations/DeclineHandshakeOperationRequest.cs` |
| `XAmzTargetDeclineHandshake` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDeclineHandshake.cs` |
| `DeclineHandshakeError` | `src/AmazonOrganizations/Errors/DeclineHandshakeError.cs` |

### DescribeCreateAccountStatus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCreateAccountStatus(DescribeCreateAccountStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCreateAccountStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCreateAccountStatusOperationRequest` | `src/AmazonOrganizations/Requests/Operations/DescribeCreateAccountStatusOperationRequest.cs` |
| `XAmzTargetDescribeCreateAccountStatus` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeCreateAccountStatus.cs` |
| `DescribeCreateAccountStatusError` | `src/AmazonOrganizations/Errors/DescribeCreateAccountStatusError.cs` |

### DescribeEffectivePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEffectivePolicy(DescribeEffectivePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEffectivePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEffectivePolicyOperationRequest` | `src/AmazonOrganizations/Requests/Operations/DescribeEffectivePolicyOperationRequest.cs` |
| `XAmzTargetDescribeEffectivePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeEffectivePolicy.cs` |
| `DescribeEffectivePolicyError` | `src/AmazonOrganizations/Errors/DescribeEffectivePolicyError.cs` |

### DescribeResponsibilityTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResponsibilityTransfer(DescribeResponsibilityTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeResponsibilityTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResponsibilityTransferOperationRequest` | `src/AmazonOrganizations/Requests/Operations/DescribeResponsibilityTransferOperationRequest.cs` |
| `XAmzTargetDescribeResponsibilityTransfer` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeResponsibilityTransfer.cs` |
| `DescribeResponsibilityTransferError` | `src/AmazonOrganizations/Errors/DescribeResponsibilityTransferError.cs` |

### DisablePolicyType

- **Auth**: `options.Sigv4`
- **Signature**: `DisablePolicyType(DisablePolicyTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisablePolicyTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisablePolicyTypeOperationRequest` | `src/AmazonOrganizations/Requests/Operations/DisablePolicyTypeOperationRequest.cs` |
| `XAmzTargetDisablePolicyType` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDisablePolicyType.cs` |
| `DisablePolicyTypeError` | `src/AmazonOrganizations/Errors/DisablePolicyTypeError.cs` |

### EnableAllFeatures

- **Auth**: `options.Sigv4`
- **Signature**: `EnableAllFeatures(EnableAllFeaturesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableAllFeaturesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableAllFeaturesRequest` | `src/AmazonOrganizations/Requests/Operations/EnableAllFeaturesRequest.cs` |
| `XAmzTargetEnableAllFeatures` | `src/AmazonOrganizations/Models/Enums/XAmzTargetEnableAllFeatures.cs` |
| `EnableAllFeaturesError` | `src/AmazonOrganizations/Errors/EnableAllFeaturesError.cs` |

### EnablePolicyType

- **Auth**: `options.Sigv4`
- **Signature**: `EnablePolicyType(EnablePolicyTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnablePolicyTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnablePolicyTypeOperationRequest` | `src/AmazonOrganizations/Requests/Operations/EnablePolicyTypeOperationRequest.cs` |
| `XAmzTargetEnablePolicyType` | `src/AmazonOrganizations/Models/Enums/XAmzTargetEnablePolicyType.cs` |
| `EnablePolicyTypeError` | `src/AmazonOrganizations/Errors/EnablePolicyTypeError.cs` |

### InviteAccountToOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `InviteAccountToOrganization(InviteAccountToOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InviteAccountToOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InviteAccountToOrganizationOperationRequest` | `src/AmazonOrganizations/Requests/Operations/InviteAccountToOrganizationOperationRequest.cs` |
| `XAmzTargetInviteAccountToOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetInviteAccountToOrganization.cs` |
| `InviteAccountToOrganizationError` | `src/AmazonOrganizations/Errors/InviteAccountToOrganizationError.cs` |

### InviteOrganizationToTransferResponsibility

- **Auth**: `options.Sigv4`
- **Signature**: `InviteOrganizationToTransferResponsibility(InviteOrganizationToTransferResponsibilityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InviteOrganizationToTransferResponsibilityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InviteOrganizationToTransferResponsibilityOperationRequest` | `src/AmazonOrganizations/Requests/Operations/InviteOrganizationToTransferResponsibilityOperationRequest.cs` |
| `XAmzTargetInviteOrganizationToTransferResponsibility` | `src/AmazonOrganizations/Models/Enums/XAmzTargetInviteOrganizationToTransferResponsibility.cs` |
| `InviteOrganizationToTransferResponsibilityError` | `src/AmazonOrganizations/Errors/InviteOrganizationToTransferResponsibilityError.cs` |

### LeaveOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `LeaveOrganization(LeaveOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LeaveOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LeaveOrganizationRequest` | `src/AmazonOrganizations/Requests/Operations/LeaveOrganizationRequest.cs` |
| `XAmzTargetLeaveOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetLeaveOrganization.cs` |
| `LeaveOrganizationError` | `src/AmazonOrganizations/Errors/LeaveOrganizationError.cs` |

### ListChildren

- **Auth**: `options.Sigv4`
- **Signature**: `ListChildren(ListChildrenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListChildrenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListChildrenOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListChildrenOperationRequest.cs` |
| `XAmzTargetListChildren` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListChildren.cs` |
| `ListChildrenError` | `src/AmazonOrganizations/Errors/ListChildrenError.cs` |

### ListCreateAccountStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListCreateAccountStatus(ListCreateAccountStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCreateAccountStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCreateAccountStatusOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListCreateAccountStatusOperationRequest.cs` |
| `XAmzTargetListCreateAccountStatus` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListCreateAccountStatus.cs` |
| `ListCreateAccountStatusError` | `src/AmazonOrganizations/Errors/ListCreateAccountStatusError.cs` |

### ListDelegatedServicesForAccount

- **Auth**: `options.Sigv4`
- **Signature**: `ListDelegatedServicesForAccount(ListDelegatedServicesForAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDelegatedServicesForAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDelegatedServicesForAccountOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListDelegatedServicesForAccountOperationRequest.cs` |
| `XAmzTargetListDelegatedServicesForAccount` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListDelegatedServicesForAccount.cs` |
| `ListDelegatedServicesForAccountError` | `src/AmazonOrganizations/Errors/ListDelegatedServicesForAccountError.cs` |

### ListEffectivePolicyValidationErrors

- **Auth**: `options.Sigv4`
- **Signature**: `ListEffectivePolicyValidationErrors(ListEffectivePolicyValidationErrorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEffectivePolicyValidationErrorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEffectivePolicyValidationErrorsOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListEffectivePolicyValidationErrorsOperationRequest.cs` |
| `XAmzTargetListEffectivePolicyValidationErrors` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListEffectivePolicyValidationErrors.cs` |
| `ListEffectivePolicyValidationErrorsError` | `src/AmazonOrganizations/Errors/ListEffectivePolicyValidationErrorsError.cs` |

### ListInboundResponsibilityTransfers

- **Auth**: `options.Sigv4`
- **Signature**: `ListInboundResponsibilityTransfers(ListInboundResponsibilityTransfersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInboundResponsibilityTransfersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInboundResponsibilityTransfersOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListInboundResponsibilityTransfersOperationRequest.cs` |
| `XAmzTargetListInboundResponsibilityTransfers` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListInboundResponsibilityTransfers.cs` |
| `ListInboundResponsibilityTransfersError` | `src/AmazonOrganizations/Errors/ListInboundResponsibilityTransfersError.cs` |

### ListOutboundResponsibilityTransfers

- **Auth**: `options.Sigv4`
- **Signature**: `ListOutboundResponsibilityTransfers(ListOutboundResponsibilityTransfersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListOutboundResponsibilityTransfersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOutboundResponsibilityTransfersOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListOutboundResponsibilityTransfersOperationRequest.cs` |
| `XAmzTargetListOutboundResponsibilityTransfers` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListOutboundResponsibilityTransfers.cs` |
| `ListOutboundResponsibilityTransfersError` | `src/AmazonOrganizations/Errors/ListOutboundResponsibilityTransfersError.cs` |

### ListParents

- **Auth**: `options.Sigv4`
- **Signature**: `ListParents(ListParentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListParentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListParentsOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListParentsOperationRequest.cs` |
| `XAmzTargetListParents` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListParents.cs` |
| `ListParentsError` | `src/AmazonOrganizations/Errors/ListParentsError.cs` |

### ListRoots

- **Auth**: `options.Sigv4`
- **Signature**: `ListRoots(ListRootsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRootsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRootsOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListRootsOperationRequest.cs` |
| `XAmzTargetListRoots` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListRoots.cs` |
| `ListRootsError` | `src/AmazonOrganizations/Errors/ListRootsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonOrganizations/Errors/ListTagsForResourceError.cs` |

### ListTargetsForPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ListTargetsForPolicy(ListTargetsForPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTargetsForPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsForPolicyOperationRequest` | `src/AmazonOrganizations/Requests/Operations/ListTargetsForPolicyOperationRequest.cs` |
| `XAmzTargetListTargetsForPolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListTargetsForPolicy.cs` |
| `ListTargetsForPolicyError` | `src/AmazonOrganizations/Errors/ListTargetsForPolicyError.cs` |

### MoveAccount

- **Auth**: `options.Sigv4`
- **Signature**: `MoveAccount(MoveAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<MoveAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MoveAccountOperationRequest` | `src/AmazonOrganizations/Requests/Operations/MoveAccountOperationRequest.cs` |
| `XAmzTargetMoveAccount` | `src/AmazonOrganizations/Models/Enums/XAmzTargetMoveAccount.cs` |
| `MoveAccountError` | `src/AmazonOrganizations/Errors/MoveAccountError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonOrganizations/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonOrganizations/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonOrganizations/Errors/TagResourceError.cs` |

### TerminateResponsibilityTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateResponsibilityTransfer(TerminateResponsibilityTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TerminateResponsibilityTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateResponsibilityTransferOperationRequest` | `src/AmazonOrganizations/Requests/Operations/TerminateResponsibilityTransferOperationRequest.cs` |
| `XAmzTargetTerminateResponsibilityTransfer` | `src/AmazonOrganizations/Models/Enums/XAmzTargetTerminateResponsibilityTransfer.cs` |
| `TerminateResponsibilityTransferError` | `src/AmazonOrganizations/Errors/TerminateResponsibilityTransferError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonOrganizations/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonOrganizations/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonOrganizations/Errors/UntagResourceError.cs` |

### UpdateResponsibilityTransfer

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResponsibilityTransfer(UpdateResponsibilityTransferOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateResponsibilityTransferError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResponsibilityTransferOperationRequest` | `src/AmazonOrganizations/Requests/Operations/UpdateResponsibilityTransferOperationRequest.cs` |
| `XAmzTargetUpdateResponsibilityTransfer` | `src/AmazonOrganizations/Models/Enums/XAmzTargetUpdateResponsibilityTransfer.cs` |
| `UpdateResponsibilityTransferError` | `src/AmazonOrganizations/Errors/UpdateResponsibilityTransferError.cs` |

