// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class ApprovalDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";   // only people in the Managers group may approve
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var alice = Caller.Create("alice");
            var maria = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) Maria opens her list of waiting requests. AgentShield saves them but sends no alerts, so your application must tell a manager.");
            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":500}";
            shield.Run(alice, aiTool, aiValues1, "refund-ORD-48213");   // the last value is a key you choose, so you can tell which order it is
            // ListPending shows the function, who asked, the key and the times. The values from the AI stay encrypted.
            foreach (var waiting in shield.ListPending(maria))
                Console.WriteLine(waiting.ToolName + ", asked by " + waiting.RequestedBy + ", key " + waiting.IdempotencyKey);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A refund of 500 waits. Maria approves it and your method runs.");
            var aiValues2 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var request2 = shield.Run(alice, aiTool, aiValues2, "refund-ORD-48214");
            var approved = shield.Approve(maria, request2);
            Console.WriteLine("Result: " + approved.Status + "\n");

            Console.WriteLine("3. (approved) A refund of 300 waits. Tom, another manager, approves it. Any person in the group may decide.");
            var aiValues3 = "{\"orderId\":\"ORD-48215\",\"amount\":300}";
            var request3 = shield.Run(alice, aiTool, aiValues3, "refund-ORD-48215");
            var tom = Caller.Create("tom", "Managers");
            var approvedByTom = shield.Approve(tom, request3);
            Console.WriteLine("Result: " + approvedByTom.Status + "\n");

            Console.WriteLine("4. (approved) The AI asks for a refund of 40. A small refund never needs a manager.");
            var aiValues4 = "{\"orderId\":\"ORD-48217\",\"amount\":40}";
            var small = shield.Run(alice, aiTool, aiValues4, "refund-ORD-48217");
            Console.WriteLine("Result: " + small.Status + "\n");

            Console.WriteLine("5. (blocked) The AI asks for a refund of 500, and then of 700. Both wait for a manager.");
            var aiValues5a = "{\"orderId\":\"ORD-48218\",\"amount\":500}";
            var aiValues5b = "{\"orderId\":\"ORD-48219\",\"amount\":700}";
            var request5a = shield.Run(alice, aiTool, aiValues5a, "refund-ORD-48218");
            var request5b = shield.Run(alice, aiTool, aiValues5b, "refund-ORD-48219");
            Console.WriteLine("Result: " + request5a.Status);
            Console.WriteLine("Result: " + request5b.Status + "\n");

            Console.WriteLine("6. (blocked) A refund of 700 waits. Alice is not in the Managers group, so she sees nothing and may not decide.");
            var aiValues6 = "{\"orderId\":\"ORD-48220\",\"amount\":700}";
            var request6 = shield.Run(alice, aiTool, aiValues6, "refund-ORD-48220");
            Console.WriteLine("Waiting requests she may decide: " + shield.ListPending(alice).Count);
            var notAllowed = shield.Approve(alice, request6);
            Console.WriteLine("Alice tries to approve: " + notAllowed.Status + " " + notAllowed.SafeMessage + "\n");

            Console.WriteLine("7. (blocked) Maria asks for a refund of 450 and tries to approve it herself. Nobody may approve their own request.");
            var aiValues7 = "{\"orderId\":\"ORD-48216\",\"amount\":450}";
            var request7 = shield.Run(maria, aiTool, aiValues7, "refund-ORD-48216");
            var selfApproved = shield.Approve(maria, request7);
            Console.WriteLine("Maria tries to approve her own request: " + selfApproved.Status + " " + selfApproved.SafeMessage + "\n");

            Console.WriteLine("8. (blocked) A refund of 700 waits. Maria rejects it, so your method never runs.");
            var aiValues8 = "{\"orderId\":\"ORD-48221\",\"amount\":700}";
            var request8 = shield.Run(alice, aiTool, aiValues8, "refund-ORD-48221");
            var rejected = shield.Reject(maria, request8);
            Console.WriteLine("Result: " + rejected.Status + " (no refund was issued)\n");
        }
    }
}

