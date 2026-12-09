// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        // This demo shows how every decision AgentShield makes is written to an audit log that you
        // provide. Here the log prints each decision as a line starting with [audit], so you can
        // see approved, rejected and refused requests.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";
            options.AuditLog = new ConsoleAuditLog();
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

            Console.WriteLine("2. (approved) A refund of 800 waits, and then the manager approves it.");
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

            Console.WriteLine("3. (approved) A refund of 450 waits, and then a second manager approves it.");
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

            Console.WriteLine("4. (approved) The events never carry the arguments of the request.");
            // API: AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AuditEvent.Type, AuditEvent.ToolName, AuditEvent.State
            // A refund of 55 for order ORD-48221 runs, and the audit events are collected.
            // It is approved, and no event holds the order id or the amount, only tool and state.

            var events4 = new List<AuditEvent>();
            var options4 = new AgentShieldOptions();
            options4.TestMode = true;
            options4.AuditLog = new DelegateAuditLog(events4.Add);
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(myCode.IssueRefund);

            var result4 = shield4.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":55}");
            Console.WriteLine("   Status: " + result4.Status);
            foreach (AuditEvent ev4 in events4)
                Console.WriteLine("   Event: " + ev4.Type + " tool=" + ev4.ToolName + " state=" + ev4.State);
            Console.WriteLine("   An event holds the order id: " + System.Text.Json.JsonSerializer.Serialize(events4).Contains("ORD-48221"));
            Console.WriteLine();

            Console.WriteLine("5. (approved) The signed-in user is written as the caller id.");
            // API: Caller.FromPrincipal, AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AuditEvent.CallerId
            // The signed-in user alice is converted to a caller, and a refund of 20 runs.
            // It is approved, and the events carry a caller id made from the user.

            var events5 = new List<AuditEvent>();
            var options5 = new AgentShieldOptions();
            options5.TestMode = true;
            options5.AuditLog = new DelegateAuditLog(events5.Add);
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(myCode.IssueRefund);
            var caller5 = Caller.FromPrincipal(DemoOnly.GetUser("alice"));

            var result5 = shield5.Run(caller5, "IssueRefund", "{\"orderId\":\"ORD-48222\",\"amount\":20}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   Caller id: " + events5[0].CallerId[..8] + "..");
            Console.WriteLine();

            Console.WriteLine("6. (approved) Every event of one action carries the same correlation id.");
            // API: Caller.Create, AgentShieldOptions.AuditLog, DelegateAuditLog, Run, Approve, AgentShieldResult.Status, AuditEvent.Type, AuditEvent.CorrelationId
            // A refund of 800 waits and a manager approves it, so the action writes several events.
            // It is approved, and all events show the same correlation id, which is the action id.

            var events6 = new List<AuditEvent>();
            var options6 = new AgentShieldOptions();
            options6.TestMode = true;
            options6.ApproverGroup = "Managers";
            options6.AuditLog = new DelegateAuditLog(events6.Add);
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager6 = Caller.Create("maria", "Managers");
            var waiting6 = shield6.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48223\",\"amount\":800}");

            var result6 = shield6.Approve(manager6, waiting6.ApprovalId!);
            Console.WriteLine("   Status: " + result6.Status);
            foreach (AuditEvent ev6 in events6)
                Console.WriteLine("   Event: " + ev6.Type + " correlation=" + ev6.CorrelationId[..8] + "..");
            Console.WriteLine("   One correlation id for all events: " + (events6.Select(x6 => x6.CorrelationId).Distinct().Count() == 1));
            Console.WriteLine();

            Console.WriteLine("7. (approved) By default the caller is written as a hash, not as the user name.");
            // API: Caller.Create, AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AuditEvent.CallerId
            // A refund of 20 runs for alice, and the caller id of the event is compared with it.
            // It is approved, and the caller id is a hash that does not equal the user name.

            var events7 = new List<AuditEvent>();
            var options7 = new AgentShieldOptions();
            options7.TestMode = true;
            options7.AuditLog = new DelegateAuditLog(events7.Add);
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(myCode.IssueRefund);

            var result7 = shield7.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48224\",\"amount\":20}");
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   Caller id equals the user name: " + (events7[0].CallerId == "alice"));
            Console.WriteLine();

            Console.WriteLine("8. (approved) The caller id is written as a keyed hash, or as it is in Raw mode.");
            // API: AgentShieldOptions.AuditCallerIdKey, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, DelegateAuditLog, AuditEvent.Component, AuditEvent.CallerId, AuditEvent.CorrelationId
            // The same refund runs twice, once with a key and once in Raw mode.
            // It is approved both times; only the caller id in the audit event differs.

            var keyedEvents8 = new List<AuditEvent>();
            var keyedOptions8 = new AgentShieldOptions();
            keyedOptions8.TestMode = true;
            keyedOptions8.AuditCallerIdKey = "demo-key";
            keyedOptions8.AuditLog = new DelegateAuditLog(keyedEvents8.Add);
            var keyedShield8 = new AgentShield(keyedOptions8);
            keyedShield8.Allow<Refund>(myCode.IssueRefund);
            keyedShield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":40}");

            var rawEvents8 = new List<AuditEvent>();
            var rawOptions8 = new AgentShieldOptions();
            rawOptions8.TestMode = true;
            rawOptions8.AuditCallerIdMode = AuditCallerIdMode.Raw;
            rawOptions8.AuditLog = new DelegateAuditLog(rawEvents8.Add);
            var rawShield8 = new AgentShield(rawOptions8);
            rawShield8.Allow<Refund>(myCode.IssueRefund);
            rawShield8.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":40}");

            Console.WriteLine("   Component: " + keyedEvents8[0].Component);
            Console.WriteLine("   Keyed:     " + keyedEvents8[0].CallerId);
            Console.WriteLine("   Raw:       " + rawEvents8[0].CallerId);
            Console.WriteLine("   Correlation id: " + keyedEvents8[0].CorrelationId);
            Console.WriteLine();

            Console.WriteLine("9. (approved) The decisions are also written to a tamper-evident file log, and Verify checks the chain.");
            // API: TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, AgentShieldOptions.AuditLog
            // A refund of 30 is approved and written to a hash-chained file.
            // Verify returns true because no line of the file was changed.

            var path9 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options9 = new AgentShieldOptions();
            options9.TestMode = true;
            options9.AuditLog = new TamperEvidentFileAuditLog(path9);
            var shield9 = new AgentShield(options9);
            shield9.Allow<Refund>(myCode.IssueRefund);

            var result9 = shield9.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":30}");
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   Verify: " + TamperEvidentFileAuditLog.Verify(path9));
            File.Delete(path9);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) A refund of 900 waits, and then the manager rejects it.");
            // API: Caller.Create, Run, Reject, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 900 waits, then Maria, a manager in the Managers group, rejects it.
            // It is blocked because a rejected request is never run, and the log records it.

            var aiTool10 = "IssueRefund";
            var manager10 = Caller.Create("maria", "Managers");
            var second10 = shield.Run(alice, aiTool10, "{\"orderId\":\"ORD-48216\",\"amount\":900}");

            var result10 = shield.Reject(manager10, second10.ApprovalId!);
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for DeleteEverything, a tool that was never registered.
            // It is blocked because the tool is not registered, and the log records the refusal.

            var result11 = shield.Run(alice, "DeleteEverything", "{}");
            Console.WriteLine("   Status: " + result11.Status);
            Console.WriteLine("   ErrorCode: " + result11.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result11.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) A refund of 700 waits, and then Alice, who is not a manager, tries to approve it.");
            // API: Run, Approve, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 700 waits, then Alice tries to approve it.
            // It is blocked because only people in Managers may approve, and it is logged.

            var aiTool12 = "IssueRefund";
            var fourth12 = shield.Run(alice, aiTool12, "{\"orderId\":\"ORD-48217\",\"amount\":700}");

            var result12 = shield.Approve(alice, fourth12.ApprovalId!);
            Console.WriteLine("   Status: " + result12.Status);
            Console.WriteLine("   ErrorCode: " + result12.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result12.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("13. (blocked) The audit log throws, and the refused request stays refused.");
            // API: AgentShieldOptions.AuditLog, DelegateAuditLog, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage, AgentShieldResult.Audit
            // Sets an audit log that throws, then a refund for a TEST order is denied by a rule.
            // It is blocked, a failing audit log never changes the decision, and Audit says Failed.

            var options13 = new AgentShieldOptions();
            options13.TestMode = true;
            options13.AuditLog = new DelegateAuditLog(_ => throw new IOException("disk full"));
            var shield13 = new AgentShield(options13);
            var tool13 = shield13.Allow<Refund>(myCode.IssueRefund);
            tool13.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");

            var result13 = shield13.Run(alice, "IssueRefund", "{\"orderId\":\"TEST-1\",\"amount\":20}");
            Console.WriteLine("   Status: " + result13.Status);
            Console.WriteLine("   ErrorCode: " + result13.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result13.SafeMessage);
            Console.WriteLine("   Audit: " + result13.Audit);
            Console.WriteLine();

            Console.WriteLine("14. (blocked) A line of the tamper-evident file log is edited, and Verify reports it.");
            // API: TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // A refund of 30 is written to a hash-chained file, then the file is edited.
            // It is blocked because each line holds a hash of its content, so Verify returns false.

            var path14 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options14 = new AgentShieldOptions();
            options14.TestMode = true;
            options14.AuditLog = new TamperEvidentFileAuditLog(path14);
            var shield14 = new AgentShield(options14);
            shield14.Allow<Refund>(myCode.IssueRefund);

            var result14 = shield14.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48225\",\"amount\":30}");
            Console.WriteLine("   Status: " + result14.Status);
            File.WriteAllText(path14, File.ReadAllText(path14).Replace("AgentShield", "Tampered"));
            Console.WriteLine("   Verify: " + TamperEvidentFileAuditLog.Verify(path14));
            File.Delete(path14);
            Console.WriteLine();

            Console.WriteLine("15. (blocked) The first line of the tamper-evident file log is deleted, and Verify reports it.");
            // API: TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // Refunds of 30 and 31 are written to a hash-chained file, then line one is deleted.
            // It is blocked because each line must follow the one before, so Verify returns false.

            var path15 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options15 = new AgentShieldOptions();
            options15.TestMode = true;
            options15.AuditLog = new TamperEvidentFileAuditLog(path15);
            var shield15 = new AgentShield(options15);
            shield15.Allow<Refund>(myCode.IssueRefund);

            var result15 = shield15.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48226\",\"amount\":30}");
            shield15.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48228\",\"amount\":31}");
            Console.WriteLine("   Status: " + result15.Status);
            File.WriteAllLines(path15, File.ReadAllLines(path15).Skip(1));
            Console.WriteLine("   Verify: " + TamperEvidentFileAuditLog.Verify(path15));
            File.Delete(path15);
            Console.WriteLine();

            Console.WriteLine("16. (blocked) Two lines of the tamper-evident file log are swapped, and Verify reports it.");
            // API: TamperEvidentFileAuditLog, TamperEvidentFileAuditLog.Verify, AgentShieldOptions.AuditLog, Run, AgentShieldResult.Status
            // Refunds of 30 and 31 are written to a hash-chained file, then two lines are swapped.
            // It is blocked because each line must follow the one before, so Verify returns false.

            var path16 = Path.Combine(Path.GetTempPath(), "agentshield-audit-" + Guid.NewGuid().ToString("N") + ".log");
            var options16 = new AgentShieldOptions();
            options16.TestMode = true;
            options16.AuditLog = new TamperEvidentFileAuditLog(path16);
            var shield16 = new AgentShield(options16);
            shield16.Allow<Refund>(myCode.IssueRefund);

            var result16 = shield16.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48227\",\"amount\":30}");
            shield16.Run(alice, "IssueRefund", "{\"orderId\":\"ORD-48229\",\"amount\":31}");
            Console.WriteLine("   Status: " + result16.Status);
            string[] lines16 = File.ReadAllLines(path16);
            File.WriteAllLines(path16, new[] { lines16[1], lines16[0] }.Concat(lines16.Skip(2)));
            Console.WriteLine("   Verify: " + TamperEvidentFileAuditLog.Verify(path16));
            File.Delete(path16);
            Console.WriteLine();
        }
    }
}
