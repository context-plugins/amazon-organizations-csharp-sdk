<!-- Generated file — do not edit; regenerated with the SDK. -->

# HandshakeApi — operations

Accessor: `client.HandshakeApi` · Source: `src/AmazonOrganizations/Api/HandshakeApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptHandshake

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptHandshake(AcceptHandshakeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AcceptHandshakeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptHandshakeOperationRequest` | `src/AmazonOrganizations/Requests/HandshakeApi/AcceptHandshakeOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsHandshakeApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsHandshakeApi.cs` |
| `AcceptHandshakeError` | `src/AmazonOrganizations/Errors/AcceptHandshakeError.cs` |

### CancelHandshake

- **Auth**: `options.Sigv4`
- **Signature**: `CancelHandshake(CancelHandshakeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelHandshakeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelHandshakeOperationRequest` | `src/AmazonOrganizations/Requests/HandshakeApi/CancelHandshakeOperationRequest.cs` |
| `XAmzTargetCancelHandshake` | `src/AmazonOrganizations/Models/Enums/XAmzTargetCancelHandshake.cs` |
| `CancelHandshakeError` | `src/AmazonOrganizations/Errors/CancelHandshakeError.cs` |

### DescribeHandshake

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHandshake(DescribeHandshakeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeHandshakeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeHandshakeOperationRequest` | `src/AmazonOrganizations/Requests/HandshakeApi/DescribeHandshakeOperationRequest.cs` |
| `XAmzTargetDescribeHandshake` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeHandshake.cs` |
| `DescribeHandshakeError` | `src/AmazonOrganizations/Errors/DescribeHandshakeError.cs` |

### ListHandshakesForAccount

- **Auth**: `options.Sigv4`
- **Signature**: `ListHandshakesForAccount(ListHandshakesForAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListHandshakesForAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHandshakesForAccountOperationRequest` | `src/AmazonOrganizations/Requests/HandshakeApi/ListHandshakesForAccountOperationRequest.cs` |
| `XAmzTargetListHandshakesForAccount` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListHandshakesForAccount.cs` |
| `ListHandshakesForAccountError` | `src/AmazonOrganizations/Errors/ListHandshakesForAccountError.cs` |

### ListHandshakesForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `ListHandshakesForOrganization(ListHandshakesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListHandshakesForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHandshakesForOrganizationOperationRequest` | `src/AmazonOrganizations/Requests/HandshakeApi/ListHandshakesForOrganizationOperationRequest.cs` |
| `XAmzTargetListHandshakesForOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListHandshakesForOrganization.cs` |
| `ListHandshakesForOrganizationError` | `src/AmazonOrganizations/Errors/ListHandshakesForOrganizationError.cs` |

