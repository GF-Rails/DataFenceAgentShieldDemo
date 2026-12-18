# AgentShield architecture

Current source version: 1.1.7.

## Components

- `AgentShield` is the simple facade: it validates and copies `AgentShieldOptions`, registers typed tools, and exposes synchronous and asynchronous run, approval, rejection, pending-list and recovery operations.
- `AgentShieldEngine` is the advanced typed engine. It resolves `ITool<TArgs>` implementations, validates and fingerprints arguments, performs policy and authorization checks, and coordinates lifecycle transitions with an `IActionLifecycleStore`.
- `IActionLifecycleStore` is the atomic lifecycle boundary. `InMemoryActionLifecycleStore` is for one process; `SqlServerActionLifecycleStore` is the durable adapter; applications may provide other conformant providers.
- `ToolBuilder<TArgs>` and `Rules` form the fluent tool and policy surface on the facade.
- `AgentShieldRecovery` is a host-callable recovery pass. `AddAgentShieldRecovery` is the dependency-injection hosted timer adapter.
- `AuditLog`/`IAuditLog` provide audit output. Pending payload protection is supplied through `IPayloadProtector`; current caller authorization is supplied through `IAuthorizationHooks`.
- `DataFence.AgentShield.DependencyInjection` contains service-registration extensions and `ToolRegistry` in the core assembly. It never discovers tools automatically.
- `AgentShield` is the core assembly `DataFence.AgentShield`.
- `SqlServerStore` is the separate `DataFence.AgentShield.SqlServer` assembly.

The library targets .NET 8 and .NET 10. Core code has no LLM, EF Core, Redis or database-driver dependency. SQL Server is a separate adapter project; dependency-injection integration references the Microsoft DI and hosting abstractions.

## Concepts
- Policy decision: Allow, Deny or RequireApproval.
- Stored state: Registered, PendingApproval, Executing, Completed, Denied, Rejected, Expired, Failed, OutcomeUnknown. Registered means recorded, not authorized.
- Returned status: Completed, Denied, PendingApproval, InProgress, Rejected, Expired, InvalidRequest, PolicyError, StateStoreError, Failed, OutcomeUnknown.

## Flow
1. Your host authenticates the caller and passes a trusted context.
2. The registry resolves the tool by name and contract version. Handlers come only from the registry.
3. Arguments are validated and fingerprinted by the engine.
4. The request is registered once per tenant, caller and idempotency key. A different binding under the same key is rejected.
5. Policies decide Allow, Deny or RequireApproval. Approval returns PendingApproval immediately.
6. An approver resumes the action. The approver and the original caller are authorized again, policies are rechecked, and approval consumption plus execution claim happen in one atomic step.
7. The outcome is stored. Duplicates of a completed action return the recorded output.

## Uncertain outcomes
A timeout or exception does not prove the external effect failed. Such actions are recorded as OutcomeUnknown and are resolved only by explicit reconciliation. AgentShield never re-executes them automatically.

## Storage providers
Providers implement `IActionLifecycleStore`. `InMemoryActionLifecycleStore` is process-local and uses a supplied `TimeProvider`. `SqlServerActionLifecycleStore` keeps lifecycle transitions in short SQL transactions and uses `SYSUTCDATETIME()` as the provider clock. Each mutation must check state, binding and revision atomically, decide expiry and leases with the provider clock, and be safe for concurrent callers. A provider that is uncertain whether a submitted mutation committed must return `StorageFailure` with `IsOutcomeUncertain=true` and callers must read the record before retrying. The `StoreConformance` project is the provider test suite; conformance should be reported only for providers that actually run it.

## Engine boundaries

The facade creates an `AgentShieldEngine` from its copied options and registered tools. The engine registers once per tenant, caller and idempotency key, then performs authorization and policy decisions before claiming execution. Approval can never execute during the original call: it atomically consumes approval and claims execution only when an approver resumes. A handler timeout is cooperative; no result may prove that an external effect did or did not happen.

## Retention and recovery
Duplicate protection lasts only as long as records are kept. `PurgeTerminalAsync` removes only terminal records older than the supplied age and never purges `OutcomeUnknown`, `Executing`, `Registered` or `PendingApproval` records. `AgentShieldRecovery` marks expired executions as `OutcomeUnknown` and optionally purges terminal records; it never executes a handler again. The recommended retention starting point is 30 days, but applications must choose a retention policy appropriate to their reconciliation and audit requirements.

## Pending payloads
The payload holds the validated arguments as versioned JSON. You supply the protection (IPayloadProtector) and tenant-scoped access. If protection or decoding fails, the action is not executed.

DataFenceComponents Copyright (c) 2026 All rights reserved.

## Durable provider and recovery

SqlServerStore keeps every lifecycle transition in one short transaction, so duplicates are blocked across restarts and servers. A host calls AgentShieldRecovery on a schedule: expired executions become OutcomeUnknown for explicit reconciliation, and old terminal records are purged. Nothing is ever re-executed automatically.

## Users and audit sink

AgentShield does not store or register users. Your application signs the user in and passes a `Caller` (for example from `Caller.FromPrincipal`). The audit sink is `IAuditLog`, set on `AgentShieldOptions.AuditLog`. The included `AuditLog` writes one line per event to a file and can be read back with `Read`, `Find`, `Get`, `First`, `Last` and `Count`. Every event carries the component name, a correlation id (the action id) and the caller id as a hash by default, and never carries the values the AI sent. With `tamperEvident: true` it chains each event to the previous one with SHA-256, and `Verify` checks the remaining chain for inconsistencies. It cannot detect removal of final entries, an empty replacement, or wholesale replacement with a newly constructed chain without an independently protected checkpoint. A 32-byte key optionally encrypts each line. This is tamper-evident, not tamper-proof, and it reduces risk. A failed audit write is reported in the result and does not change the execution status.
