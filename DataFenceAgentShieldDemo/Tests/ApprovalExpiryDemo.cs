// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class ApprovalExpiryDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();
            var clock = new DemoClock();   // a clock we control, so the demo does not have to wait

            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.Clock = clock;
            options.ApproverGroup = "Managers";   // only people in the Managers group may approve

            // A waiting request is refused if nobody decides within 1 hour.
            options.ApprovalLifetime = TimeSpan.FromHours(1);
            var shield = new AgentShield(options);

            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var alice = Caller.Create("alice");
            var manager = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) A refund of 400 waits. The manager approves after 30 minutes.");
            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":400}";
            var request1 = shield.Run(alice, aiTool, aiValues1);
            // The demo clock moves forward, so the demo does not have to wait.
            clock.Advance(TimeSpan.FromMinutes(30));
            var after30Minutes = shield.Approve(manager, request1.ApprovalId!);
            Console.WriteLine("Result: " + after30Minutes.Status + " (in time, so the money was sent)\n");

            Console.WriteLine("2. (approved) Another refund of 400 waits. The manager approves after 59 minutes.");
            var aiValues2 = "{\"orderId\":\"ORD-48214\",\"amount\":400}";
            var request2 = shield.Run(alice, aiTool, aiValues2);
            clock.Advance(TimeSpan.FromMinutes(59));
            var after59Minutes = shield.Approve(manager, request2.ApprovalId!);
            Console.WriteLine("Result: " + after59Minutes.Status + " (just in time, so the money was sent)\n");

            Console.WriteLine("3. (approved) A new refund of 400 waits. The manager approves it at once, even though the demo clock has moved on. Every request has its own hour.");
            var aiValues3 = "{\"orderId\":\"ORD-48215\",\"amount\":400}";
            var request3 = shield.Run(alice, aiTool, aiValues3);
            var inTime = shield.Approve(manager, request3.ApprovalId!);
            Console.WriteLine("Result: " + inTime.Status + " (every request has its own hour, so the money was sent)\n");

            Console.WriteLine("4. (blocked) A refund of 400 waits. The manager approves after 61 minutes.");
            var aiValues4 = "{\"orderId\":\"ORD-48216\",\"amount\":400}";
            var request4 = shield.Run(alice, aiTool, aiValues4);
            clock.Advance(TimeSpan.FromMinutes(61));
            var after61Minutes = shield.Approve(manager, request4.ApprovalId!);
            Console.WriteLine("Result: " + after61Minutes.Status + " (one minute too late, so no money was sent)\n");

            Console.WriteLine("5. (blocked) A refund of 400 waits. The manager approves after 2 hours.");
            var aiValues5 = "{\"orderId\":\"ORD-48217\",\"amount\":400}";
            var request5 = shield.Run(alice, aiTool, aiValues5);
            clock.Advance(TimeSpan.FromHours(2));
            var after2Hours = shield.Approve(manager, request5.ApprovalId!);
            Console.WriteLine("Result: " + after2Hours.Status + " (too late, so no money was sent)\n");

            Console.WriteLine("6. (blocked) Alice tries to approve a new refund of 400 before the manager does.");
            var aiValues6 = "{\"orderId\":\"ORD-48218\",\"amount\":400}";
            var request6 = shield.Run(alice, aiTool, aiValues6);
            var notManager = shield.Approve(alice, request6.ApprovalId!);
            Console.WriteLine("Result: " + notManager.Status + " " + notManager.SafeMessage + " (time is fine, but she is not a manager)\n");
        }
    }
}
