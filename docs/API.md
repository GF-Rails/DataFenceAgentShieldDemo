# AgentShield API

The core namespace is `DataFence.AgentShield`. Current source version: 1.1.7. The core library targets .NET 8 and .NET 10. Dependency-injection helpers are included in the core assembly; `DataFence.AgentShield.SqlServer` is a separate adapter assembly. This reference describes the current source. Individual model factories validate their inputs as described below; `AgentShieldOptions` is mutable and is copied by the facade at construction.

## Complete public method reference

`CancellationToken` parameters do not make a method synchronous or asynchronous; a cancellation requested while a host call is running may propagate. The facade methods marked `Guarded` return `AgentShieldResult` statuses for request, policy and store problems instead of exposing those failures as exceptions. They may propagate `OperationCanceledException` when the caller cancels the operation. `IActionLifecycleStore` implementations must follow the cancellation and uncertain-outcome rules documented in the interface.

### AgentShield facade constructors and methods

#### `AgentShield`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AgentShield` | none | `AgentShield` | `ArgumentException` or `ArgumentNullException` if default options are invalid or null; normally no exception | Creates the simple facade with default in-memory status, permissive authorization and pass-through payload handling. |
| `AgentShield` | `AgentShieldOptions options` | `AgentShield` | `ArgumentNullException` if `options` is null | Validates and copies `options`. Later changes to the supplied object or `Options` do not reconfigure this instance. |
| `Allow<TArgs>` | `Func<TArgs, string> method`; `TArgs : notnull` | `ToolBuilder<TArgs>` | Setup problems are returned through `Check()`; does not throw for a null or lambda `method` | Registers a named application method under the method name. Use `Tool` for a lambda or custom name. |
| `Check` | none | `IReadOnlyList<string>` | `ArgumentException` is not thrown for setup mistakes; unexpected internal errors return one setup-error string | Lists setup mistakes such as bad rule text, duplicate names or missing handlers. |
| `Tool<TArgs>` | `string name`, `Func<TArgs, string> handler`; `TArgs : notnull` | `ToolBuilder<TArgs>` | Setup problems are returned through `Check()`; a null handler or invalid name is not thrown at registration | Registers a synchronous typed tool. |
| `Tool<TArgs>` | `string name`, `Func<TArgs, Task<string>> handler`; `TArgs : notnull` | `ToolBuilder<TArgs>` | Setup problems are returned through `Check()`; a null handler or invalid name is not thrown at registration | Registers an asynchronous typed tool. |
| `Run<TArgs>` | `Caller user`, `string toolNameFromAI`, `TArgs values`, `string? idempotencyKey = null`; `TArgs : notnull` | `AgentShieldResult` | No request/policy/store exception is exposed; `OperationCanceledException` may propagate from cancellation | Synchronously runs a typed value. Waits for `RunAsync<TArgs>`. |
| `Run` | `Caller user`, `string toolNameFromAI`, `string valuesFromAI`, `string? idempotencyKey = null` | `AgentShieldResult` | Bad JSON is returned as AST011; `OperationCanceledException` may propagate | Synchronously deserializes JSON and runs the tool. |
| `RunAsync<TArgs>` | `Caller user`, `string toolNameFromAI`, `TArgs values`, `string? idempotencyKey = null`, `CancellationToken cancellationToken = default`; `TArgs : notnull` | `Task<AgentShieldResult>` | `OperationCanceledException` may propagate; request/policy/store problems are returned as statuses | Asynchronously runs a typed value. |
| `RunAsync` | `Caller user`, `string toolNameFromAI`, `string valuesFromAI`, `string? idempotencyKey = null`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Bad JSON is returned as AST011; `OperationCanceledException` may propagate | Asynchronously deserializes JSON and runs the tool. |
| `Approve` | `Caller approver`, `string approvalId` | `AgentShieldResult` | No request/policy/store exception is exposed; `OperationCanceledException` may propagate | Synchronously approves a pending request by opaque approval id. |
| `Approve` | `Caller approver`, `AgentShieldResult waitingResult` | `AgentShieldResult` | Null or non-pending results produce no approval id and are refused; cancellation may propagate | Synchronously approves the request represented by a `PendingApproval` result. |
| `Reject` | `Caller approver`, `string approvalId` | `AgentShieldResult` | No request/policy/store exception is exposed; `OperationCanceledException` may propagate | Synchronously rejects a pending request by approval id. |
| `Reject` | `Caller approver`, `AgentShieldResult waitingResult` | `AgentShieldResult` | Null or non-pending results produce no approval id and are refused; cancellation may propagate | Synchronously rejects the request represented by a `PendingApproval` result. |
| `ApproveAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | `OperationCanceledException` may propagate; request/policy/store problems are returned as statuses | Asynchronously approves a pending request. |
| `RejectAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | `OperationCanceledException` may propagate; request/policy/store problems are returned as statuses | Asynchronously rejects a pending request. |
| `ListPending` | `Caller approver`, `int maxCount = 100` | `IReadOnlyList<WaitingRequest>` | `OperationCanceledException` may propagate; unexpected read/setup errors return an empty list | Synchronously lists pending approvals visible to the approver. |
| `ListPendingAsync` | `Caller approver`, `int maxCount = 100`, `CancellationToken cancellationToken = default` | `Task<IReadOnlyList<WaitingRequest>>` | `OperationCanceledException` may propagate; unexpected read/setup errors return an empty list | Asynchronously lists pending approvals visible to the approver. |
| `RecoverAbandonedAsync` | `int batchSize = 100`, `TimeSpan? purgeOlderThan = null`, `CancellationToken cancellationToken = default` | `Task<RecoveryReport>` | `OperationCanceledException` may propagate; unexpected setup/read errors return a zero report | Marks abandoned executions unknown and optionally purges terminal records; never re-runs handlers. |

#### `AgentShieldOptions`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AgentShieldOptions` | none | `AgentShieldOptions` | none | Creates an options object with the defaults listed below. |


### ClaimsPrincipal extensions

`ClaimsPrincipalExtensions` is a public static class in `DataFence.AgentShield`. Import that namespace to call these methods on an `AgentShield` or `AgentShieldEngine` instance. Each method converts the principal with `Caller.FromPrincipal` and delegates to the corresponding method; a null or anonymous principal becomes an invalid caller. The application must authenticate the user and supply trusted claims. Cancellation and other behavior are the same as for the corresponding methods above and in the advanced engine reference.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|
| `Run` | `this AgentShield shield`, `ClaimsPrincipal user`, `string toolNameFromAI`, `string valuesFromAI`, `string? idempotencyKey = null` | `AgentShieldResult` | Same as the corresponding facade or engine method | Runs a tool with JSON arguments. |
| `Run<TArgs>` | `this AgentShield shield`, `ClaimsPrincipal user`, `string toolNameFromAI`, `TArgs values`, `string? idempotencyKey = null`; `TArgs : notnull` | `AgentShieldResult` | Same as the corresponding facade or engine method | Runs a tool with typed arguments. |
| `RunAsync` | `this AgentShield shield`, `ClaimsPrincipal user`, `string toolNameFromAI`, `string valuesFromAI`, `string? idempotencyKey = null`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Asynchronously runs a tool with JSON arguments. |
| `RunAsync<TArgs>` | `this AgentShield shield`, `ClaimsPrincipal user`, `string toolNameFromAI`, `TArgs values`, `string? idempotencyKey = null`, `CancellationToken cancellationToken = default`; `TArgs : notnull` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Asynchronously runs a tool with typed arguments. |
| `Approve` | `this AgentShield shield`, `ClaimsPrincipal approver`, `string approvalId` | `AgentShieldResult` | Same as the corresponding facade or engine method | Approves a pending request by approval id. |
| `Approve` | `this AgentShield shield`, `ClaimsPrincipal approver`, `AgentShieldResult waitingResult` | `AgentShieldResult` | Same as the corresponding facade or engine method | Approves the request represented by a pending result. |
| `Reject` | `this AgentShield shield`, `ClaimsPrincipal approver`, `string approvalId` | `AgentShieldResult` | Same as the corresponding facade or engine method | Rejects a pending request by approval id. |
| `Reject` | `this AgentShield shield`, `ClaimsPrincipal approver`, `AgentShieldResult waitingResult` | `AgentShieldResult` | Same as the corresponding facade or engine method | Rejects the request represented by a pending result. |
| `ApproveAsync` | `this AgentShield shield`, `ClaimsPrincipal approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Asynchronously approves a pending request. |
| `RejectAsync` | `this AgentShield shield`, `ClaimsPrincipal approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Asynchronously rejects a pending request. |
| `ListPending` | `this AgentShield shield`, `ClaimsPrincipal approver`, `int maxCount = 100` | `IReadOnlyList<WaitingRequest>` | Same as the corresponding facade or engine method | Lists pending requests visible to the approver. |
| `ListPendingAsync` | `this AgentShield shield`, `ClaimsPrincipal approver`, `int maxCount = 100`, `CancellationToken cancellationToken = default` | `Task<IReadOnlyList<WaitingRequest>>` | Same as the corresponding facade or engine method | Asynchronously lists pending requests visible to the approver. |
| `ExecuteAsync<TArgs>` | `this AgentShieldEngine engine`, `ClaimsPrincipal caller`, `string toolName`, `int toolContractVersion`, `string idempotencyKey`, `TArgs arguments`, `CancellationToken cancellationToken = default`; `TArgs : notnull` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Runs a typed request using the advanced engine. |
| `ApproveAsync` | `this AgentShieldEngine engine`, `ClaimsPrincipal approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Approves a pending request using the advanced engine. |
| `RejectAsync` | `this AgentShieldEngine engine`, `ClaimsPrincipal approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Same as the corresponding facade or engine method | Rejects a pending request using the advanced engine. |
| `ListPendingAsync` | `this AgentShieldEngine engine`, `ClaimsPrincipal approver`, `int maxCount = 100`, `CancellationToken cancellationToken = default` | `Task<IReadOnlyList<WaitingRequest>>` | Same as the corresponding facade or engine method | Lists pending requests using the advanced engine. |

### ToolBuilder and rule methods

#### `ToolBuilder<TArgs>`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `If` | `string condition`, `Func<RuleOutcome> outcome`, `string? ruleName = null` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds a text condition. `and` has precedence over `or`; parentheses are not supported. |
| `Rule` | `string ruleName`, `Func<TArgs, RuleOutcome> rule` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds a values-only rule. |
| `Rule` | `string ruleName`, `Func<Caller, TArgs, RuleOutcome> rule` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds a rule that also receives the authenticated caller. |
| `RuleAsync` | `string ruleName`, `Func<Caller, TArgs, Task<RuleOutcome>> rule` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds an asynchronous caller-and-values rule. |
| `Validate` | `Func<TArgs, string?> check` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds a typed argument check; return null to accept or a short refusal message. |
| `Validate` | `string condition`, `string message` | `ToolBuilder<TArgs>` | Setup errors are recorded through `Check()` rather than thrown | Adds a text condition that describes bad values and its refusal message. |
| `Validate` | `TArgs arguments` | `ToolValidationResult` | Check delegate exceptions are not translated by this method | Runs all argument checks. |
| `ExecuteAsync` | `ToolInvocation<TArgs> invocation`, `CancellationToken cancellationToken` | `Task<ToolExecutionResult>` | Handler exceptions propagate to the engine, which records them according to outcome rules | Executes the registered handler. |

#### `Rules`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `NeedsApproval` | none | `RuleOutcome` | none | Creates a RequireApproval answer. |
| `NeedsApproval` | `string reason` | `RuleOutcome` | none | Creates a RequireApproval answer with a reason. |
| `Deny` | none | `RuleOutcome` | none | Creates a Deny answer. |
| `Deny` | `string reason` | `RuleOutcome` | none | Creates a Deny answer with a reason. |


### Advanced engine and recovery methods

#### `AgentShieldEngine`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AgentShieldEngine` | `IToolRegistry registry`, `IActionLifecycleStore store`, `IAuthorizationHooks authorization`, `IPayloadProtector? payloadProtector = null`, `IAuditLog? auditLog = null`, `AgentShieldEngineOptions? options = null`, `TimeProvider? clock = null` | `AgentShieldEngine` | Constructor does not throw for null collaborators; it marks the engine not ready and requests return ASA012 | Creates the advanced typed engine. |
| `ExecuteAsync<TArgs>` | `Caller caller`, `string toolName`, `int toolContractVersion`, `string idempotencyKey`, `TArgs arguments`, `CancellationToken cancellationToken = default`; `TArgs : notnull` | `Task<AgentShieldResult>` | Returns statuses for request/policy/store problems; cancellation and provider exceptions may propagate where the source cannot prove mutation result | Resolves, validates, fingerprints, registers, authorizes and executes or defers. |
| `ApproveAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Normal refusal/store outcomes are statuses; cancellation or unexpected provider failure may propagate according to store contract | Rechecks authorization/policies, consumes approval and claims execution atomically. |
| `RejectAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Normal refusal/store outcomes are statuses; cancellation or unexpected provider failure may propagate | Atomically rejects a pending approval. |
| `ListPendingAsync` | `Caller approver`, `int maxCount = 100`, `CancellationToken cancellationToken = default` | `Task<IReadOnlyList<WaitingRequest>>` | `OperationCanceledException` may propagate; store/provider exceptions may propagate | Lists visible pending approvals. |

#### `AgentShieldRecovery`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AgentShieldRecovery` | `IActionLifecycleStore store` | `AgentShieldRecovery` | Does not throw for a null store; a store required for useful work is supplied normally | Creates a recovery helper. |
| `RunOnceAsync` | `int batchSize`, `TimeSpan? purgeOlderThan`, `CancellationToken cancellationToken` | `Task<RecoveryReport>` | `OperationCanceledException` may propagate; no public overload defaults either optional parameter | Marks expired leases unknown and optionally purges terminal records. |


### Store and SQL Server methods

#### `InMemoryActionLifecycleStore`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `InMemoryActionLifecycleStore` | `TimeProvider? clock = null` | `InMemoryActionLifecycleStore` | none | Creates the single-process provider; uses `TimeProvider.System` when null. |
| `RegisterAsync` | `RequestIdentity identity`, `RequestBinding binding`, `CancellationToken cancellationToken` | `Task<StoreResult>` | `OperationCanceledException` if cancellation is requested | Atomically registers a request or returns the matching existing record; returns a binding conflict for different arguments. |
| `GetAsync` | `string tenantId`, `Guid actionId`, `CancellationToken cancellationToken` | `Task<StoreResult>` | `OperationCanceledException` if cancellation is requested | Reads an action in the specified tenant. |
| `ClaimExecutionAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `RequestBinding binding`, `Guid executionClaimId`, `TimeSpan lease`, `CancellationToken cancellationToken` | `Task<StoreResult>` | `OperationCanceledException` if cancellation is requested for a valid claim | Atomically claims a registered action using the provider clock; an empty claim id or nonpositive lease returns a storage failure. |

#### `SqlServerActionLifecycleStore`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `SqlServerActionLifecycleStore` | `string connectionString`, `SqlServerStoreOptions? options = null` | `SqlServerActionLifecycleStore` | `ArgumentException` for invalid connection string/options; SQL exceptions arise on operations | Creates the durable SQL Server provider. |
| `EnsureSchemaAsync` | `CancellationToken cancellationToken` | `Task` | SQL, connection, timeout and cancellation exceptions may propagate | Creates or verifies the schema. |

#### `IActionLifecycleStore`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `RegisterAsync` | `RequestIdentity identity`, `RequestBinding binding`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Atomically creates or reads an idempotency record. |
| `GetAsync` | `string tenantId`, `Guid actionId`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider failures may propagate or return `StorageFailure` | Reads one record within a tenant. |
| `FindByApprovalIdAsync` | `string tenantId`, `string approvalId`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider failures may propagate or return `StorageFailure` | Resolves an approval token within a tenant. |
| `MarkPendingApprovalAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `RequestBinding binding`, `PendingPayload payload`, `TimeSpan approvalLifetime`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves Registered to PendingApproval atomically. |
| `ClaimExecutionAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `RequestBinding binding`, `Guid executionClaimId`, `TimeSpan lease`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves Registered to Executing and establishes a lease. |
| `ApproveAndClaimAsync` | `string tenantId`, `Guid actionId`, `string approvalId`, `long expectedRevision`, `RequestBinding binding`, `string approverId`, `Guid executionClaimId`, `TimeSpan lease`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Consumes approval and claims execution atomically. |
| `DenyAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves Registered or PendingApproval to Denied. |
| `RejectApprovalAsync` | `string tenantId`, `Guid actionId`, `string approvalId`, `long expectedRevision`, `string approverId`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves PendingApproval to Rejected atomically. |
| `ExpireApprovalAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves a provider-clock-expired PendingApproval to Expired. |
| `FinalizeAsync` | `string tenantId`, `Guid actionId`, `Guid executionClaimId`, `long expectedRevision`, `ExecutionOutcome outcome`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Atomically stores Completed, Failed or OutcomeUnknown. |
| `AbandonExecutionAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Moves a lease-expired Executing record to OutcomeUnknown. |
| `ReconcileAsync` | `string tenantId`, `Guid actionId`, `long expectedRevision`, `ReconciliationResolution resolution`, `CancellationToken cancellationToken` | `Task<StoreResult>` | Cancellation/provider uncertainty follows interface rules | Explicitly reconciles OutcomeUnknown to Completed or Failed. |
| `FindAbandonedExecutionsAsync` | `int maxCount`, `CancellationToken cancellationToken` | `Task<IReadOnlyList<ActionRecord>>` | Cancellation/provider failures may propagate | Lists lease-expired Executing records across tenants. |
| `FindPendingApprovalsAsync` | `string tenantId`, `int maxCount`, `CancellationToken cancellationToken` | `Task<IReadOnlyList<ActionRecord>>` | Cancellation/provider failures may propagate | Lists unexpired PendingApproval records for one tenant. |
| `PurgeTerminalAsync` | `TimeSpan olderThan`, `CancellationToken cancellationToken` | `Task<int>` | Cancellation/provider failures may propagate | Deletes eligible terminal records and returns the count. |


### Dependency-injection overloads

The `AddAgentShieldTool`, `AddAgentShield` and `AddAgentShieldRecovery` methods below are declared by `AgentShieldServiceCollectionExtensions` in the `DataFence.AgentShield.DependencyInjection` namespace. They are extension methods on `IServiceCollection`.

#### `AgentShieldServiceCollectionExtensions`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddAgentShieldTool<TTool>` | `IServiceCollection services`, where `TTool` is constrained to `class, IRegisteredTool` | `IServiceCollection` | `ArgumentNullException` if `services` is null | Registers a tool implementation type. Tools are not discovered automatically. |
| `AddAgentShieldTool` | `IServiceCollection services`, `IRegisteredTool tool` | `IServiceCollection` | `ArgumentNullException` if `services` or `tool` is null | Registers one tool instance. |
| `AddAgentShield` | `IServiceCollection services` | `IServiceCollection` | `ArgumentNullException` if `services` is null | Registers advanced registry and engine. Store and authorization services must be registered separately. |
| `AddAgentShield` | `IServiceCollection services`, `Action<AgentShieldOptions>? configure` | `IServiceCollection` | `ArgumentNullException` if `services` is null; configure exceptions occur at resolution | Registers the simple facade and an options action. |
| `AddAgentShield` | `IServiceCollection services`, `Action<IServiceProvider, AgentShieldOptions>? configure`, `Action<IServiceProvider, AgentShield>? registerTools` | `IServiceCollection` | `ArgumentNullException` if `services` is null; configure/register exceptions occur at resolution | Registers the facade, exposes options, and runs tool registration once. |
| `AddAgentShieldRecovery` | `IServiceCollection services`, `TimeSpan interval`, `int batchSize = 100`, `TimeSpan? purgeOlderThan = null` | `IServiceCollection` | `ArgumentNullException` if `services` is null; `ArgumentOutOfRangeException` if interval <= zero or batchSize < 1 | Registers a hosted recovery timer. |

#### `ToolRegistry`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `ToolRegistry` | `IEnumerable<IRegisteredTool> tools` | `ToolRegistry` | Duplicate name/version pairs are rejected when registration is attempted | Creates an immutable tool registry. |
| `Resolve` | `string toolName`, `int contractVersion` | `ToolResolution` | Registry implementation exceptions are not converted here | Resolves Found, NotFound or VersionMismatch. |


### Audit and identity methods

#### `AuditLog`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` | `string filePath`, `AuditLogMode mode = AuditLogMode.Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | `AuditLog` | `ArgumentException` for empty path or key not 32 bytes | Creates a file-backed audit log. |
| `Write` | `string message` | `void` | `ArgumentNullException` if null; file I/O exceptions may propagate | Writes an application note. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException` if null; `InvalidOperationException` for unreadable existing files; file I/O may propagate | Writes one lifecycle event. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` for malformed/unreadable/undecryptable content; file I/O may propagate | Reads all entries oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` for malformed/unreadable/undecryptable content; file I/O may propagate | Reads entries of one type oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentException` if null/empty; read/decrypt errors may propagate | Case-insensitive text search; whitespace-only text is accepted. |
| `Get` | `long number` | `AuditEntry?` | Read/decrypt errors may propagate | Gets an entry by sequence number. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` if negative; read/decrypt errors may propagate | Gets the oldest entries. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` if negative; read/decrypt errors may propagate | Gets newest entries, ordered oldest-to-newest among them. |
| `Count` | none | `int` | Read/decrypt errors may propagate | Counts entries. |
| `Verify` | none | `bool` | none; false for missing/unreadable file, wrong key or broken chain | Verifies the chain for lines present. |

#### `AuditCallerId`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Format` | `string callerId`, `AuditCallerIdMode mode`, `string? key = null` | `string` | none | Formats a caller id for audit output. |

#### `DelegateAuditLog`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DelegateAuditLog` | `Action<AuditEvent> write`, `Func<AuditEvent, CancellationToken, ValueTask>? writeAsync = null` | `DelegateAuditLog` | `ArgumentNullException` if `write` is null | Creates a delegate-backed log; without an async delegate, `WriteAsync` calls the synchronous delegate. |
| `Write` | `AuditEvent auditEvent` | `void` | Delegate exceptions propagate | Writes synchronously through the supplied delegate. |
| `WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Delegate exceptions propagate | Writes through the async delegate, or the sync delegate if none was supplied. |

#### `DataFenceUser`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | none; null/empty/whitespace user id yields an anonymous principal | Creates a principal from application-owned identity claims; it does not authenticate or store users. |

#### `Caller`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `FromPrincipal` | `ClaimsPrincipal user` | `Caller` | none; null or anonymous input returns an invalid caller | Builds a trusted caller from a signed-in principal. |

### Model and factory methods

#### `RequestIdentity`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `string tenantId`, `string callerId`, `string idempotencyKey` | `RequestIdentity?` | none; null for invalid values | Validates tenant, caller and idempotency key. |

#### `RequestBinding`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `string toolName`, `int toolContractVersion`, `ArgumentFingerprint fingerprint` | `RequestBinding?` | none; null for invalid values | Validates tool name, version and fingerprint. |

#### `ArgumentFingerprint`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `FromParts` | `string format`, `string hash` | `ArgumentFingerprint?` | none; null for unknown format or invalid hash | Creates a fingerprint from validated parts. |
| `Compute<TArgs>` | `TArgs validatedArguments`; `TArgs : notnull` | `ArgumentFingerprint` | `ArgumentException` or serialization/unsupported-value exceptions for values that cannot be fingerprinted | Computes canonical JSON and SHA-256 fingerprint. |
| `CanonicalBytes<TArgs>` | `TArgs validatedArguments`; `TArgs : notnull` | `byte[]` | Serialization/unsupported-value exceptions for values that cannot be canonicalized | Returns sorted compact normalized JSON bytes. |
| `FromCanonicalBytes` | `byte[] canonical` | `ArgumentFingerprint` | `ArgumentNullException` or cryptographic argument exceptions for invalid input | Computes FormatV1 and SHA-256. |

#### `Caller`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `string userId`, `params string[] groups` | `Caller` | none; invalid caller represented by `IsValid=false` | Creates a caller in the default tenant. |
| `CreateForTenant` | `string tenantId`, `string callerId`, `params string[] groups` | `Caller` | none; invalid caller represented by `IsValid=false` | Creates a caller with explicit tenant. |

#### `PolicyResult`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Allow` | none | `PolicyResult` | none | Creates an Allow answer. |
| `Deny` | `string code`, `string safeMessage` | `PolicyResult` | none; invalid code is normalized | Creates a Deny answer. |
| `RequireApproval` | `string code`, `string safeMessage` | `PolicyResult` | none; invalid code is normalized | Creates a RequireApproval answer. |

#### `ToolLimits`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `TimeSpan executionTimeout`, `int maxConcurrency` | `ToolLimits` | none; invalid values use defaults | Creates timeout and concurrency limits. |

#### `ToolExecutionResult`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Completed` | `string replayableOutput` | `ToolExecutionResult` | none; null output becomes empty | Creates successful handler result. |
| `Failed` | `string errorCode`, `string safeMessage` | `ToolExecutionResult` | none; invalid code is normalized | Creates handler failure. |
| `OutcomeUnknown` | `string errorCode`, `string safeMessage` | `ToolExecutionResult` | none; invalid code is normalized | Creates uncertain handler outcome. |

#### `ExecutionOutcome`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Completed` | `string replayableOutput` | `ExecutionOutcome` | none; null output becomes empty | Creates stored completion. |
| `Failed` | `string errorCode`, `string safeMessage` | `ExecutionOutcome` | none; invalid code is normalized | Creates stored failure. |
| `OutcomeUnknown` | `string errorCode`, `string safeMessage` | `ExecutionOutcome` | none; invalid code is normalized | Creates stored uncertain outcome. |
| `From` | `ToolExecutionResult result` | `ExecutionOutcome` | `ArgumentNullException` if result is null | Converts handler result to stored outcome. |

#### `PendingPayload`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `PayloadKind kind`, `int version`, `ReadOnlyMemory<byte> data` | `PendingPayload?` | none; null for unknown kind, version below 1 or empty data | Creates versioned pending payload. |

#### `PayloadProtectionException`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `PayloadProtectionException` | `string message`, `Exception? inner = null` | `PayloadProtectionException` | none | Creates a payload-protection exception with an optional inner exception. |

#### `ReconciliationResolution`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `ExecutionOutcome outcome`, `string resolvedBy`, `string evidence` | `ReconciliationResolution?` | none; null unless outcome is Completed/Failed and fields are filled | Creates explicit reconciliation. |

#### `ActionRecord`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Create` | `Guid actionId`, `RequestIdentity identity`, `RequestBinding binding`, `ActionState state`, `long revision`, `DateTimeOffset createdUtc`, `DateTimeOffset updatedUtc`, `string? approvalId = null`, `DateTimeOffset? approvalExpiresUtc = null`, `PendingPayload? payload = null`, `string? approverId = null`, `Guid? executionClaimId = null`, `DateTimeOffset? claimExpiresUtc = null`, `ExecutionOutcome? outcome = null`, `string? reconciledBy = null` | `ActionRecord?` | none; null for impossible record | Creates provider-facing lifecycle snapshot. |

#### `StoreResult`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Created` | `ActionRecord? record` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates a Created result. |
| `ExistingMatching` | `ActionRecord? record` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates an ExistingMatching result. |
| `Found` | `ActionRecord? record` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates a Found result. |
| `Transitioned` | `ActionRecord? record` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates a Transitioned result. |
| `ApprovalExpired` | `ActionRecord? expiredRecord` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates an ApprovalExpired result. |
| `StateConflict` | `ActionRecord? currentRecord` | `StoreResult` | none; null record becomes StorageFailure (ASX002) | Creates a StateConflict result. |
| `BindingConflict` | none | `StoreResult` | none | Creates a BindingConflict result. |
| `NotFound` | none | `StoreResult` | none | Creates a NotFound result. |
| `StorageFailure` | `string failureCode`, `bool isOutcomeUncertain` | `StoreResult` | none; invalid failure code becomes ASX002 | Creates a StorageFailure result; `isOutcomeUncertain` indicates the mutation may have been applied. |

#### `AgentShieldResult`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Completed` | `Guid actionId`, `string replayableOutput`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; null output becomes empty | Creates a Completed result carrying replayable output. |
| `Denied` | `Guid? actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates a Denied result. |
| `PendingApproval` | `Guid actionId`, `string approvalId`, `AuditOutcome audit = AuditOutcome.NotAttempted`, `string? code = null`, `string? safeMessage = null` | `AgentShieldResult` | none; invalid approval id gives PolicyError (ASA013) | Creates a PendingApproval result carrying the approval id. |
| `InProgress` | `Guid actionId` | `AgentShieldResult` | none | Creates an InProgress result. |
| `Rejected` | `Guid actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates a Rejected result. |
| `Expired` | `Guid actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates an Expired result. |
| `InvalidRequest` | `string code`, `string safeMessage` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates an InvalidRequest result. |
| `PolicyError` | `Guid? actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates a PolicyError result. |
| `StateStoreError` | `Guid? actionId`, `string code`, `string safeMessage` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates a StateStoreError result. |
| `Failed` | `Guid actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates a Failed result. |
| `OutcomeUnknown` | `Guid actionId`, `string code`, `string safeMessage`, `AuditOutcome audit = AuditOutcome.NotAttempted` | `AgentShieldResult` | none; invalid code becomes ASA013 | Creates an OutcomeUnknown result; execution may or may not have happened. |

#### `ToolResolution`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Found` | `IRegisteredTool tool` | `ToolResolution` | none; null tool gives NotFound | Creates a Found resolution. |
| `NotFound` | none | `ToolResolution` | none | Creates a NotFound resolution. |
| `VersionMismatch` | none | `ToolResolution` | none | Creates a VersionMismatch resolution. |

#### `ToolValidationResult`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Invalid` | `string errorCode`, `string safeMessage` | `ToolValidationResult` | none | Creates invalid typed argument result. |


For `AgentShieldResult` factories taking a non-nullable `Guid actionId`, `Guid.Empty` becomes a null action id. Factories taking `Guid? actionId` retain the supplied value.

### Extension interface methods

#### `ITool<TArgs>`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Validate` | `TArgs arguments` | `ToolValidationResult` | Implementations may throw validation exceptions; the engine converts unexpected validation failures to AST008 | Validates typed arguments. |
| `ExecuteAsync` | `ToolInvocation<TArgs> invocation`, `CancellationToken cancellationToken` | `Task<ToolExecutionResult>` | Implementations report cancellation or uncertain effects with `ToolExecutionResult`; unhandled exceptions are handled by the engine | Executes a tool only after authorization and validation. |

#### `IToolPolicy<TArgs>`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `EvaluateAsync` | `Caller caller`, `TArgs validatedArguments`, `CancellationToken cancellationToken` | `Task<PolicyResult>` | Policy exceptions or Unknown answers become a PolicyError result | Evaluates one deterministic policy. |

#### `IToolRegistry`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Resolve` | `string toolName`, `int contractVersion` | `ToolResolution` | Registry exceptions are converted to AST004 by the engine | Resolves a registered tool and contract. |

#### `IAuthorizationHooks`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuthorizeToolAsync` | `Caller caller`, `string toolName`, `CancellationToken cancellationToken` | `Task<PolicyResult>` | Thrown or Unknown answers become an authorization error | Authorizes a caller for a tool. |
| `AuthorizeOriginalCallerAsync` | `string tenantId`, `string originalCallerId`, `string toolName`, `CancellationToken cancellationToken` | `Task<PolicyResult>` | Thrown or Unknown answers become an authorization error | Rechecks the original caller when approval resumes. |
| `AuthorizeApproverAsync` | `Caller approver`, `string toolName`, `Guid actionId`, `CancellationToken cancellationToken` | `Task<PolicyResult>` | Thrown or Unknown answers become an authorization error | Authorizes a person to approve or reject. |

#### `IPayloadProtector`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `ProtectAsync` | `string tenantId`, `Guid actionId`, `ReadOnlyMemory<byte> canonicalArguments`, `CancellationToken cancellationToken` | `Task<PendingPayload>` | `PayloadProtectionException` or cancellation/provider exceptions may propagate; engine maps normal protection failure to ASP005 | Protects pending canonical arguments. |
| `UnprotectAsync` | `string tenantId`, `Guid actionId`, `PendingPayload payload`, `CancellationToken cancellationToken` | `Task<ReadOnlyMemory<byte>>` | `PayloadProtectionException` or cancellation/provider exceptions may propagate; engine maps normal decoding failure to ASP004/ASP007 | Recovers pending canonical arguments. |

#### `IAuditLog`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Write` | `AuditEvent auditEvent` | `void` | Implementations should surface failures; caller sees `AuditOutcome.Failed` where supported | Writes one audit event. |
| `WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Implementations should surface failures; caller sees `AuditOutcome.Failed` where supported | Writes one audit event asynchronously. Default implementation calls `Write`. |


## Options are fixed at construction

AgentShield copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new AgentShield from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## Static helper classes

| Class | Description |
|---|---|
| `Rules` | Static class providing `Pass`, `NeedsApproval` and `Deny` rule outcomes; it has no constructor. |
| `DataFenceUser` | Static helper that creates a principal from application-supplied identity information; it has no constructor. |
| `DataFenceClaims` | Static class containing shared claim names; it has no constructor. |

| Member | Type | Description |
|---|---|---|
| `Rules.Pass` | `RuleOutcome` | A rule answer that has no objection to the request. |
| `DataFenceClaims.TenantId` | `string` | The claim name used for the caller's tenant. |

## Value types
| Type | Create | On bad input | Description |
|---|---|---|---|
| RequestIdentity | Create(tenantId, callerId, idempotencyKey) | Returns null for empty, over 256 characters or control characters | Tenant, stable caller and idempotency key. |
| RequestBinding | Create(toolName, toolContractVersion, fingerprint) | Returns null for a bad name, a version below 1 or a missing fingerprint | Tool, version and argument fingerprint bound to a request. |
| ArgumentFingerprint | Compute(args), CanonicalBytes(args), FromParts(format, hash) | FromParts returns null for an unknown format or a bad hash. Compute and CanonicalBytes throw for arguments that cannot be fingerprinted (duplicate property names, unsupported values); AgentShield catches this and refuses the request (AST006). | Format agentshield-args-v1: sorted, compact, normalized JSON hashed with SHA-256 (lowercase hex). |
| Caller | Create(userId, params groups), CreateForTenant(tenantId, callerId, params groups), FromPrincipal(user) | An invalid user, tenant or group gives IsValid = false; requests for it are refused (AST005). | The person asking, decided by your application from its own sign-in, never by the AI. Create uses the tenant "default"; its additional arguments are groups, not a tenant. |
| PolicyResult | Allow(), Deny(code, message), RequireApproval(code, message) | A bad code is replaced by ASA011. | A policy answer. |
| ToolLimits | Create(executionTimeout, maxConcurrency) | Bad values are replaced by 30 seconds and 1. | Cooperative limits. A timeout cancels the token; it does not reverse side effects. |
| ToolExecutionResult | Completed(output), Failed(code, message), OutcomeUnknown(code, message) | A null output becomes empty; a bad code is replaced. | Handler result. Use OutcomeUnknown for timeouts and exceptions. |
| PendingPayload | Create(kind, version, data) | Returns null for an unknown kind, a version below 1 or empty data | Versioned payload (agentshield-pending-json, version 1). |
| ExecutionOutcome | Completed, Failed, OutcomeUnknown, From(ToolExecutionResult) | A null output becomes empty; a bad code becomes ASX002. | Outcome stored for replay. |
| ReconciliationResolution | Create(outcome, resolvedBy, evidence) | Returns null unless the outcome is Completed or Failed and resolvedBy and evidence are filled in | Explicit resolution of an unknown outcome. |
| ActionRecord | Create(...) | Returns null for an impossible record | Snapshot of a stored action, for store providers. |
| StoreResult | Created, Found, Transitioned, StorageFailure, ... | A missing record or bad failure code gives a StorageFailure result (ASX002). | Result of one store operation. |
| AgentShieldResult | Completed, Denied, PendingApproval, InProgress, Rejected, Expired, InvalidRequest, PolicyError, StateStoreError, Failed, OutcomeUnknown | A bad code is replaced by ASA013; a bad token gives a PolicyError. | Result for the AI-facing caller. Token only for PendingApproval; output only for Completed; separate Audit outcome. |

A factory that returns null on bad input never throws. Check the result for null before you use it. Code that only uses the AgentShield class does not need to do this.

## Caller and lifecycle properties

| Property | Type | Description |
|---|---|---|
| `Caller.CallerId` | `string` | The trusted caller id. |
| `Caller.TenantId` | `string` | The caller's tenant. |
| `Caller.Groups` | `IReadOnlyList<string>` | Groups supplied by the application's sign-in. |
| `Caller.IsValid` | `bool` | Whether the caller has valid identity and group values. |
| `StoreResult.Record` | `ActionRecord?` | The action snapshot carried by a store result, when present. |
| `ActionRecord.ActionId` | `Guid` | The unique action id. |
| `ActionRecord.Revision` | `long` | The revision, starting at 1 and increasing with each successful mutation. |
| `ActionRecord.State` | `ActionState` | The current lifecycle state. |
| `PendingPayload.Data` | `ReadOnlyMemory<byte>` | The protected bytes or customer-owned reference. |

## WaitingRequest properties

`ListPending` and `ListPendingAsync` return these read-only values without the tool arguments.

| Property | Type | Description |
|---|---|---|
| `WaitingRequest.ApprovalId` | `string` | Id to pass to `Approve` or `Reject`. |
| `WaitingRequest.ToolName` | `string` | The requested function name. |
| `WaitingRequest.RequestedBy` | `string` | The caller who requested the action. |
| `WaitingRequest.IdempotencyKey` | `string` | The request's idempotency key. |
| `WaitingRequest.RequestedUtc` | `DateTimeOffset` | When the request was registered. |
| `WaitingRequest.ExpiresUtc` | `DateTimeOffset` | When approval expires. |

## AgentShieldResult

`AgentShield.Run`, `RunAsync`, `Approve` and `Reject` return this result (the async methods return a task). Always inspect `Status` before using the other fields.

| Property | Type | Description |
|---|---|---|
| AgentShieldResult.Status | AgentShieldStatus | The outcome of the request. |
| AgentShieldResult.ActionId | Guid? | The registered action id, when available. |
| AgentShieldResult.ApprovalId | string? | Tracking id for PendingApproval; it does not authorize approval. |
| AgentShieldResult.ReplayableOutput | string? | Handler output for Completed. |
| AgentShieldResult.ErrorCode | string? | Code for an unsuccessful outcome, when provided. PendingApproval can also carry a rule code. |
| AgentShieldResult.SafeMessage | string? | Message to show the caller, when provided. Do not put sensitive data into application-supplied messages. |
| AgentShieldResult.Audit | AuditOutcome | NotAttempted, Recorded or Failed for the audit outcome carried by this result. Not every audit attempt is reflected in the final result. |

`AgentShieldStatus` values are `Unknown` (not success), `Completed`, `Denied`, `PendingApproval`, `InProgress`, `Rejected`, `Expired`, `InvalidRequest`, `PolicyError`, `StateStoreError`, `Failed` and `OutcomeUnknown`. `OutcomeUnknown` means the external effect may have happened; do not blindly retry it. A duplicate request can return its current recorded state; messages and error codes are not necessarily identical to the original response.

## Interfaces you implement
| Interface | Member | Description |
|---|---|---|
| ITool<TArgs> | Name, ContractVersion, Approval, Limits, Policies, Validate(args), ExecuteAsync(invocation, ct) | One strongly typed tool. |
| IToolPolicy<TArgs> | EvaluateAsync(caller, args, ct) | Resource ownership and business policy. Rechecked on resume. |
| IToolRegistry | Resolve(toolName, version) | Returns Found, NotFound or VersionMismatch. Handlers come only from here. |
| IAuthorizationHooks | AuthorizeToolAsync, AuthorizeOriginalCallerAsync, AuthorizeApproverAsync | Current permissions, never stored claims. |
| IPayloadProtector | ProtectAsync, UnprotectAsync | Your protection of pending payloads. Throws PayloadProtectionException. |
| IAuditLog | Write(event), WriteAsync(event, ct) (default calls Write) | Your audit destination. Events carry no arguments or outputs. |
| IActionLifecycleStore | see below | Provider contract. |

## IActionLifecycleStore
| Method | From | To | Results |
|---|---|---|---|
| RegisterAsync | none | Registered | Created, ExistingMatching, BindingConflict, StorageFailure |
| GetAsync | any | none | Found, NotFound |
| FindByApprovalIdAsync | any | none | Found, NotFound |
| FindPendingApprovalsAsync | none | none | Read only. Records in PendingApproval that have not expired, within one tenant, oldest first, at most a given count. |
| MarkPendingApprovalAsync | Registered | PendingApproval | Transitioned, StateConflict, BindingConflict, NotFound |
| ClaimExecutionAsync | Registered | Executing | Transitioned, StateConflict, BindingConflict, NotFound |
| ApproveAndClaimAsync | PendingApproval | Executing | Transitioned, ApprovalExpired, StateConflict, BindingConflict, NotFound |
| DenyAsync | Registered, PendingApproval | Denied | Transitioned, StateConflict, NotFound |
| RejectApprovalAsync | PendingApproval | Rejected | Transitioned, StateConflict, NotFound |
| ExpireApprovalAsync | PendingApproval | Expired | Transitioned, StateConflict, NotFound |
| FinalizeAsync | Executing | Completed, Failed, OutcomeUnknown | Transitioned, StateConflict, NotFound |
| AbandonExecutionAsync | Executing | OutcomeUnknown | Transitioned, StateConflict, NotFound |
| ReconcileAsync | OutcomeUnknown | Completed, Failed | Transitioned, StateConflict, NotFound |

Every method takes a CancellationToken. Tenant-scoped operations take a tenant id directly or through RequestIdentity; FindAbandonedExecutionsAsync and PurgeTerminalAsync operate across tenants. A StorageFailure carries IsOutcomeUncertain: when true the mutation may have been applied, so read the record before deciding anything. Expiry and leases are decided by the provider clock.

## Defaults (AgentShieldDefaults)
| Property | Value |
|---|---|
| ApprovalLifetime | 24 hours |
| ExecutionLeaseMargin | 1 minute added to the tool timeout |
| RecommendedRetention | 30 days |

DataFenceComponents Copyright (c) 2026 All rights reserved.

## AgentShieldEngine (advanced)
> Most applications should use the AgentShield facade described at the end of this document (Tool, Rule, RunAsync). AgentShieldEngine below is the advanced, typed layer that the facade is built on. Use it when you need your own tool classes (ITool) or full control of the registry.

Constructor: AgentShieldEngine(registry, store, authorization, payloadProtector = null, auditLog = null, options = null, clock = null). Safe for concurrent use. Cancellation can propagate, and provider or other unexpected exceptions can propagate from this advanced API; handle them at the application boundary.
| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `ExecuteAsync<TArgs>` | `Caller caller`, `string toolName`, `int toolContractVersion`, `string idempotencyKey`, `TArgs arguments`, `CancellationToken cancellationToken = default`; `TArgs : notnull` | `Task<AgentShieldResult>` | Cancellation and provider exceptions may propagate where the source cannot prove mutation result | Resolves the registered tool, validates and fingerprints the arguments, registers the request, evaluates authorization and policies, then executes, denies or returns PendingApproval. Never waits for a human. Duplicates return the current recorded state once the action has left Registered. |
| `ApproveAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Cancellation or unexpected provider failure may propagate according to the store contract | Resolves the action in the approver tenant, authorizes the approver, decodes and verifies the stored payload against the stored fingerprint, rechecks the original caller and policies, atomically consumes the approval and claims execution, then runs the registered handler. Retrying after completion returns the recorded result. |
| `RejectAsync` | `Caller approver`, `string approvalId`, `CancellationToken cancellationToken = default` | `Task<AgentShieldResult>` | Cancellation or unexpected provider failure may propagate | Authorizes the approver and records the rejection. |

Options (AgentShieldEngineOptions): ApprovalLifetime (24 hours), ExecutionLeaseMargin (1 minute), RequireDifferentApprover (true), AuditCallerIdMode (Hashed), AuditCallerIdKey (none).

Execution notes: a handler exception or cancellation is recorded as OutcomeUnknown, never as Failed, and is never retried. The timeout cancels a cooperative token; a handler that ignores it can continue. Only a handler that reports Failed produces Failed. If recording the outcome fails, the result is OutcomeUnknown with code ASX004. An audit failure does not change the execution status; the audit outcome carried by a result can be Failed, but not every audit attempt is reflected in the final result. A policy that throws or returns Unknown is a PolicyError, never an Allow. Tools that declare NotSpecified for approval are a PolicyError. Per-tool concurrency is limited by ToolLimits.MaxConcurrency within one engine instance.

## InMemoryStore
InMemoryActionLifecycleStore(TimeProvider clock = null) implements IActionLifecycleStore for one process. State is lost on restart, so duplicate protection does not survive a restart.

## Recovery and retention

### IActionLifecycleStore

| Method | Description |
|---|---|
| `FindAbandonedExecutionsAsync` | Lists Executing records whose lease has expired (provider clock). Read-only. |
| `PurgeTerminalAsync` | Deletes Completed, Failed, Denied, Rejected and Expired records older than a given age. Never deletes OutcomeUnknown, Executing, Registered or PendingApproval. |

### AgentShieldRecovery

| Method | Description |
|---|---|
| `RunOnceAsync` | One pass: marks expired leases OutcomeUnknown (never re-runs a tool) and optionally purges. Call it from your own scheduler. |

## SqlServerStore

SqlServerActionLifecycleStore(connectionString, options) is a durable store. EnsureSchemaAsync creates the table. Expiry and leases use the SQL Server clock.

| Property | Type | Default | Description |
|---|---|---|---|
| TableName | string | AgentShieldActions | Starts with a letter or underscore, followed by up to 100 letters, digits or underscores. |
| CommandTimeout | TimeSpan | 30 seconds | How long one database command may run before it is stopped. |


## Dependency-injection integration

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddAgentShield` | `IServiceCollection services`, `Action<AgentShieldOptions>? configure` | `IServiceCollection` | `ArgumentNullException` if `services` is null; configure exceptions occur at resolution | Registers one AgentShield (the simple facade) for the application. The configure action receives AgentShieldOptions; a registered IAuditLog is applied first. Created on first use. |
| `AddAgentShield` | `IServiceCollection services`, `Action<IServiceProvider, AgentShieldOptions>? configure`, `Action<IServiceProvider, AgentShield>? registerTools` | `IServiceCollection` | `ArgumentNullException` if `services` is null; configure/register exceptions occur at resolution | Same, and configure also receives the service provider. registerTools receives the provider and the AgentShield, runs once, and registers tools. The registered AgentShieldOptions is available from the service provider. |
| `AddAgentShield` | `IServiceCollection services` | `IServiceCollection` | `ArgumentNullException` if `services` is null | Advanced. Registers the tool registry and AgentShieldEngine. The app registers IActionLifecycleStore and IAuthorizationHooks; IPayloadProtector, IAuditLog, AgentShieldEngineOptions and TimeProvider are optional. |
| `AddAgentShieldTool<TTool>` | `IServiceCollection services`; `TTool : class, IRegisteredTool` | `IServiceCollection` | `ArgumentNullException` if `services` is null | Registers one tool type explicitly. Tools are never discovered automatically. |
| `AddAgentShieldTool` | `IServiceCollection services`, `IRegisteredTool tool` | `IServiceCollection` | `ArgumentNullException` if `services` or `tool` is null | Registers one tool instance explicitly. Tools are never discovered automatically. |
| `AddAgentShieldRecovery` | `IServiceCollection services`, `TimeSpan interval`, `int batchSize = 100`, `TimeSpan? purgeOlderThan = null` | `IServiceCollection` | `ArgumentNullException` if `services` is null; `ArgumentOutOfRangeException` if interval <= zero or batchSize < 1 | Registers a hosted service that runs AgentShieldRecovery on an interval. |
| `ToolRegistry` | `IEnumerable<IRegisteredTool> tools` | `ToolRegistry` | Duplicate name/version pairs are rejected when registration is attempted | Immutable registry that rejects duplicate name and version pairs. |

## Audit

Give `AgentShieldOptions.AuditLog` an `AuditLog`, or implement `IAuditLog` to receive lifecycle events. Audit is optional and does not cover every early refusal, such as invalid input or an unregistered tool. Application-supplied reasons and notes can appear in messages; do not put sensitive data in them. See the README under "Audit log".

```csharp
var log = new AuditLog("agentshield-audit.log", AuditLogMode.Append);
var options = new AgentShieldOptions();
options.AuditLog = log;
var shield = new AgentShield(options);
```


### Caller.FromPrincipal

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `FromPrincipal` (static) | `ClaimsPrincipal user` | `Caller` | none | Builds a caller from a signed-in user. The user id comes from the name identifier claim (or the name), the tenant from the `TenantId` claim (or the default tenant), and the groups from the role claims. An anonymous or null principal gives an invalid caller. |

### DataFenceUser.Create

`DataFenceUser.Create(string? userId = null, string? tenantId = null, IEnumerable<string>? roles = null)` returns a `ClaimsPrincipal`. A null, empty or whitespace user id produces an anonymous principal. Otherwise it creates a signed-in principal with name and name-identifier claims, an optional tenant claim and optional role claims. `DataFenceClaims.TenantId` is the tenant claim name. This helper does not authenticate a user or store user records; the application is responsible for trusted identity.

### AuditLog

An `IAuditLog` that writes events to a file, one line per event. You give it a file path, pass it to `AgentShield`, and read the entries back with its own methods. By default it is a plain log. With `tamperEvident: true` each line is chained to the previous one with a SHA-256 hash. `Verify` checks the chain that remains; it cannot detect removal of final entries, an empty replacement, or wholesale replacement with a newly constructed chain without an independently protected checkpoint. An optional 32-byte key encrypts every line with AES-GCM. The file-backed `AuditEntry` does not include the AgentShield-specific `AuditEvent.State` or `AuditEvent.ErrorCode` fields.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` (constructor) | `string filePath`, `AuditLogMode mode = AuditLogMode.Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | n/a | `ArgumentException` when the path is empty or the key is not 32 bytes | Creates the log. `mode` defaults to `Append`, `tamperEvident` to `false` and `encryptionKey` to `null`. The file is created when the first event is written. In `Create` mode an existing file is replaced. |
| `Write` | `string message` | `void` | `ArgumentNullException` | Adds a note of your own to the log. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException`; `InvalidOperationException` when an existing file cannot be read | Appends one event. `AgentShield` calls this for you. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when the file cannot be read | Returns every entry, oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when the file cannot be read | Returns the entries of one type, oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentException` when text is empty; read errors | Returns entries whose text contains the given text, ignoring case. |
| `Get` | `long number` | `AuditEntry?` | read errors | Returns the entry with the given number, or `null` when there is none. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when negative; read errors | Returns the oldest entries, oldest first. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when negative; read errors | Returns the newest entries, oldest of them first. |
| `Count` | none | `int` | read errors | Returns the number of entries. |
| `Verify` | none | `bool` | none | Checks the chain of the lines present, subject to the limits above; returns `false` for a missing or unreadable file, wrong key, broken chain or a log not configured as tamper-evident. |

Read errors include `InvalidOperationException` for malformed or undecryptable entries and can include file-system exceptions. `Find` rejects null or empty text; whitespace alone is accepted.

| Value of `AuditLogMode` | Description |
|---|---|
| `AuditLogMode.Append` | Adds to an existing file and continues its numbering. This is the default. |
| `AuditLogMode.Create` | Starts a new, empty file. An existing file is replaced. |

| Value | Description |
|---|---|
| `AuditCallerIdMode.Raw` | Writes the caller id without hashing it. |
| `AuditEventType.ExecutionCompleted` | Identifies a completed execution event. |
| `PayloadKind.CustomerProtectedInline` | The payload contains customer-protected bytes stored inline. |

| Property of `AuditEntry` | Type | Default | Description |
|---|---|---|---|
| `AuditEntry.Number` | `long` | none | The sequence number of the entry, starting at 1. |
| `AuditEntry.TimeUtc` | `DateTimeOffset` | none | When the event happened. |
| `AuditEntry.Component` | `string` | none | The DataFence component that wrote the event. |
| `AuditEntry.Type` | `string` | none | What happened. |
| `AuditEntry.CallerId` | `string` | none | The signed-in user as written to the log, or `anonymous`. |
| `AuditEntry.CorrelationId` | `string` | none | The same value for every event from one call. |
| `AuditEntry.DurationMs` | `double` | none | The time spent so far in the call, in milliseconds. |
| `AuditEntry.TenantId` | `string` | none | The tenant, or blank. |
| `AuditEntry.RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event. |
| `AuditEntry.Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has. |
| `AuditEntry.Message` | `string?` | none | Optional plain text about the event. |

`AuditEntry.ToString()` returns the entry as one readable line.

### AuditEvent shared fields

| Property | Type | Default | Description |
|---|---|---|---|
| `Component` | `string` | empty | The DataFence component that wrote the event. |
| `CorrelationId` | `string` | empty | AgentShield writes the action id, so all events of one action share it. |
| `Duration` | `TimeSpan` | none | Not set by AgentShield. |

## AgentShield facade

`new AgentShield()` uses default options; `new AgentShield(options)` validates and copies them. `AgentShield.Options` exposes the validated copy, but modifying it later does not reconfigure the facade. The default facade uses an in-memory store, permissive tool authorization and a pass-through payload handler that **does not encrypt** waiting arguments. Configure a suitable store, authorization and `PayloadProtection` for production. The advanced `AgentShieldEngine`, unlike the facade, refuses an approval-requiring request when no protector is supplied.

- `AgentShield.Allow<TArgs>(method)`: Registers one of your methods under its own method name. Takes a named method; a lambda does not throw but is reported by Check() and the tool refuses requests. Returns a ToolBuilder.
- `AgentShield.Check()`: Returns a list of setup problems (bad rule text, bad or duplicate names, missing handler). An empty list means no recorded setup problems. Call it once after registering your tools.
- `AgentShield.Tool<TArgs>(name, handler)`: Registers your function (sync or async) under a name you choose, or as a lambda and returns a ToolBuilder.
- ToolBuilder.If(condition, outcome, ruleName = null): Adds a text condition with `Rules.NeedsApproval` or `Rules.Deny`. Numbers support `>`, `>=`, `<`, `<=`, `=` and `!=`; text supports `=`, `!=`, `starts with`, `ends with` and `contains`. Conditions can be joined with `and` and `or`; `and` takes precedence and parentheses are not supported. Property names ignore case; text values are case-sensitive. An omitted name is generated. Setup errors are reported by `Check()`.
- ToolBuilder.Rule(name, rule): Adds a rule: Func<TArgs, RuleOutcome> or Func<Caller, TArgs, RuleOutcome>. Rules run in written order.
- ToolBuilder.RuleAsync(name, rule): Asynchronous rule.
- ToolBuilder.Validate(check): Checks that the values from the AI are well formed. Returns a message to refuse bad values (AST007), or null to accept. This is not a business rule, and a refused request never goes to approval.
- ToolBuilder.Validate(condition, message): Refuses a malformed request when the condition is true. The condition describes a bad request, not a policy. Use If for business rules. For example Validate("Amount <= 0", "The amount must be greater than zero."). Validate(check) takes a lambda that returns null or a message.
- Rules.Pass, Rules.NeedsApproval(), Rules.Deny(): The outcomes of a rule. NeedsApproval(reason) and Deny(reason) add a reason, shown in the result message as "Rule name: reason".
- AgentShield.Run(user, toolNameFromAI, valuesFromAI, idempotencyKey = null): Synchronously handles JSON values from the AI and returns an AgentShieldResult. Bad JSON returns AST011. Without a key a new one is made for each call. Waits for RunAsync to finish; web servers handling many requests should use RunAsync.
- `AgentShield.Run<TArgs>(user, toolNameFromAI, values, idempotencyKey = null)`: Synchronous overload for values already held as a typed object.
- AgentShield.RunAsync(user, toolNameFromAI, valuesFromAI, idempotencyKey = null, cancellationToken = default): Asynchronously handles JSON values and returns `Task<AgentShieldResult>`. Cancellation can propagate.
- `AgentShield.RunAsync<TArgs>(user, toolNameFromAI, values, idempotencyKey = null, cancellationToken = default)`: Asynchronous overload for a typed object.
- AgentShield.ApproveAsync, AgentShield.RejectAsync(approver, approvalId, cancellationToken = default): Decide a pending request by approval id. Cancellation can propagate.
- AgentShield.ListPending, AgentShield.ListPendingAsync(approver, maxCount = 100): List waiting requests this approver may decide, oldest first, within the same tenant. WaitingRequest has ApprovalId, ToolName, RequestedBy, IdempotencyKey, RequestedUtc and ExpiresUtc. The list excludes values and, by default, the approver's own requests. An empty list can also indicate a problem; asynchronous cancellation can propagate.
- AgentShield.Approve, AgentShield.Reject(approver, approvalId): Synchronous approval or rejection by id.
- AgentShield.Approve, AgentShield.Reject(approver, result): Synchronous overloads taking the AgentShieldResult returned by Run. Check that the result is PendingApproval first.
- AgentShield.RecoverAbandonedAsync(batchSize = 100, purgeOlderThan = null, cancellationToken = default): Marks abandoned executions OutcomeUnknown and optionally purges old terminal records; never runs a function again. A zero report can also indicate a problem. Cancellation can propagate.

## AgentShieldOptions
Set the properties, then pass the object to the AgentShield constructor: new AgentShield(options). AgentShield validates the options (an invalid value throws ArgumentException; a null object throws ArgumentNullException) and keeps its own copy. Changing the object afterwards, or changing AgentShield.Options, has no effect. new AgentShield() uses the defaults.

| Property | Type | Default | Description |
|---|---|---|---|
| AgentShieldOptions.RequestStatus | IActionLifecycleStore? | null | The facade defaults to in-memory state, which is lost when the process ends. |
| AgentShieldOptions.UserAuthorization | IAuthorizationHooks? | null | The facade defaults to permissive tool authorization; set hooks to restrict access. |
| AgentShieldOptions.ApproverGroup | string? | null | Only users in this group may approve or reject. |
| AgentShieldOptions.PayloadProtection | IPayloadProtector? | null | Supply protection for saved waiting arguments. The facade defaults to a pass-through handler, not encryption. |
| AgentShieldOptions.AuditLog | IAuditLog? | null | Optional destination for supported lifecycle events; early refusals are not all audited. |
| AgentShieldOptions.Clock | TimeProvider? | null | The time source. Defaults to the system clock. |
| AgentShieldOptions.ApprovalLifetime | TimeSpan | 24 hours | How long a pending approval stays valid. Must be greater than zero. |
| AgentShieldOptions.ExecutionLeaseMargin | TimeSpan | 1 minute | Added to the tool timeout to form the lease that detects abandoned executions. Must not be negative. |
| AgentShieldOptions.RequireDifferentApprover | bool | true | The approver must be a different caller than the requester. |
| AgentShieldOptions.AuditCallerIdMode | AuditCallerIdMode | Hashed | How the caller id is written to audit events: Hashed (lowercase hexadecimal SHA-256, or HMAC-SHA256 with the key) or Raw. The stored request keeps the real caller id. |
| AgentShieldOptions.AuditCallerIdKey | string? | none | The optional key for hashed caller ids. Without it a plain SHA-256 hash is used. |

ApproverGroup: only users in this group may approve or reject, for example options.ApproverGroup = "Managers". The name is yours to choose ("Managers" is only an example, you could use "Approvers" or "Finance"). It must be exactly the same text, including capital letters, as the group you put on the Caller. Your application puts the groups on the Caller from its own sign-in: Caller.Create("maria", "Managers"). Anyone else is refused with ASA003. Caller.CreateForTenant(tenantId, userId, groups) is for applications with several tenants.

Amounts and currency: a number such as Amount is a plain number. AgentShield does not know its currency or unit, so 25, 25.00 and 25.0 are the same value. The currency is whatever your own method uses, so state it in the tool description you give the AI. Do not rely on AgentShield to tell dollars from cents.

## Error codes
| Code | Meaning |
|---|---|
| AST001 | Tool not found or not registered. |
| AST002 | Tool contract version not supported. |
| AST003 | Values do not match the tool. |
| AST004 | Tool registry failed. |
| AST005 | A valid caller or required arguments are missing. |
| AST006 | Values cannot be fingerprinted. |
| AST007 | A Validate check refused the values. |
| AST008 | Values could not be validated. |
| AST009 | A valid idempotency key is required. |
| AST010 | Idempotency key already used for a different request. |
| AST011 | The values from the AI are not valid for this tool. |
| ASA001 | Authorization could not be evaluated. |
| ASA002 | Original user no longer allowed. |
| ASA003 | Approver or user not permitted, or requester approving their own request. |
| ASA010 | A rule answered Deny or NeedsApproval. The message names the rule. |
| ASA011 | A rule or tool is not set up correctly, or a rule returned no answer. The request was refused. Call Check(). |
| ASA012 | AgentShield is not configured. The request was refused. Call Check(). |
| ASA013 | An unexpected internal problem occurred. The request was refused and nothing was run. |
| ASP001 | Approval is required. |
| ASP002 | Approval not found. |
| ASP003 | Approval expired. |
| ASP004 | Approval requires a payload protector, or the payload cannot be read. |
| ASP005 | Pending payload could not be protected. |
| ASP006 | Pending payload does not match the request. |
| ASP007 | Pending payload could not be read. |
| ASP008 | Approval was rejected. |
| ASX001 | Function reported cancellation; effect unknown. The timeout is cooperative, not a forced stop. |
| ASX002 | Function failed unexpectedly; effect unknown. |
| ASX003 | Function returned no result. |
| ASX004 | Outcome could not be recorded; effect may have happened. |
| ASX005 | Fallback when a stored unknown outcome has no error code. |
| ASX006 | State store could not complete the request. |
| ASX007 | A store mutation has an uncertain outcome. Read the record before deciding what to do. |
| ASX008 | Execution lease expired without a recorded outcome. |



