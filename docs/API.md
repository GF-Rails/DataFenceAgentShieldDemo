# AgentShield API

The core namespace is `DataFence.AgentShield`. The core library targets .NET 8 and .NET 10; SQL Server and dependency injection are separate adapters. This reference describes the current source. Individual model factories validate their inputs as described below; `AgentShieldOptions` is mutable and is copied by the facade at construction.

## Options are fixed at construction

AgentShield copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new AgentShield from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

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

## AgentShieldResult

`AgentShield.Run`, `RunAsync`, `Approve` and `Reject` return this result (the async methods return a task). Always inspect `Status` before using the other fields.

| Property | Type | Meaning |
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
| Method | Parameters | Returns | Description |
|---|---|---|---|
| `ExecuteAsync<TArgs>` | Caller caller, toolName, toolContractVersion, idempotencyKey, arguments, cancellationToken | `Task<AgentShieldResult>` | Resolves the registered tool, validates and fingerprints the arguments, registers the request, evaluates authorization and policies, then executes, denies or returns PendingApproval. Never waits for a human. Duplicates return the current recorded state once the action has left Registered. |
| ApproveAsync | Caller approver, approvalId, cancellationToken | `Task<AgentShieldResult>` | Resolves the action in the approver tenant, authorizes the approver, decodes and verifies the stored payload against the stored fingerprint, rechecks the original caller and policies, atomically consumes the approval and claims execution, then runs the registered handler. Retrying after completion returns the recorded result. |
| RejectAsync | Caller approver, approvalId, cancellationToken | `Task<AgentShieldResult>` | Authorizes the approver and records the rejection. |

Options (AgentShieldEngineOptions): ApprovalLifetime (24 hours), ExecutionLeaseMargin (1 minute), RequireDifferentApprover (true), AuditCallerIdMode (Hashed), AuditCallerIdKey (none).

Execution notes: a handler exception or cancellation is recorded as OutcomeUnknown, never as Failed, and is never retried. The timeout cancels a cooperative token; a handler that ignores it can continue. Only a handler that reports Failed produces Failed. If recording the outcome fails, the result is OutcomeUnknown with code ASX004. An audit failure does not change the execution status; the audit outcome carried by a result can be Failed, but not every audit attempt is reflected in the final result. A policy that throws or returns Unknown is a PolicyError, never an Allow. Tools that declare NotSpecified for approval are a PolicyError. Per-tool concurrency is limited by ToolLimits.MaxConcurrency within one engine instance.

## InMemoryStore
InMemoryActionLifecycleStore(TimeProvider clock = null) implements IActionLifecycleStore for one process. State is lost on restart, so duplicate protection does not survive a restart.

## Recovery and retention

| Member | Purpose |
|---|---|
| IActionLifecycleStore.FindAbandonedExecutionsAsync | Lists Executing records whose lease has expired (provider clock). Read-only. |
| IActionLifecycleStore.PurgeTerminalAsync | Deletes Completed, Failed, Denied, Rejected and Expired records older than a given age. Never deletes OutcomeUnknown, Executing, Registered or PendingApproval. |
| AgentShieldRecovery.RunOnceAsync | One pass: marks expired leases OutcomeUnknown (never re-runs a tool) and optionally purges. Call it from your own scheduler. |

## SqlServerStore

SqlServerActionLifecycleStore(connectionString, options) is a durable store. EnsureSchemaAsync creates the table. Expiry and leases use the SQL Server clock.

| SqlServerStoreOptions | Type | Default | Description |
|---|---|---|---|
| TableName | string | AgentShieldActions | Starts with a letter or underscore, followed by up to 100 letters, digits or underscores. |
| CommandTimeout | TimeSpan | 30 seconds | How long one database command may run before it is stopped. |


## DependencyInjection adapter

| Member | Purpose |
|---|---|
| AddAgentShield(configure) | Registers one AgentShield (the simple facade) for the application. The configure action receives AgentShieldOptions; a registered IAuditLog is applied first. Created on first use. |
| AddAgentShield(configure, registerTools) | Same, and configure also receives the service provider. registerTools receives the provider and the AgentShield, runs once, and registers tools. The registered AgentShieldOptions is available from the service provider. |
| AddAgentShield() | Advanced. Registers the tool registry and AgentShieldEngine. The app registers IActionLifecycleStore and IAuthorizationHooks; IPayloadProtector, IAuditLog, AgentShieldEngineOptions and TimeProvider are optional. |
| AddAgentShieldTool | Registers one tool explicitly. Tools are never discovered automatically. |
| AddAgentShieldRecovery | Hosted service that runs AgentShieldRecovery on an interval. |
| ToolRegistry | Immutable registry that rejects duplicate name and version pairs. |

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
| `Append` | Adds to an existing file and continues its numbering. This is the default. |
| `Create` | Starts a new, empty file. An existing file is replaced. |

| Property of `AuditEntry` | Type | Default | Description |
|---|---|---|---|
| `Number` | `long` | none | The sequence number of the entry, starting at 1. |
| `TimeUtc` | `DateTimeOffset` | none | When the event happened. |
| `Component` | `string` | none | The DataFence component that wrote the event. |
| `Type` | `string` | none | What happened. |
| `CallerId` | `string` | none | The signed-in user as written to the log, or `anonymous`. |
| `CorrelationId` | `string` | none | The same value for every event from one call. |
| `DurationMs` | `double` | none | The time spent so far in the call, in milliseconds. |
| `TenantId` | `string` | none | The tenant, or blank. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event. |
| `Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has. |
| `Message` | `string?` | none | Optional plain text about the event. |

`AuditEntry.ToString()` returns the entry as one readable line.

### AuditEvent shared fields

| Property | Type | Default | Description |
|---|---|---|---|
| `Component` | `string` | empty | The DataFence component that wrote the event. |
| `CorrelationId` | `string` | empty | AgentShield writes the action id, so all events of one action share it. |
| `Duration` | `TimeSpan` | none | Not set by AgentShield. |

## Licensing (namespace DataFence.AgentShield)

DataFenceLicense (static):
- Status: LicenseStatus, one of Unlicensed, Trial or Licensed.
- IsLicensed: true for Trial and Licensed.
- TryActivate(licenseKey, out message): activates this computer through the DataFence license service. The key is not stored. Returns true on success.
- TryDeactivate(licenseKey, out message): releases this computer so the key can be used on another computer.
- TryDeactivate(out message): releases this computer without typing the key, using the license stored on this computer. The message names the deactivated key in masked form (last four characters), or says there is no active license to deactivate.
- Changing keys: When you receive a new key (for example at renewal), deactivate the old license and then activate the new one. Deactivate is mainly for moving a license to another computer. Check the returned success value and message before proceeding. The Manage License menu shows the active product and masked key (for example "...A1B2").
- NotLicensedMessage: the standard text.

When Status is Unlicensed, AgentShieldEngine.ExecuteAsync, ApproveAsync and RejectAsync return AgentShieldStatus.Denied with ErrorCode ASL001 and never run a tool, and AgentShieldRecovery.RunOnceAsync does nothing. The trial lasts 30 days.

## AgentShield facade

`new AgentShield()` uses default options; `new AgentShield(options)` validates and copies them. `AgentShield.Options` exposes the validated copy, but modifying it later does not reconfigure the facade. The default facade uses an in-memory store, permissive tool authorization and a pass-through payload handler that **does not encrypt** waiting arguments. Configure a suitable store, authorization and `PayloadProtection` for production. The advanced `AgentShieldEngine`, unlike the facade, refuses an approval-requiring request when no protector is supplied.

| Member | Description |
|---|---|
| `AgentShield.Allow<TArgs>(method)` | Registers one of your methods under its own method name. Takes a named method; a lambda does not throw but is reported by Check() and the tool refuses requests. Returns a ToolBuilder. |
| `AgentShield.Check()` | Returns a list of setup problems (bad rule text, bad or duplicate names, missing handler). An empty list means no recorded setup problems. Call it once after registering your tools. |
| `AgentShield.Tool<TArgs>(name, handler)` | Registers your function (sync or async) under a name you choose, or as a lambda and returns a ToolBuilder. |
| ToolBuilder.If(condition, outcome, ruleName = null) | Adds a text condition with `Rules.NeedsApproval` or `Rules.Deny`. Numbers support `>`, `>=`, `<`, `<=`, `=` and `!=`; text supports `=`, `!=`, `starts with`, `ends with` and `contains`. Conditions can be joined with `and` and `or`; `and` takes precedence and parentheses are not supported. Property names ignore case; text values are case-sensitive. An omitted name is generated. Setup errors are reported by `Check()`. |
| ToolBuilder.Rule(name, rule) | Adds a rule: Func<TArgs, RuleOutcome> or Func<Caller, TArgs, RuleOutcome>. Rules run in written order. |
| ToolBuilder.RuleAsync(name, rule) | Asynchronous rule. |
| ToolBuilder.Validate(check) | Checks that the values from the AI are well formed. Returns a message to refuse bad values (AST007), or null to accept. This is not a business rule, and a refused request never goes to approval. |
| ToolBuilder.Validate(condition, message) | Refuses a malformed request when the condition is true. The condition describes a bad request, not a policy. Use If for business rules. For example Validate("Amount <= 0", "The amount must be greater than zero."). Validate(check) takes a lambda that returns null or a message. |
| Rules.Pass, Rules.NeedsApproval(), Rules.Deny() | The outcomes of a rule. NeedsApproval(reason) and Deny(reason) add a reason, shown in the result message as "Rule name: reason". |
| AgentShield.Run(user, toolNameFromAI, valuesFromAI, idempotencyKey = null) | Synchronously handles JSON values from the AI and returns an AgentShieldResult. Bad JSON returns AST011. Without a key a new one is made for each call. Waits for RunAsync to finish; web servers handling many requests should use RunAsync. |
| `AgentShield.Run<TArgs>(user, toolNameFromAI, values, idempotencyKey = null)` | Synchronous overload for values already held as a typed object. |
| AgentShield.RunAsync(user, toolNameFromAI, valuesFromAI, idempotencyKey = null, cancellationToken = default) | Asynchronously handles JSON values and returns `Task<AgentShieldResult>`. Cancellation can propagate. |
| `AgentShield.RunAsync<TArgs>(user, toolNameFromAI, values, idempotencyKey = null, cancellationToken = default)` | Asynchronous overload for a typed object. |
| AgentShield.ApproveAsync, AgentShield.RejectAsync(approver, approvalId, cancellationToken = default) | Decide a pending request by approval id. Cancellation can propagate. |
| AgentShield.ListPending, AgentShield.ListPendingAsync(approver, maxCount = 100) | List waiting requests this approver may decide, oldest first, within the same tenant. WaitingRequest has ApprovalId, ToolName, RequestedBy, IdempotencyKey, RequestedUtc and ExpiresUtc. The list excludes values and, by default, the approver's own requests. An empty list can also indicate a problem; asynchronous cancellation can propagate. |
| AgentShield.Approve, AgentShield.Reject(approver, approvalId) | Synchronous approval or rejection by id. |
| AgentShield.Approve, AgentShield.Reject(approver, result) | Synchronous overloads taking the AgentShieldResult returned by Run. Check that the result is PendingApproval first. |
| AgentShield.RecoverAbandonedAsync(batchSize = 100, purgeOlderThan = null, cancellationToken = default) | Marks abandoned executions OutcomeUnknown and optionally purges old terminal records; never runs a function again. A zero report can also indicate a problem. Cancellation can propagate. |

## AgentShieldOptions
Set the properties, then pass the object to the AgentShield constructor: new AgentShield(options). AgentShield validates the options (an invalid value throws ArgumentException; a null object throws ArgumentNullException) and keeps its own copy. Changing the object afterwards, or changing AgentShield.Options, has no effect. new AgentShield() uses the defaults.

| Property | Type | Default | Description |
|---|---|---|---|
| RequestStatus | IActionLifecycleStore? | null | The facade defaults to in-memory state, which is lost when the process ends. |
| UserAuthorization | IAuthorizationHooks? | null | The facade defaults to permissive tool authorization; set hooks to restrict access. |
| ApproverGroup | string | null | Only users in this group may approve or reject. |
| PayloadProtection | IPayloadProtector? | null | Supply protection for saved waiting arguments. The facade defaults to a pass-through handler, not encryption. |
| AuditLog | IAuditLog? | null | Optional destination for supported lifecycle events; early refusals are not all audited. |
| Clock | TimeProvider | null | The time source. Defaults to the system clock. |
| ApprovalLifetime | TimeSpan | 24 hours | How long a pending approval stays valid. Must be greater than zero. |
| ExecutionLeaseMargin | TimeSpan | 1 minute | Added to the tool timeout to form the lease that detects abandoned executions. Must not be negative. |
| RequireDifferentApprover | bool | true | The approver must be a different caller than the requester. |
| AuditCallerIdMode | AuditCallerIdMode | Hashed | How the caller id is written to audit events: Hashed (lowercase hexadecimal SHA-256, or HMAC-SHA256 with the key) or Raw. The stored request keeps the real caller id. |
| AuditCallerIdKey | string? | none | The optional key for hashed caller ids. Without it a plain SHA-256 hash is used. |

ApproverGroup: only users in this group may approve or reject, for example options.ApproverGroup = "Managers". The name is yours to choose ("Managers" is only an example, you could use "Approvers" or "Finance"). It must be exactly the same text, including capital letters, as the group you put on the Caller. Your application puts the groups on the Caller from its own sign-in: Caller.Create("maria", "Managers"). Anyone else is refused with ASA003. Caller.CreateForTenant(tenantId, userId, groups) is for applications with several tenants.

Amounts and currency: a number such as Amount is a plain number. AgentShield does not know its currency or unit, so 25, 25.00 and 25.0 are the same value. The currency is whatever your own method uses, so state it in the tool description you give the AI. Do not rely on AgentShield to tell dollars from cents.

## Error codes
| Code | Meaning |
|---|---|
| ASL001 | Not licensed. |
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



