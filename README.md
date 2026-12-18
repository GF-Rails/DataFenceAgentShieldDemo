# AgentShield

AgentShield authorizes AI-requested application functions before your code runs them. It is deterministic: typed argument validation and your own authorization rules, never an LLM judgment.

It complements DataFence.Guardrails and is independent of it.

Demo, protected DLLs and docs: https://github.com/GF-Rails/DataFenceAgentShieldDemo (this repository does not contain the source code).

## Users and the tamper-evident audit log

AgentShield does not store or register users. Your application signs the user in. Pass its ClaimsPrincipal directly (for example `HttpContext.User` in ASP.NET Core):

```csharp
using DataFence.AgentShield;

var result = shield.Run(HttpContext.User, "IssueRefund", json);
```

AgentShield takes the user id from the name identifier claim (or the name), the tenant from the `TenantId` claim, and the groups from the role claims. An anonymous principal gives an invalid caller, and the request is refused. `Caller.FromPrincipal`, `Caller.Create` and `Caller.CreateForTenant` still work as before. Direct principal calls are extension methods in the `DataFence.AgentShield` namespace.

Audit events carry the caller id as a lowercase hexadecimal hash by default, never the id itself. Set `AuditCallerIdKey` on `AgentShieldOptions` to use a keyed hash (HMAC-SHA256) that cannot be matched without the key, or set `AuditCallerIdMode` to `Raw` to write the id as it is. Every event carries the component name `AgentShield` and a correlation id, which is the action id, so all events of one action can be found together. The stored request keeps the real caller id.

`AuditLog` is an optional `IAuditLog` that writes every event to a file. With `tamperEvident: true` it writes a hash chain, and you can optionally encrypt it with a 32-byte key that you supply:

```csharp
var log = new AuditLog("audit.log", AuditLogMode.Create, tamperEvident: true);
options.AuditLog = log;
bool intact = log.Verify();
```

`Verify` checks that the lines present form an intact chain. It returns `false` for a missing or unreadable file, a wrong key, or a broken chain. It cannot detect removal of the final entries, replacement with an empty file, or wholesale replacement with a newly constructed chain without an independently protected checkpoint. It is tamper-evident, not immutable or tamper-proof, and it reduces risk.
## Before and after

Before: the rules for an AI-requested function are scattered through your code.

```csharp
if (amount > 100) { /* ask a manager */ }
if (orderId.StartsWith("blocked-")) { return "refused"; }
// ...and the same checks again somewhere else
issueRefund(orderId, amount);
```

After: register the function once and keep the rules together. AgentShield runs the function only when every rule allows it.

```csharp
var shield = new AgentShield();
var refund = shield.Tool<RefundArgs>("IssueRefund", r => issueRefund(r.OrderId, r.Amount));
refund.If("Amount > 100", Rules.NeedsApproval, "OverLimit");
refund.If("OrderId starts with blocked-", Rules.Deny, "BlockedOrder");

var result = shield.Run(user, toolNameFromAI, valuesFromAI);   // web servers: await shield.RunAsync(...)
```

You also get checks on the values the AI sends, human approval, protection against running the same request twice, and optional audit events for recorded lifecycle decisions.

## Status
Current source release: 1.1.7.

The core library targets .NET 8 and .NET 10. Dependency-injection helpers are included in `DataFence.AgentShield.dll`; the SQL Server adapter remains separate.

### Upgrading from a release with a separate DI DLL

Rebuild your application against the updated release. If you manually referenced `DataFence.AgentShield.DependencyInjection.dll`, remove that reference, including when you also use the NuGet package. The helpers remain in the `DataFence.AgentShield.DependencyInjection` namespace.

If you reference DLLs directly from the ZIP and use the DI or hosted-recovery helpers, ensure `Microsoft.Extensions.DependencyInjection.Abstractions` and `Microsoft.Extensions.Hosting.Abstractions` are available in your application. If they are not already provided by your host, add those NuGet packages using versions compatible with your other dependencies (at least 8.0.2 and 8.0.1, respectively). NuGet users receive these as dependencies of the AgentShield package. These abstractions do not provide a DI container; use your host's container or add `Microsoft.Extensions.DependencyInjection`.

## What it covers
- Explicit tool registration with a name, a contract version, a typed argument class, limits and policies.
- Host-authenticated caller and tenant identity. AI-supplied arguments never establish identity.
- Idempotent requests with a deterministic argument fingerprint.
- Human approval that returns PendingApproval and never waits.
- A tracked lifecycle that records completed, failed and unknown outcomes.

## What it does not do
- It does not promise exactly-once external effects. Advanced typed handlers receive the action id in `ToolInvocation<TArgs>` and can use it as the destination idempotency key; otherwise, use your own destination key or reconcile.
- It does not re-run an action after a lease expires.
- It does not encrypt pending payloads by default. Supply an `IPayloadProtector` for production data.

## SQL Server provider
SqlServerStore provides a durable SQL Server lifecycle store using the database clock. Call EnsureSchemaAsync once to create the table.

## Demo
The Demo project is a console menu with introductory and advanced examples, including rules, approvals, users, auditing, idempotency, payload protection, dependency injection, SQL Server and asynchronous calls. Every item except the SQL Server one uses the in-memory store and needs no database. The SQL Server item asks for a test database connection string, or you can press Enter to skip it.

## Quick start
You already have functions the AI may call. Register each one with AgentShield, add your rules, then pass the AI's request to Run (or RunAsync in a web server). Approve and Reject have the same pairs.

```csharp
var options = new AgentShieldOptions();
options.ApproverGroup = "Managers";   // only people in the Managers group may approve or reject. "Managers" is just an example: use any group name you like.
var shield = new AgentShield(options);

var refundTool = shield.Allow<RefundArgs>(refundService.IssueRefund);   // the AI asks for it by the method name, "IssueRefund"
// To choose the AI-facing name yourself, or to pass a lambda, use Tool instead:
// shield.Tool<RefundArgs>("IssueRefund", refund => refundService.IssueRefund(refund.OrderId, refund.Amount));
// If is a business rule for a request that is already valid. Read as: "if the amount is over 100, it needs approval".
refundTool.If("Amount > 100", Rules.NeedsApproval);
// Validate is not a rule. It checks that the values from the AI are well formed, and refuses a bad request outright.
// Read as: "if the amount is 0 or less, the request is bad: refuse it with this message".
refundTool.Validate("Amount <= 0", "The amount must be greater than zero.");

var user = Caller.Create("user-1001");   // who is asking, from your own sign-in, never from the AI
var maria = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers
var result = shield.Run(user, toolNameFromAI, valuesFromAI);   // web servers: await shield.RunAsync(...)
```

toolNameFromAI and valuesFromAI are exactly what the AI sent: the tool name and the values as JSON. Everything else is your application. AgentShield checks the values, runs your rules in the order written, and then runs your function, asks for approval, or denies the request. Rule names are 1 to 64 letters, digits, underscore or hyphen, and a denial or approval request reports the rule name. Add a reason with Rules.Deny("reason") or Rules.NeedsApproval("reason"): the message then reads "Rule name: reason". Do not put secrets in a reason, because the result can reach the AI. A wrong property name does not throw: the tool refuses every request until it is fixed, and shield.Check() lists what is wrong (print it once after setup). Amount is a plain number. AgentShield does not know its currency, so say which one your method uses in the tool description you give the AI.

Settings (RequestStatus, UserAuthorization, ApproverGroup, PayloadProtection, AuditLog, Clock, ApprovalLifetime, ExecutionLeaseMargin, RequireDifferentApprover, AuditCallerIdMode, AuditCallerIdKey) are set on AgentShieldOptions. AgentShield validates them and keeps its own copy when it is created, so changing the options object afterwards has no effect. Every setting is optional. With no settings the facade keeps request state in memory, allows users to use tools and supplies a pass-through payload handler; by default the requester cannot approve their own request. Pending values are not encrypted by that handler. State is lost when the program ends. Before production, configure a suitable RequestStatus, UserAuthorization (and, if needed, ApproverGroup), and an IPayloadProtector appropriate for your data.

The group name is yours to choose. "Managers" in these examples is only an example. Use whatever name your sign-in system already uses for the people who may approve, for example "Approvers", "Finance" or "Support-Leads". AgentShield only compares the name text exactly (capital letters matter), so the name you set in options.ApproverGroup must be the same text that you put on the manager's Caller.

## Options are fixed at construction

AgentShield copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new AgentShield from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## Two ways to write a rule

A rule decides whether a request is allowed. To decide, it needs facts. Where those facts come from tells you which kind of rule to write.

**1. The facts are in the request: write the rule as text**

When the AI asks for a refund, it sends an order id and an amount. If your rule only needs those two things, write it as one line of text:

```csharp
tool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
```

Read as: "if the amount is over 100, a person must approve it".

The amount is part of the request, so AgentShield can check it for you. You write no code of your own. See RulesDemo.

**2. The facts are in your own system: write the rule as a method**

Sometimes the request is not enough. Take the rule "people may only refund their own orders". The request names an order, but it does not say who owns it. Only your database knows that.

AgentShield cannot look inside your database, and a line of text cannot either. So you write a small method of your own that:

1. looks up the owner of the order in your database,
2. compares the owner with the person who is signed in, and
3. answers Pass or Deny.

Then you give that method to AgentShield:

```csharp
refundTool.Rule("OwnOrderOnly", myDatabase.CheckOrderOwner);
```

Read as: "before refunding, run my CheckOrderOwner method; if it says Deny, refuse the request". See YourOwnRuleDemo.

**How to choose**

Ask yourself: "Does the request contain everything this rule needs to know?"

- **Yes:** write a text rule.
- **No, I have to look something up in my own system:** write a method.

## Idempotency key

"Idempotency" is a standard software term, not an AI term. Payment and ordering systems have used it for years. It means that sending the same request twice has the same effect as sending it once.

This matters because requests do get sent twice: a network call is retried, or the AI asks again. Without protection, a customer could be refunded twice.

You protect against that by giving each request a key you choose. The key is the last value you pass to Run. Build it from your own data, so the same order always produces the same key:

```csharp
var result = shield.Run(user, toolNameFromAI, valuesFromAI, "refund-ORD-48213");
```

What AgentShield does with it:

- **Same key, same values:** AgentShield returns the recorded state: for example, `InProgress`, `PendingApproval`, or a completed result with its replayable output. It does not execute a second time after execution has been claimed. Some replayed results do not repeat the original message or error code.
- **Same key, different values:** this is refused (error AST010), because one key must always mean one request.
- **No key:** AgentShield makes a new one for every call, so every call counts as a new request. Always pass a key when the same request could arrive twice.

A key belongs to one user in one tenant, so two users can use the same key text without affecting each other. Keys are kept with the saved record of the request. If you delete old records (RecoverAbandonedAsync with purgeOlderThan), the same key counts as new again after that.

## When a request needs approval

When a rule says NeedsApproval, the AgentShield facade saves the request, does not run your function, and returns PendingApproval if saving succeeds. It keeps one record per request in the store you chose (memory, or SQL Server), and that record also prevents a request being approved twice. The facade's default payload handler does not encrypt the saved values: configure an `IPayloadProtector` before using sensitive values or a persistent store. The advanced `AgentShieldEngine` instead requires a supplied protector for approval.

AgentShield does not send alerts, and it does not know your orders. Your application tells the manager and shows the order details. For the manager's screen, AgentShield gives you the list of what is waiting:

```csharp
var result = shield.Run(user, toolNameFromAI, valuesFromAI, "refund-ORD-48213");   // inspect result.Status

var maria = Caller.Create("maria", "Managers");   // from the manager's sign-in
var pending = shield.ListPending(maria);   // only what Maria may decide, oldest first
foreach (var waiting in pending)
    Console.WriteLine(waiting.ToolName + " asked by " + waiting.RequestedBy + ", key " + waiting.IdempotencyKey);
```

Each item has ApprovalId (the ID of that waiting request, which you pass to Approve or Reject), ToolName, RequestedBy, IdempotencyKey, RequestedUtc and ExpiresUtc. After Maria selects a request and decides to approve it, pass its id to `shield.Approve(maria, approvalId)` and check the returned status. If you still hold the result from Run, check that its status is PendingApproval before passing it: `shield.Approve(maria, result)`.

The list leaves out requests in other tenants, requests that have expired or were already decided, and requests the caller may not approve. By default it also leaves out the manager's own requests. It reads what is already saved and changes nothing. An empty list can also indicate a problem, so it is not proof that no requests exist.

The list does not include the values the AI sent. A configured protector determines how those values are protected in the store; the facade's default does not encrypt them. Build the key from your own data (for example refund-ORD-48213) and show your own order details next to the list.

## Audit log

When an audit destination is configured, AgentShield emits events for supported lifecycle transitions, including pending approval, denial, approval, rejection, expiry and execution outcomes. Some requests return before a lifecycle event is written, including invalid input and unregistered tools; do not treat this as a complete record of every request. `AuditLog` writes events to a file. You give it a file name, assign it to `options.AuditLog`, and read the entries back with its own methods.

```csharp
var log = new AuditLog("agentshield-audit.log", AuditLogMode.Append);
var options = new AgentShieldOptions();
options.AuditLog = log;
var shield = new AgentShield(options);
```

After some requests have run, read the log back:

```csharp
foreach (var entry in log.Read())
	Console.WriteLine(entry.Number + " " + entry.Type + " " + entry.CallerId);
```

`AuditLog` can also search and count. `Find("text")` returns the entries that mention a text, `Get(number)` returns one entry, `First(count)` and `Last(count)` return the oldest and the newest entries, and `Count()` returns the number of entries. `Write("note")` adds a note of your own.

AgentShield does not automatically add the request arguments or output to an audit event. Application-supplied rule reasons, policy messages and notes can still contain sensitive data, so keep them safe. `AuditEvent` has `State` and `ErrorCode` properties, but the file-backed `AuditLog` does not currently include those properties in `AuditEntry`.

Good to know:

- By default the log is a plain file. Create it with `tamperEvident: true` to chain every line to the previous one with a hash, and check it with `Verify()`. This reduces risk but cannot detect removal of the final entries or wholesale replacement without an independently protected checkpoint.
- Pass a 32-byte `encryptionKey` to encrypt every line.
- `AuditLogMode.Append` continues an existing file, and `AuditLogMode.Create` starts a new one.
- Use a full path such as C:\Logs\agentshield-audit.log in a real application. A relative name is created in the application's current folder.
- The file keeps growing. Someone has to archive or delete old files.
- If writing fails, for example the disk is full, the execution decision is not turned into a failure. When an audit outcome is returned with the corresponding result, `AgentShieldResult.Audit` reports the failure; not every audit attempt is reflected in the final result.
- To send decisions somewhere else, such as a database table, implement `IAuditLog` with one method, `Write`, and assign it to `options.AuditLog`.

## Error codes
(ASA010 is a rule answer; ASA011 and ASA012 mean a setup mistake, see shield.Check())

Release version: 1.1.8
