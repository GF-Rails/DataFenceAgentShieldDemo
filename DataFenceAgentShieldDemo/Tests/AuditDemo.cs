// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        // This demo shows how every decision AgentShield makes is written to an audit file. You give
        // AuditLog a file name, AgentShield writes its decisions to it, and you read them back with
        // AuditLog methods.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";
            var mainLog = new AuditLog(Path.Combine(Path.GetTempPath(), "agentshield-audit-demo.log"), AuditLogMode.Create);
            options.AuditLog = mainLog;
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice = Caller.Create("alice");

            Console.WriteLine("1. (approved) A refund of 20 is allowed.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 20, below the rule's limit of 100.
            // It is approved because 20 is not over 100, and the audit log receives the decision.

            var aiTool1 = "IssueRefund";

            var result1 = shield.Run(alice, aiTool1, "{\"orderId\":\"ORD-48213\",\"amount\":20}");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A refund of 800 waits, then the manager approves it");
            // API: Caller.Create, Run, Approve, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // A refund of 800 waits, then Maria, a manager in the Managers group, approves it.
            // It is approved because a manager decided, and the audit log receives each decision.

            var aiTool2 = "IssueRefund";
            var manager2 = Caller.Create("maria", "Managers");
            var waiting2 = shield.Run(alice, aiTool2, "{\"orderId\":\"ORD-48214\",\"amount\":800}");

            var result2 = shield.Approve(manager2, waiting2.ApprovalId!);
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A refund of 450 waits, then two managers approve");
            // API: Caller.Create, Run, Approve, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // A refund of 450 waits, then Tom, another manager in the Managers group, approves it.
            // It is approved because any manager may decide, and the audit log shows who decided.

            var aiTool3 = "IssueRefund";
            var secondManager3 = Caller.Create("tom", "Managers");
            var third3 = shield.Run(alice, aiTool3, "{\"orderId\":\"ORD-48215\",\"amount\":450}");

            var result3 = shield.Approve(secondManager3, third3.ApprovalId!);
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Writes to the audit file, which holds no arguments");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message, Run, AgentShieldResult.Status
            // A refund of 55 for order ORD-48221 runs, and the audit file is read.
            // It is approved, and no entry holds the order id or the amount.

            var path4 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log4 = new AuditLog(path4, AuditLogMode.Create);
            var options4 = new AgentShieldOptions();
            options4.TestMode = true;
            options4.AuditLog = log4;

            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(myCode.IssueRefund);
            var result4 = shield4.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":55}");
            Console.WriteLine("   Status: " + result4.Status);
            foreach (var entry4 in log4.Read())
                Console.WriteLine("   " + entry4.Number + " " + entry4.Type + " " + entry4.Message);
            Console.WriteLine("   The file holds the order id: " + File.ReadAllText(path4).Contains("ORD-48221"));
            File.Delete(path4);
            Console.WriteLine();

            Console.WriteLine("5. (approved) The signed-in user is written as the caller id.");
            // API: Caller.FromPrincipal, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.CallerId, Run, AgentShieldResult.Status
            // The signed-in user alice is converted to a caller, and a refund of 20 runs.
            // It is approved, and the entries carry a caller id made from the user.

            var path5 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log5 = new AuditLog(path5, AuditLogMode.Create);
            var options5 = new AgentShieldOptions();
            options5.TestMode = true;
            options5.AuditLog = log5;

            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(myCode.IssueRefund);
            var caller5 = Caller.FromPrincipal(DemoOnly.GetUser("alice"));
            var result5 = shield5.Run(caller5, "IssueRefund", "{\"orderId\":\"ORD-48222\",\"amount\":20}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   Caller id: " + log5.First(1)[0].CallerId[..8] + "..");
            File.Delete(path5);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Every entry of one action has one correlation id");
            // API: Caller.Create, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Type, AuditEntry.CorrelationId, Run, Approve, AgentShieldResult.Status
            // A refund of 800 waits and a manager approves it, so the action writes several entries.
            // It is approved, and all entries show the same correlation id, which is the action id.

            var path6 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log6 = new AuditLog(path6, AuditLogMode.Create);
            var options6 = new AgentShieldOptions();
            options6.TestMode = true;
            options6.ApproverGroup = "Managers";
            options6.AuditLog = log6;

            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager6 = Caller.Create("maria", "Managers");
            var waiting6 = shield6.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48223\",\"amount\":800}");
            var result6 = shield6.Approve(manager6, waiting6.ApprovalId!);
            Console.WriteLine("   Status: " + result6.Status);
            foreach (var entry6 in log6.Read())
                Console.WriteLine("   " + entry6.Number + " " + entry6.Type + " correlation=" + entry6.CorrelationId[..8] + "..");
            Console.WriteLine("   One correlation id for all entries: " + (log6.Read().Select(x6 => x6.CorrelationId).Distinct().Count() == 1));
            File.Delete(path6);
            Console.WriteLine();

            Console.WriteLine("7. (approved) The caller is a hash, or the name in Raw mode");
            // API: Caller.Create, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.First, AuditEntry.CallerId, Run, AgentShieldResult.Status
            // The same refund of 20 runs for alice twice, once by default and once in Raw mode.
            // It is approved both times; only the caller id in the file differs.

            var path7 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log7 = new AuditLog(path7, AuditLogMode.Create);
            var options7 = new AgentShieldOptions();
            options7.TestMode = true;
            options7.AuditLog = log7;
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(myCode.IssueRefund);
            var result7 = shield7.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48224\",\"amount\":20}");

            var rawPath7 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var rawLog7 = new AuditLog(rawPath7, AuditLogMode.Create);
            var rawOptions7 = new AgentShieldOptions();
            rawOptions7.TestMode = true;
            rawOptions7.AuditCallerIdMode = AuditCallerIdMode.Raw;
            rawOptions7.AuditLog = rawLog7;
            var rawShield7 = new AgentShield(rawOptions7);
            rawShield7.Allow<Refund>(myCode.IssueRefund);
            var rawResult7 = rawShield7.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48225\",\"amount\":20}");
            Console.WriteLine("   Status:  " + result7.Status + " and " + rawResult7.Status);
            Console.WriteLine("   Default: " + log7.First(1)[0].CallerId);
            Console.WriteLine("   Raw:     " + rawLog7.First(1)[0].CallerId);
            File.Delete(path7);
            File.Delete(rawPath7);
            Console.WriteLine();

            Console.WriteLine("8. (approved) Find returns the entries that mention a text.");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Find, AuditEntry.Number, AuditEntry.Type, AuditEntry.Message, Run, AgentShieldResult.Status
            // Two refunds run, and the file is searched for the text ExecutionCompleted.
            // Only the entries that mention the text are shown.

            var path8 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log8 = new AuditLog(path8, AuditLogMode.Create);
            var options8 = new AgentShieldOptions();
            options8.TestMode = true;
            options8.AuditLog = log8;

            var shield8 = new AgentShield(options8);
            shield8.Allow<Refund>(myCode.IssueRefund);
            var first8 = shield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":40}");
            var second8 = shield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":40}");
            Console.WriteLine("   Status: " + first8.Status + " and " + second8.Status);
            foreach (var entry8 in log8.Find("ExecutionCompleted"))
                Console.WriteLine("   " + entry8.Number + " " + entry8.Type + " " + entry8.Message);
            File.Delete(path8);
            Console.WriteLine();

            Console.WriteLine("9. (approved) A tamper-evident file log is checked with Verify");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Verify, AgentShieldOptions.AuditLog
            // A refund of 30 is approved and written to a hash-chained file.
            // Verify returns true because no line of the file was changed.

            var path9 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options9 = new AgentShieldOptions();
            options9.TestMode = true;
            var log9 = new AuditLog(path9, AuditLogMode.Create, tamperEvident: true);
            options9.AuditLog = log9;
            var shield9 = new AgentShield(options9);
            shield9.Allow<Refund>(myCode.IssueRefund);

            var result9 = shield9.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":30}");
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   Verify: " + log9.Verify());
            File.Delete(path9);
            Console.WriteLine();

            Console.WriteLine("10. (approved) Read returns every entry of the audit file.");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, Run, AgentShieldResult.Status
            // A refund of 30 is approved on a shield with an audit file, then the file is read.
            // The file holds one entry for each step the action went through.

            var path10 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log10 = new AuditLog(path10, AuditLogMode.Create);
            var options10 = new AgentShieldOptions();
            options10.TestMode = true;
            options10.AuditLog = log10;
            var shield10 = new AgentShield(options10);
            shield10.Allow<Refund>(myCode.IssueRefund);

            var result10 = shield10.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":30}");
            Console.WriteLine("   Status: " + result10.Status);
            foreach (var entry in log10.Read())
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            File.Delete(path10);
            Console.WriteLine();

            Console.WriteLine("11. (approved) Read with an event type returns only that type.");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEventType.ExecutionCompleted, AuditEntry.Number, AuditEntry.Type, Run
            // A refund of 30 is approved, then only the execution completed entries are read.
            // One entry is shown, because the other entries of the action have different types.

            var path11 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log11 = new AuditLog(path11, AuditLogMode.Create);
            var options11 = new AgentShieldOptions();
            options11.TestMode = true;
            options11.AuditLog = log11;
            var shield11 = new AgentShield(options11);
            shield11.Allow<Refund>(myCode.IssueRefund);

            var result11 = shield11.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":30}");
            Console.WriteLine("   Status: " + result11.Status);
            foreach (var entry in log11.Read(AuditEventType.ExecutionCompleted))
                Console.WriteLine($"   {entry.Number} {entry.Type}");
            File.Delete(path11);
            Console.WriteLine();

            Console.WriteLine("12. (approved) Count returns the number of entries in the file");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Count, Run
            // Two refunds of 30 are approved, then the entries of the file are counted.
            // The count grows with every step of every action.

            var path12 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var log12 = new AuditLog(path12, AuditLogMode.Create);
            var options12 = new AgentShieldOptions();
            options12.TestMode = true;
            options12.AuditLog = log12;
            var shield12 = new AgentShield(options12);
            shield12.Allow<Refund>(myCode.IssueRefund);

            var first12 = shield12.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48222\",\"amount\":30}");
            var second12 = shield12.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48223\",\"amount\":30}");
            Console.WriteLine("   Status: " + first12.Status + " and " + second12.Status);
            Console.WriteLine("   Entries: " + log12.Count());
            File.Delete(path12);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) A refund of 900 waits, then the manager rejects it");
            // API: Caller.Create, Run, Reject, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 900 waits, then Maria, a manager in the Managers group, rejects it.
            // It is blocked because a rejected request is never run, and the log records it.

            var aiTool13 = "IssueRefund";
            var manager13 = Caller.Create("maria", "Managers");
            var second13 = shield.Run(alice, aiTool13, "{\"orderId\":\"ORD-48216\",\"amount\":900}");

            var result13 = shield.Reject(manager13, second13.ApprovalId!);
            Console.WriteLine("   Status: " + result13.Status);
            Console.WriteLine("   ErrorCode: " + result13.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result13.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) The AI asks for a tool that is not registered");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for DeleteEverything, a tool that was never registered.
            // It is blocked because the tool is not registered, and the log records the refusal.

            var result14 = shield.Run(alice, "DeleteEverything", "{}");
            Console.WriteLine("   Status: " + result14.Status);
            Console.WriteLine("   ErrorCode: " + result14.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result14.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) A refund of 700 waits, then a non-manager approves");
            // API: Run, Approve, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 700 waits, then Alice tries to approve it.
            // It is blocked because only people in Managers may approve, and it is logged.

            var aiTool15 = "IssueRefund";
            var fourth15 = shield.Run(alice, aiTool15, "{\"orderId\":\"ORD-48217\",\"amount\":700}");

            var result15 = shield.Approve(alice, fourth15.ApprovalId!);
            Console.WriteLine("   Status: " + result15.Status);
            Console.WriteLine("   ErrorCode: " + result15.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result15.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) The audit log throws, and the request stays refused");
            // API: AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage, AgentShieldResult.Audit
            // Sets an audit log that throws, then a refund for a TEST order is denied by a rule.
            // It is blocked, a failing audit log never changes the decision, and Audit says Failed.

            var options16 = new AgentShieldOptions();
            options16.TestMode = true;
            options16.AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full"));
            var shield16 = new AgentShield(options16);
            var tool16 = shield16.Allow<Refund>(myCode.IssueRefund);
            tool16.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");

            var result16 = shield16.Run(alice, "IssueRefund", "{\"orderId\":\"TEST-1\",\"amount\":20}");
            Console.WriteLine("   Status: " + result16.Status);
            Console.WriteLine("   ErrorCode: " + result16.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result16.SafeMessage);
            Console.WriteLine("   Audit: " + result16.Audit);
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A line of the tamper-evident log is edited");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // A refund of 30 is written to a hash-chained file, then the file is edited.
            // It is blocked because each line holds a hash of its content, so Verify returns false.

            var path17 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options17 = new AgentShieldOptions();
            options17.TestMode = true;
            var log17 = new AuditLog(path17, AuditLogMode.Create, tamperEvident: true);
            options17.AuditLog = log17;
            var shield17 = new AgentShield(options17);
            shield17.Allow<Refund>(myCode.IssueRefund);

            var result17 = shield17.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48225\",\"amount\":30}");
            Console.WriteLine("   Status: " + result17.Status);
            File.WriteAllText(path17, File.ReadAllText(path17).Replace("AgentShield", "Tampered"));
            Console.WriteLine("   Verify: " + log17.Verify());
            File.Delete(path17);
            Console.WriteLine();

            Console.WriteLine("18. (blocked) The first line of the tamper-evident log is deleted");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // Refunds of 30 and 31 are written to a hash-chained file, then line one is deleted.
            // It is blocked because each line must follow the one before, so Verify returns false.

            var path18 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options18 = new AgentShieldOptions();
            options18.TestMode = true;
            var log18 = new AuditLog(path18, AuditLogMode.Create, tamperEvident: true);
            options18.AuditLog = log18;
            var shield18 = new AgentShield(options18);
            shield18.Allow<Refund>(myCode.IssueRefund);

            var result18 = shield18.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48226\",\"amount\":30}");
            shield18.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48228\",\"amount\":31}");
            Console.WriteLine("   Status: " + result18.Status);
            File.WriteAllLines(path18, File.ReadAllLines(path18).Skip(1));
            Console.WriteLine("   Verify: " + log18.Verify());
            File.Delete(path18);
            Console.WriteLine();

            Console.WriteLine("19. (blocked) Two lines of the tamper-evident log are swapped");
            // API: AuditLog, AuditLogMode.Create, AuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // Refunds of 30 and 31 are written to a hash-chained file, then two lines are swapped.
            // It is blocked because each line must follow the one before, so Verify returns false.

            var path19 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options19 = new AgentShieldOptions();
            options19.TestMode = true;
            var log19 = new AuditLog(path19, AuditLogMode.Create, tamperEvident: true);
            options19.AuditLog = log19;
            var shield19 = new AgentShield(options19);
            shield19.Allow<Refund>(myCode.IssueRefund);

            var result19 = shield19.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48227\",\"amount\":30}");
            shield19.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48229\",\"amount\":31}");
            Console.WriteLine("   Status: " + result19.Status);
            string[] lines19 = File.ReadAllLines(path19);
            File.WriteAllLines(path19, new[] { lines19[1], lines19[0] }.Concat(lines19.Skip(2)));
            Console.WriteLine("   Verify: " + log19.Verify());
            File.Delete(path19);
            Console.WriteLine();
        }
    }
}
