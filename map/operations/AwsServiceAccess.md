<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsServiceAccess — operations

Accessor: `client.AwsServiceAccess` · Source: `src/AmazonOrganizations/Api/AwsServiceAccess.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableAwsServiceAccess

- **Auth**: `options.Sigv4`
- **Signature**: `DisableAwsServiceAccess(DisableAwsServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableAwsServiceAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableAwsServiceAccessOperationRequest` | `src/AmazonOrganizations/Requests/AwsServiceAccess/DisableAwsServiceAccessOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsAwsServiceAccessApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsAwsServiceAccessApi.cs` |
| `DisableAwsServiceAccessError` | `src/AmazonOrganizations/Errors/DisableAwsServiceAccessError.cs` |

### EnableAwsServiceAccess

- **Auth**: `options.Sigv4`
- **Signature**: `EnableAwsServiceAccess(EnableAwsServiceAccessOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableAwsServiceAccessError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableAwsServiceAccessOperationRequest` | `src/AmazonOrganizations/Requests/AwsServiceAccess/EnableAwsServiceAccessOperationRequest.cs` |
| `XAmzTargetEnableAwsServiceAccess` | `src/AmazonOrganizations/Models/Enums/XAmzTargetEnableAwsServiceAccess.cs` |
| `EnableAwsServiceAccessError` | `src/AmazonOrganizations/Errors/EnableAwsServiceAccessError.cs` |

### ListAwsServiceAccessForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `ListAwsServiceAccessForOrganization(ListAwsServiceAccessForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAwsServiceAccessForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAwsServiceAccessForOrganizationOperationRequest` | `src/AmazonOrganizations/Requests/AwsServiceAccess/ListAwsServiceAccessForOrganizationOperationRequest.cs` |
| `XAmzTargetListAwsServiceAccessForOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListAwsServiceAccessForOrganization.cs` |
| `ListAwsServiceAccessForOrganizationError` | `src/AmazonOrganizations/Errors/ListAwsServiceAccessForOrganizationError.cs` |

