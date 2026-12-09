<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccountApi — operations

Accessor: `client.AccountApi` · Source: `src/AmazonOrganizations/Api/AccountApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccount

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccount(CreateAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccountOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/CreateAccountOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonOrganizations/Models/Enums/XAmzTarget.cs` |
| `CreateAccountError` | `src/AmazonOrganizations/Errors/CreateAccountError.cs` |

### DescribeAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccount(DescribeAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/DescribeAccountOperationRequest.cs` |
| `XAmzTargetDescribeAccount` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeAccount.cs` |
| `DescribeAccountError` | `src/AmazonOrganizations/Errors/DescribeAccountError.cs` |

### ListAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccounts(ListAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/ListAccountsOperationRequest.cs` |
| `XAmzTargetListAccounts` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListAccounts.cs` |
| `ListAccountsError` | `src/AmazonOrganizations/Errors/ListAccountsError.cs` |

### ListAccountsForParent

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountsForParent(ListAccountsForParentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountsForParentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsForParentOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/ListAccountsForParentOperationRequest.cs` |
| `XAmzTargetListAccountsForParent` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListAccountsForParent.cs` |
| `ListAccountsForParentError` | `src/AmazonOrganizations/Errors/ListAccountsForParentError.cs` |

### ListAccountsWithInvalidEffectivePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccountsWithInvalidEffectivePolicy(ListAccountsWithInvalidEffectivePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAccountsWithInvalidEffectivePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccountsWithInvalidEffectivePolicyOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/ListAccountsWithInvalidEffectivePolicyOperationRequest.cs` |
| `XAmzTargetListAccountsWithInvalidEffectivePolicy` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListAccountsWithInvalidEffectivePolicy.cs` |
| `ListAccountsWithInvalidEffectivePolicyError` | `src/AmazonOrganizations/Errors/ListAccountsWithInvalidEffectivePolicyError.cs` |

### RemoveAccountFromOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveAccountFromOrganization(RemoveAccountFromOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveAccountFromOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveAccountFromOrganizationOperationRequest` | `src/AmazonOrganizations/Requests/AccountApi/RemoveAccountFromOrganizationOperationRequest.cs` |
| `XAmzTargetRemoveAccountFromOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetRemoveAccountFromOrganization.cs` |
| `RemoveAccountFromOrganizationError` | `src/AmazonOrganizations/Errors/RemoveAccountFromOrganizationError.cs` |

