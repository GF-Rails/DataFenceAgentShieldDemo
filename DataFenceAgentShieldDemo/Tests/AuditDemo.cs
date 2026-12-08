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

            Console.WriteLine("4. (blocked) A refund of 900 waits, and then the manager rejects it.");
            // API: Caller.Create, Run, Reject, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 900 waits, then Maria, a manager in the Managers group, rejects it.
            // It is blocked because a rejected request is never run, and the log records it.

            var aiTool4 = "IssueRefund";
            var manager4 = Caller.Create("maria", "Managers");
            var second4 = shield.Run(alice, aiTool4, "{\"orderId\":\"ORD-48216\",\"amount\":900}");

            var result4 = shield.Reject(manager4, second4.ApprovalId!);
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for DeleteEverything, a tool that was never registered.
            // It is blocked because the tool is not registered, and the log records the refusal.

            var result5 = shield.Run(alice, "DeleteEverything", "{}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund of 700 waits, and then Alice, who is not a manager, tries to approve it.");
            // API: Run, Approve, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 700 waits, then Alice tries to approve it.
            // It is blocked because only people in Managers may approve, and it is logged.

            var aiTool6 = "IssueRefund";
            var fourth6 = shield.Run(alice, aiTool6, "{\"orderId\":\"ORD-48217\",\"amount\":700}");

            var result6 = shield.Approve(alice, fourth6.ApprovalId!);
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();
        }
    }
}
