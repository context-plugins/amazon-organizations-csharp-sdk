<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicyApi — operations

Accessor: `client.ResourcePolicyApi` · Source: `src/AmazonOrganizations/Api/ResourcePolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyRequest` | `src/AmazonOrganizations/Requests/ResourcePolicyApi/DeleteResourcePolicyRequest.cs` |
| `XAmzTargetAwsOrganizationsResourcePolicyApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsResourcePolicyApi.cs` |
| `DeleteResourcePolicyError` | `src/AmazonOrganizations/Errors/DeleteResourcePolicyError.cs` |

### DescribeResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResourcePolicy(DescribeResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourcePolicyRequest` | `src/AmazonOrganizations/Requests/ResourcePolicyApi/DescribeResourcePolicyRequest.cs` |
| `XAmzTargetDescribeResourcePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeResourcePolicy.cs` |
| `DescribeResourcePolicyError` | `src/AmazonOrganizations/Errors/DescribeResourcePolicyError.cs` |

### PutResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyOperationRequest` | `src/AmazonOrganizations/Requests/ResourcePolicyApi/PutResourcePolicyOperationRequest.cs` |
| `XAmzTargetPutResourcePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetPutResourcePolicy.cs` |
| `PutResourcePolicyError` | `src/AmazonOrganizations/Errors/PutResourcePolicyError.cs` |

