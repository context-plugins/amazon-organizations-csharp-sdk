<!-- Generated file — do not edit; regenerated with the SDK. -->

# DelegatedAdministratorApi — operations

Accessor: `client.DelegatedAdministratorApi` · Source: `src/AmazonOrganizations/Api/DelegatedAdministratorApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterDelegatedAdministrator

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterDelegatedAdministrator(DeregisterDelegatedAdministratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterDelegatedAdministratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterDelegatedAdministratorOperationRequest` | `src/AmazonOrganizations/Requests/DelegatedAdministratorApi/DeregisterDelegatedAdministratorOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsDelegatedAdministratorApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsDelegatedAdministratorApi.cs` |
| `DeregisterDelegatedAdministratorError` | `src/AmazonOrganizations/Errors/DeregisterDelegatedAdministratorError.cs` |

### ListDelegatedAdministrators

- **Auth**: `options.Sigv4`
- **Signature**: `ListDelegatedAdministrators(ListDelegatedAdministratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDelegatedAdministratorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDelegatedAdministratorsOperationRequest` | `src/AmazonOrganizations/Requests/DelegatedAdministratorApi/ListDelegatedAdministratorsOperationRequest.cs` |
| `XAmzTargetListDelegatedAdministrators` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListDelegatedAdministrators.cs` |
| `ListDelegatedAdministratorsError` | `src/AmazonOrganizations/Errors/ListDelegatedAdministratorsError.cs` |

### RegisterDelegatedAdministrator

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterDelegatedAdministrator(RegisterDelegatedAdministratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterDelegatedAdministratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterDelegatedAdministratorOperationRequest` | `src/AmazonOrganizations/Requests/DelegatedAdministratorApi/RegisterDelegatedAdministratorOperationRequest.cs` |
| `XAmzTargetRegisterDelegatedAdministrator` | `src/AmazonOrganizations/Models/Enums/XAmzTargetRegisterDelegatedAdministrator.cs` |
| `RegisterDelegatedAdministratorError` | `src/AmazonOrganizations/Errors/RegisterDelegatedAdministratorError.cs` |

