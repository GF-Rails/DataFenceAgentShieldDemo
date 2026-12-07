// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AuditDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";   // only people in the Managers group may approve

            // Every decision AgentShield makes is sent to your audit log.
            // Here the log just prints each decision. A real application writes to its own file or database.
            // For example: options.AuditLog = new FileAuditLog();   or   new DatabaseAuditLog();
            // You write that class yourself, see documentation for coding examples
            options.AuditLog = new ConsoleAuditLog();
            var shield = new AgentShield(options);

            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var alice = Caller.Create("alice");
            var manager = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";

            Console.WriteLine("Each line starting with [audit] is one decision written to the log.\n");

            Console.WriteLine("1. (approved) A refund of 20 is allowed.");
            shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48213\",\"amount\":20}");

            Console.WriteLine("\n2. (approved) A refund of 800 waits, and then the manager approves it.");
            var waiting = shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48214\",\"amount\":800}");
            shield.Approve(manager, waiting.ApprovalId!);

            Console.WriteLine("\n3. (approved) A refund of 450 waits, and then a second manager approves it. The log shows who decided.");
            var third = shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48215\",\"amount\":450}");
            var secondManager = Caller.Create("tom", "Managers");
            shield.Approve(secondManager, third.ApprovalId!);

            Console.WriteLine("\n4. (blocked) A refund of 900 waits, and then the manager rejects it.");
            var second = shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48216\",\"amount\":900}");
            shield.Reject(manager, second.ApprovalId!);

            Console.WriteLine("\n5. (blocked) The AI asks for a tool that was never registered (DeleteEverything). The refusal is logged too.");
            shield.Run(alice, "DeleteEverything", "{}");

            Console.WriteLine("\n6. (blocked) A refund of 700 waits, and then Alice, who is not a manager, tries to approve it.");
            var fourth = shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48217\",\"amount\":700}");
            shield.Approve(alice, fourth.ApprovalId!);
            Console.WriteLine();
        }
    }
}
