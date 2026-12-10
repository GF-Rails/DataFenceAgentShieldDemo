// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        // This demo shows the audit log. You give AuditLog a file name, AgentShield writes its
        // decisions to it, and you read them back with the AuditLog methods Read, Find, Get, First,
        // Last and Count. A log created as tamper-evident can also be checked with Verify.
        // The log is the result, so the examples print the log and not the status.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var alice = Caller.Create("alice");

            Console.WriteLine("1. Automatically writes to the audit file");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message, Run
            // Runs a refund of 20 on a shield with an audit log, then reads the log.
            // The log has an entry for each step AgentShield took.

            var log1 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options1 = new AgentShieldOptions();
            options1.AuditLog = log1;

            var shield1 = new AgentShield(options1);
            shield1.Allow<Refund>(myCode.IssueRefund);
            shield1.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":20}");
            foreach (var entry in log1.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("2. The log records which user made the request");
            // API: Caller.Create, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.CallerId, Run
            // Runs a refund for alice with the caller written as it is, then reads the log.
            // Every entry names alice as the caller. Without Raw the caller is a hash.

            var log2 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options2 = new AgentShieldOptions();
            options2.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options2.AuditLog = log2;

            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(myCode.IssueRefund);
            shield2.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":20}");
            foreach (var entry in log2.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} caller={entry.CallerId}");
            Console.WriteLine();

            Console.WriteLine("3. Write adds your own note to the log");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Write, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message
            // Writes a note of your own to the log, then reads the log.
            // The note is an entry in the log, next to the entries AgentShield writes.

            var log3 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);

            log3.Write("Nightly import finished.");
            foreach (var entry in log3.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("4. Read with an event type returns only that type");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEventType.ExecutionCompleted, AuditEntry.Number, AuditEntry.Type, Run
            // Runs a refund, then reads only the entries for a completed execution.
            // Only one entry is shown, because the other entries have a different type.

            var log4 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options4 = new AgentShieldOptions();
            options4.AuditLog = log4;

            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(myCode.IssueRefund);
            shield4.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}");
            foreach (var entry in log4.Read(AuditEventType.ExecutionCompleted))
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            Console.WriteLine();

            Console.WriteLine("5. Find returns the entries that mention a text");
            // API: Caller.Create, AgentShieldOptions.AuditCallerIdMode, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Find, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, Run
            // Runs a refund for alice and one for bob, then finds the entries of bob.
            // Only the entries of bob are shown.

            var log5 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options5 = new AgentShieldOptions();
            options5.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options5.AuditLog = log5;

            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(myCode.IssueRefund);
            var bob5 = Caller.Create("bob");
            shield5.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":20}");
            shield5.Run(bob5, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":20}");
            foreach (var entry in log5.Find("bob"))
                Console.WriteLine($"   {entry.Number} {entry.Type} caller={entry.CallerId}");
            Console.WriteLine();

            Console.WriteLine("6. Get returns the entry with the number you give");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Get, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message, Run
            // Runs a refund, then gets entry number 2 from the log.
            // Entries are numbered from 1, so only that one entry is shown.

            var log6 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options6 = new AgentShieldOptions();
            options6.AuditLog = log6;

            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(myCode.IssueRefund);
            shield6.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":20}");
            var entry6 = log6.Get(2);
            Console.WriteLine($"   {entry6?.Number} {entry6?.Type} {entry6?.Message}");
            Console.WriteLine();

            Console.WriteLine("7. First and Last return the oldest and newest");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.First, AuditLog.Last, AuditEntry.Number, AuditEntry.Type, Run
            // Runs a refund, then reads the first entry and the last entry.
            // The first entry is the oldest and the last entry is the newest.

            var log7 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options7 = new AgentShieldOptions();
            options7.AuditLog = log7;

            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(myCode.IssueRefund);
            shield7.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":20}");
            foreach (var entry in log7.First(1))
                Console.WriteLine($"   First: {entry.Number} {entry.Type}");
            foreach (var entry in log7.Last(1))
                Console.WriteLine($"   Last:  {entry.Number} {entry.Type}");
            Console.WriteLine();

            Console.WriteLine("8. Count returns the number of entries in the log");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Count, Run
            // Runs two refunds, counting the entries after each.
            // The count grows with every request.

            var log8 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options8 = new AgentShieldOptions();
            options8.AuditLog = log8;

            var shield8 = new AgentShield(options8);
            shield8.Allow<Refund>(myCode.IssueRefund);
            shield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":20}");
            Console.WriteLine($"   Entries after one refund:  {log8.Count()}");
            shield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":20}");
            Console.WriteLine($"   Entries after two refunds: {log8.Count()}");
            Console.WriteLine();

            Console.WriteLine("9. Append mode adds to the end of an existing log");
            // API: AuditLog, AuditLogMode.Create, AuditLogMode.Append, AuditLog.Write, AuditLog.Read, AuditEntry.Number, AuditEntry.Message
            // Writes a note, opens the same file again in Append mode, writes a second note, then reads.
            // Both notes are in the log, because Append keeps what the file already holds.

            var log9a = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            log9a.Write("First note.");
            var log9b = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Append);
            log9b.Write("Second note.");
            foreach (var entry in log9b.Read())
                Console.WriteLine($"   {entry.Number} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("10. A tamper-evident log is verified and passes");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Verify, Run
            // Runs a refund on a tamper-evident log, then verifies it.
            // Verify returns True because no line was changed.

            var log10 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options10 = new AgentShieldOptions();
            options10.AuditLog = log10;

            var shield10 = new AgentShield(options10);
            shield10.Allow<Refund>(myCode.IssueRefund);
            shield10.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48222\",\"amount\":20}");
            Console.WriteLine(log10.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("11. The audit file holds no arguments");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, Run
            // Runs a refund for order ORD-48223 of 55, then reads the log and the file.
            // The order id is not in the file, so the log can be shared without the data of the request.

            var log11 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options11 = new AgentShieldOptions();
            options11.AuditLog = log11;

            var shield11 = new AgentShield(options11);
            shield11.Allow<Refund>(myCode.IssueRefund);
            shield11.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48223\",\"amount\":55}");
            foreach (var entry in log11.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            Console.WriteLine($"   The file holds the order id: {File.ReadAllText("agentshield-audit-demo.log").Contains("ORD-48223")}");
            Console.WriteLine();

            Console.WriteLine("12. Every entry of one action has one correlation id");
            // API: Caller.Create, AgentShieldOptions.ApproverGroup, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CorrelationId, Run, Approve
            // Runs a refund of 800 that waits, then maria, a manager, approves it.
            // Read as: "for a refund, if its amount is over 100 then it needs approval, otherwise it passes".
            // All entries of the action show the same correlation id.

            var log12 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options12 = new AgentShieldOptions();
            options12.ApproverGroup = "Managers";
            options12.AuditLog = log12;

            var shield12 = new AgentShield(options12);
            var tool12 = shield12.Allow<Refund>(myCode.IssueRefund);
            tool12.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager12 = Caller.Create("maria", "Managers");
            var waiting12 = shield12.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48224\",\"amount\":800}");
            shield12.Approve(manager12, waiting12.ApprovalId!);
            foreach (var entry in log12.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.CorrelationId}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) An unregistered tool is refused and the log shows it");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message, Run
            // The AI asks for DeleteAllOrders, which was never registered, then the log is read.
            // The refusal is an entry in the log.

            var log13 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options13 = new AgentShieldOptions();
            options13.AuditLog = log13;

            var shield13 = new AgentShield(options13);
            shield13.Allow<Refund>(myCode.IssueRefund);
            shield13.Run(alice, "DeleteAllOrders", "{}");
            foreach (var entry in log13.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type} {entry.Message}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) A failing audit log never changes the decision");
            // API: AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AgentShieldResult.Audit
            // Sets an audit log that throws, then a refund for a TEST order is denied by a rule.
            // Read as: "for a refund, if its order id contains TEST then it is denied".
            // It is still blocked, and Audit says the log failed.

            var options14 = new AgentShieldOptions();
            options14.AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full"));

            var shield14 = new AgentShield(options14);
            var tool14 = shield14.Allow<Refund>(myCode.IssueRefund);
            tool14.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");
            var result14 = shield14.Run(alice, "IssueRefund", "{\"orderId\":\"TEST-1\",\"amount\":20}");
            Console.WriteLine($"   Status: {result14.Status}");
            Console.WriteLine($"   Audit:  {result14.Audit}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) An edited line of the tamper-evident log is reported");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Verify, Run
            // Runs a refund on a tamper-evident log, edits one line of the file, then verifies.
            // Verify returns False because a line was changed.

            var log15 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options15 = new AgentShieldOptions();
            options15.AuditLog = log15;

            var shield15 = new AgentShield(options15);
            shield15.Allow<Refund>(myCode.IssueRefund);
            shield15.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48225\",\"amount\":30}");
            File.WriteAllText("agentshield-audit-demo.log", File.ReadAllText("agentshield-audit-demo.log").Replace("AgentShield", "Tampered"));
            Console.WriteLine(log15.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A deleted line of the tamper-evident log is reported");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Verify, Run
            // Runs a refund on a tamper-evident log, deletes its first line, then verifies.
            // Verify returns False because a line is missing.

            var log16 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options16 = new AgentShieldOptions();
            options16.AuditLog = log16;

            var shield16 = new AgentShield(options16);
            shield16.Allow<Refund>(myCode.IssueRefund);
            shield16.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48226\",\"amount\":30}");
            shield16.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48229\",\"amount\":30}");
            File.WriteAllLines("agentshield-audit-demo.log", File.ReadAllLines("agentshield-audit-demo.log").Skip(1));
            Console.WriteLine(log16.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) Swapped lines of the tamper-evident log are reported");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Verify, Run
            // Runs a refund on a tamper-evident log, swaps its first two lines, then verifies.
            // Verify returns False because the lines are out of order.

            var log17 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create, tamperEvident: true);
            var options17 = new AgentShieldOptions();
            options17.AuditLog = log17;

            var shield17 = new AgentShield(options17);
            shield17.Allow<Refund>(myCode.IssueRefund);
            shield17.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48227\",\"amount\":30}");
            shield17.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48228\",\"amount\":30}");
            var lines17 = File.ReadAllLines("agentshield-audit-demo.log");
            File.WriteAllLines("agentshield-audit-demo.log", new[] { lines17[1], lines17[0] }.Concat(lines17.Skip(2)));
            Console.WriteLine(log17.Verify() ? "   Tamper Evident log is valid" : "   Tamper Evident log is NOT valid");
            Console.WriteLine();
        }
    }
}
