// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        // This demo shows the audit log. You give AuditLog a file name, AgentShield writes its
        // lifecycle events to it, and you read entries with methods such as Read and Find. A log
        // created as tamper-evident can also be checked with Verify to inspect its remaining chain.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Read an audit log");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Runs a refund of 20 on a shield with an audit log, then reads the log.
            // Recorded lifecycle events can be read from the log.

            var log1 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options1 = new AgentShieldOptions();
            options1.AuditLog = log1;
            var shield1 = new AgentShield(options1);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice1 = Caller.Create("alice");
            shield1.Run(alice1, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":20}");

            foreach (var entry in log1.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Read the caller from the log");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId
            // Runs a refund for alice with the caller written as it is, then reads the log.
            // Raw mode writes the caller id without hashing it.

            var log2 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options2 = new AgentShieldOptions();
            options2.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options2.AuditLog = log2;
            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice2 = Caller.Create("alice");
            shield2.Run(alice2, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":20}");

            foreach (var entry in log2.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} caller={entry.CallerId}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Write your own note to the log");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Write, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Writes a note of your own to the log, then reads the log.
            // The note appears as an entry in the log.

            var log3 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);

            log3.Write("Nightly import finished.");
            foreach (var entry in log3.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Read entries of one event type");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Read, AuditEventType.ExecutionCompleted, AuditEntry.Number, AuditEntry.Type
            // Runs a refund, then reads only the entries for a completed execution.
            // Read filters the entries by the requested type.

            var log4 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options4 = new AgentShieldOptions();
            options4.AuditLog = log4;
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice4 = Caller.Create("alice");
            shield4.Run(alice4, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}");

            foreach (var entry in log4.Read(AuditEventType.ExecutionCompleted))
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) Find entries containing text");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Find, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId
            // Runs a refund for alice and one for bob, then finds the entries of bob.
            // Find returns entries whose text contains bob, ignoring case.

            var log5 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options5 = new AgentShieldOptions();
            options5.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options5.AuditLog = log5;
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice5 = Caller.Create("alice");
            var bob5 = Caller.Create("bob");
            shield5.Run(alice5, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":20}");
            shield5.Run(bob5, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":20}");

            foreach (var entry in log5.Find("bob"))
                Console.WriteLine($"   {entry.Number} {entry.Type} caller={entry.CallerId}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) Get an entry by number");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Get, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Runs a refund, then gets entry number 1 from the log.
            // Get returns the entry with that number, or null if it is absent.

            var log6 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options6 = new AgentShieldOptions();
            options6.AuditLog = log6;
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice6 = Caller.Create("alice");
            shield6.Run(alice6, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":20}");

            var entry6 = log6.Get(1);
            Console.WriteLine($"   {entry6?.Number} {entry6?.Type} {entry6?.Message}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) Read the oldest and newest entries");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.First, AuditLog.Last, AuditEntry.Number, AuditEntry.Type
            // Runs a refund, then reads the first entry and the last entry.
            // The first entry is the oldest and the last entry is the newest.

            var log7 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options7 = new AgentShieldOptions();
            options7.AuditLog = log7;
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice7 = Caller.Create("alice");
            shield7.Run(alice7, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":20}");

            foreach (var entry in log7.First(1))
                Console.WriteLine($"   First: {entry.Number} {entry.Type}");
            foreach (var entry in log7.Last(1))
                Console.WriteLine($"   Last:  {entry.Number} {entry.Type}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) Count entries in the log");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Count
            // Runs a refund and counts the entries recorded in the log.
            // Count returns the number of entries.

            var log8 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options8 = new AgentShieldOptions();
            options8.AuditLog = log8;
            var shield8 = new AgentShield(options8);
            shield8.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice8 = Caller.Create("alice");
            shield8.Run(alice8, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":20}");

            Console.WriteLine($"   Entries: {log8.Count()}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) Append a note to an existing log");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Write, AuditLogMode.Append, AuditLog.Read, AuditEntry.Number, AuditEntry.Message
            // Writes a note, reopens the log in Append mode, and writes another note.
            // Append keeps the existing entry and adds the new one.

            var log9a = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            log9a.Write("First note.");
            var log9b = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Append);

            log9b.Write("Second note.");
            foreach (var entry in log9b.Read())
                Console.WriteLine($"   {entry.Number} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) Verify a tamper-evident log");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Verify
            // Runs a refund on a tamper-evident log, then verifies it.
            // Verify checks the chain of entries that remains.

            var log10 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options10 = new AgentShieldOptions();
            options10.AuditLog = log10;
            var shield10 = new AgentShield(options10);
            shield10.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice10 = Caller.Create("alice");
            shield10.Run(alice10, "IssueRefund", "{\"orderId\":\"ORD-48222\",\"amount\":20}");

            Console.WriteLine("   Valid: " + log10.Verify());
            Console.WriteLine();

            Console.WriteLine("11. (approved) Audit events omit tool arguments");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type
            // Runs a refund for order ORD-48223, then reads the log and the file.
            // AgentShield audit events do not include the tool arguments.

            var log11 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options11 = new AgentShieldOptions();
            options11.AuditLog = log11;
            var shield11 = new AgentShield(options11);
            shield11.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice11 = Caller.Create("alice");
            shield11.Run(alice11, "IssueRefund", "{\"orderId\":\"ORD-48223\",\"amount\":55}");

            foreach (var entry in log11.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            Console.WriteLine($"   The file holds the order id: {File.ReadAllText("agentshield-audit-demo.log").Contains("ORD-48223")}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) Read an action's correlation id");
            // API: AuditLog, AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AuditLogMode.Create, AgentShieldOptions.ApproverGroup, AgentShieldOptions.AuditLog, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CorrelationId
            // Runs a refund of 800 that waits, then maria, a manager, approves it.
            // The action's audit entries carry its correlation id.

            var log12 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options12 = new AgentShieldOptions();
            options12.ApproverGroup = "Managers";
            options12.AuditLog = log12;
            var shield12 = new AgentShield(options12);
            var tool12 = shield12.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool12.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice12 = Caller.Create("alice");
            var manager12 = Caller.Create("maria", "Managers");
            var waiting12 = shield12.Run(alice12, "IssueRefund", "{\"orderId\":\"ORD-48224\",\"amount\":800}");
            shield12.Approve(manager12, waiting12.ApprovalId!);

            foreach (var entry in log12.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.CorrelationId}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) An unregistered tool is refused before auditing");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage, AuditLog.Count
            // The AI asks for DeleteAllOrders, which was never registered, then the log is checked.
            // The request is refused before the audit log is called.

            var log13 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options13 = new AgentShieldOptions();
            options13.AuditLog = log13;
            var shield13 = new AgentShield(options13);
            shield13.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice13 = Caller.Create("alice");

            var result13 = shield13.Run(alice13, "DeleteAllOrders", "{}");
            Console.WriteLine("   Status: " + result13.Status);
            Console.WriteLine("   ErrorCode: " + result13.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result13.SafeMessage);
            Console.WriteLine("   Audit entries: " + log13.Count());
            Console.WriteLine();

            Console.WriteLine("14. (blocked) An audit failure does not change a denial");
            // API: AgentShieldOptions, DelegateAuditLog, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.AuditLog, ToolBuilder.If, Rules.Deny, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage, AgentShieldResult.Audit
            // Sets a failing audit log and denies a refund for a TEST order.
            // The denial remains in force and the result reports the audit outcome.

            var options14 = new AgentShieldOptions();
            options14.AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full"));
            var shield14 = new AgentShield(options14);
            var tool14 = shield14.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool14.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");
            var alice14 = Caller.Create("alice");

            var result14 = shield14.Run(alice14, "IssueRefund", "{\"orderId\":\"TEST-1\",\"amount\":20}");
            Console.WriteLine($"   Status: {result14.Status}");
            Console.WriteLine($"   ActionId: {result14.ActionId}");
            Console.WriteLine($"   ErrorCode: {result14.ErrorCode}");
            Console.WriteLine($"   SafeMessage: {result14.SafeMessage}");
            Console.WriteLine($"   Audit: {result14.Audit}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) An edited log entry fails verification");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Verify
            // Runs a refund on a tamper-evident log, edits an entry, and verifies the log.
            // Verify returns false when the chain no longer matches the changed entry.

            var log15 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options15 = new AgentShieldOptions();
            options15.AuditLog = log15;
            var shield15 = new AgentShield(options15);
            shield15.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice15 = Caller.Create("alice");
            shield15.Run(alice15, "IssueRefund", "{\"orderId\":\"ORD-48225\",\"amount\":30}");
            File.WriteAllText("agentshield-audit-demo.log", File.ReadAllText("agentshield-audit-demo.log").Replace("AgentShield", "Tampered"));

            Console.WriteLine("   Valid: " + log15.Verify());
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A missing first entry fails verification");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Verify
            // Runs refunds on a tamper-evident log, removes the first line, and verifies it.
            // Verify checks the remaining sequence and reports a broken chain.

            var log16 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options16 = new AgentShieldOptions();
            options16.AuditLog = log16;
            var shield16 = new AgentShield(options16);
            shield16.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice16 = Caller.Create("alice");
            shield16.Run(alice16, "IssueRefund", "{\"orderId\":\"ORD-48226\",\"amount\":30}");
            shield16.Run(alice16, "IssueRefund", "{\"orderId\":\"ORD-48229\",\"amount\":30}");
            File.WriteAllLines("agentshield-audit-demo.log", File.ReadAllLines("agentshield-audit-demo.log").Skip(1));

            Console.WriteLine("   Valid: " + log16.Verify());
            Console.WriteLine();

            Console.WriteLine("17. (blocked) Swapped entries fail verification");
            // API: AuditLog, AgentShieldOptions, AgentShield, Caller, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, Caller.Create, AuditLog.Verify
            // Runs refunds on a tamper-evident log, swaps its first two lines, and verifies it.
            // Verify checks the sequence and reports a broken chain.

            var log17 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options17 = new AgentShieldOptions();
            options17.AuditLog = log17;
            var shield17 = new AgentShield(options17);
            shield17.Allow<Refund>(new YourRefundCode().IssueRefund);
            var alice17 = Caller.Create("alice");
            shield17.Run(alice17, "IssueRefund", "{\"orderId\":\"ORD-48227\",\"amount\":30}");
            shield17.Run(alice17, "IssueRefund", "{\"orderId\":\"ORD-48228\",\"amount\":30}");
            var lines17 = File.ReadAllLines("agentshield-audit-demo.log");
            File.WriteAllLines("agentshield-audit-demo.log", new[] { lines17[1], lines17[0] }.Concat(lines17.Skip(2)));

            Console.WriteLine("   Valid: " + log17.Verify());
            Console.WriteLine();
        }
    }
}
