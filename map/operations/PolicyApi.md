<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyApi — operations

Accessor: `client.PolicyApi` · Source: `src/AmazonOrganizations/Api/PolicyApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `AttachPolicy(AttachPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AttachPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AttachPolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/AttachPolicyOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsPolicyApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsPolicyApi.cs` |
| `AttachPolicyError` | `src/AmazonOrganizations/Errors/AttachPolicyError.cs` |

### CreatePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePolicy(CreatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/CreatePolicyOperationRequest.cs` |
| `XAmzTargetCreatePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetCreatePolicy.cs` |
| `CreatePolicyError` | `src/AmazonOrganizations/Errors/CreatePolicyError.cs` |

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/DeletePolicyOperationRequest.cs` |
| `XAmzTargetDeletePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDeletePolicy.cs` |
| `DeletePolicyError` | `src/AmazonOrganizations/Errors/DeletePolicyError.cs` |

### DescribePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePolicy(DescribePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/DescribePolicyOperationRequest.cs` |
| `XAmzTargetDescribePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribePolicy.cs` |
| `DescribePolicyError` | `src/AmazonOrganizations/Errors/DescribePolicyError.cs` |

### DetachPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DetachPolicy(DetachPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DetachPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DetachPolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/DetachPolicyOperationRequest.cs` |
| `XAmzTargetDetachPolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDetachPolicy.cs` |
| `DetachPolicyError` | `src/AmazonOrganizations/Errors/DetachPolicyError.cs` |

### ListPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicies(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/ListPoliciesOperationRequest.cs` |
| `XAmzTargetListPolicies` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListPolicies.cs` |
| `ListPoliciesError` | `src/AmazonOrganizations/Errors/ListPoliciesError.cs` |

### ListPoliciesForTarget

- **Auth**: `options.Sigv4`
- **Signature**: `ListPoliciesForTarget(ListPoliciesForTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPoliciesForTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesForTargetOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/ListPoliciesForTargetOperationRequest.cs` |
| `XAmzTargetListPoliciesForTarget` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListPoliciesForTarget.cs` |
| `ListPoliciesForTargetError` | `src/AmazonOrganizations/Errors/ListPoliciesForTargetError.cs` |

### UpdatePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePolicy(UpdatePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdatePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePolicyOperationRequest` | `src/AmazonOrganizations/Requests/PolicyApi/UpdatePolicyOperationRequest.cs` |
| `XAmzTargetUpdatePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetUpdatePolicy.cs` |
| `UpdatePolicyError` | `src/AmazonOrganizations/Errors/UpdatePolicyError.cs` |

