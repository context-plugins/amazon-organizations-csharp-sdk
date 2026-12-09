<!-- Generated file — do not edit; regenerated with the SDK. -->

# Organizations — operations

Accessor: `client.Organizations` · Source: `src/AmazonOrganizations/Api/Organizations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `CreateOrganization(CreateOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOrganizationOperationRequest` | `src/AmazonOrganizations/Requests/Organizations/CreateOrganizationOperationRequest.cs` |
| `XAmzTargetAwsOrganizationsOrganizationsApi` | `src/AmazonOrganizations/Models/Enums/XAmzTargetAwsOrganizationsOrganizationsApi.cs` |
| `CreateOrganizationError` | `src/AmazonOrganizations/Errors/CreateOrganizationError.cs` |

### DeleteOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOrganization(DeleteOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOrganizationRequest` | `src/AmazonOrganizations/Requests/Organizations/DeleteOrganizationRequest.cs` |
| `XAmzTargetDeleteOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDeleteOrganization.cs` |
| `DeleteOrganizationError` | `src/AmazonOrganizations/Errors/DeleteOrganizationError.cs` |

### DescribeOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeOrganization(DescribeOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeOrganizationRequest` | `src/AmazonOrganizations/Requests/Organizations/DescribeOrganizationRequest.cs` |
| `XAmzTargetDescribeOrganization` | `src/AmazonOrganizations/Models/Enums/XAmzTargetDescribeOrganization.cs` |
| `DescribeOrganizationError` | `src/AmazonOrganizations/Errors/DescribeOrganizationError.cs` |

