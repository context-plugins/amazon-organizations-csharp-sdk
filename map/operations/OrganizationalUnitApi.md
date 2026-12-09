<!-- Generated file — do not edit; regenerated with the SDK. -->

# OrganizationalUnitApi — operations

Accessor: `client.OrganizationalUnitApi` · Source: `src/AmazonOrganizations/Api/OrganizationalUnitApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOrganizationalUnit

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOrganizationalUnit(CreateOrganizationalUnitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateOrganizationalUnitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrganizationalUnitOperationRequest` | `src/AmazonOrganizations/Requests/OrganizationalUnitApi/CreateOrganizationalUnitOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsOrganizationalUnitApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsOrganizationalUnitApi.cs` |
| `CreateOrganizationalUnitError` | `src/AmazonOrganizations/Errors/CreateOrganizationalUnitError.cs` |

### DeleteOrganizationalUnit

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOrganizationalUnit(DeleteOrganizationalUnitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteOrganizationalUnitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOrganizationalUnitOperationRequest` | `src/AmazonOrganizations/Requests/OrganizationalUnitApi/DeleteOrganizationalUnitOperationRequest.cs` |
| `XAmzTargetDeleteOrganizationalUnit` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDeleteOrganizationalUnit.cs` |
| `DeleteOrganizationalUnitError` | `src/AmazonOrganizations/Errors/DeleteOrganizationalUnitError.cs` |

### DescribeOrganizationalUnit

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganizationalUnit(DescribeOrganizationalUnitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeOrganizationalUnitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationalUnitOperationRequest` | `src/AmazonOrganizations/Requests/OrganizationalUnitApi/DescribeOrganizationalUnitOperationRequest.cs` |
| `XAmzTargetDescribeOrganizationalUnit` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeOrganizationalUnit.cs` |
| `DescribeOrganizationalUnitError` | `src/AmazonOrganizations/Errors/DescribeOrganizationalUnitError.cs` |

### ListOrganizationalUnitsForParent

- **Auth**: `options.Sigv4`
- **Signature**: `ListOrganizationalUnitsForParent(ListOrganizationalUnitsForParentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListOrganizationalUnitsForParentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrganizationalUnitsForParentOperationRequest` | `src/AmazonOrganizations/Requests/OrganizationalUnitApi/ListOrganizationalUnitsForParentOperationRequest.cs` |
| `XAmzTargetListOrganizationalUnitsForParent` | `src/AmazonOrganizations/Models/Enums/XAmzTargetListOrganizationalUnitsForParent.cs` |
| `ListOrganizationalUnitsForParentError` | `src/AmazonOrganizations/Errors/ListOrganizationalUnitsForParentError.cs` |

### UpdateOrganizationalUnit

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOrganizationalUnit(UpdateOrganizationalUnitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateOrganizationalUnitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOrganizationalUnitOperationRequest` | `src/AmazonOrganizations/Requests/OrganizationalUnitApi/UpdateOrganizationalUnitOperationRequest.cs` |
| `XAmzTargetUpdateOrganizationalUnit` | `src/AmazonOrganizations/Models/Enums/XAmzTargetUpdateOrganizationalUnit.cs` |
| `UpdateOrganizationalUnitError` | `src/AmazonOrganizations/Errors/UpdateOrganizationalUnitError.cs` |

