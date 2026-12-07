// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class IdempotencyDemo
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
            var aiValues = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var aiBigValues = "{\"orderId\":\"ORD-48214\",\"amount\":500}";

            Console.WriteLine("1. (approved) The AI asks for a refund of 10. Your application adds the key \"refund-ORD-48213\", built from your own data. The same key means the same request.");
            var first = shield.Run(alice, aiTool, aiValues, "refund-ORD-48213");
            Console.WriteLine("Result: " + first.Status + "\n");

            Console.WriteLine("2. (approved) The same request arrives again, and your application adds the same key.");
            var again = shield.Run(alice, aiTool, aiValues, "refund-ORD-48213");
            Console.WriteLine("Result: " + again.Status + " (the first result is returned, so the money is not sent twice)\n");

            Console.WriteLine("3. (approved) Another user, bob, uses the same key text for his own refund of 10.");
            var bob = Caller.Create("bob");
            var other = shield.Run(bob, aiTool, aiValues, "refund-ORD-48213");
            Console.WriteLine("Result: " + other.Status + " (a key belongs to one user, so this is a new request and it runs)\n");

            Console.WriteLine("4. (approved) The same values arrive with a different key, \"refund-ORD-48213-again\".");
            var newKey = shield.Run(alice, aiTool, aiValues, "refund-ORD-48213-again");
            Console.WriteLine("Result: " + newKey.Status + " (a new key is a new request, so your application decides when a refund is really a second one)\n");

            Console.WriteLine("5. (blocked) The AI sends a different amount (99) and your application adds the same key.");
            var aiChangedValues = "{\"orderId\":\"ORD-48213\",\"amount\":99}";
            var changed = shield.Run(alice, aiTool, aiChangedValues, "refund-ORD-48213");
            Console.WriteLine("Result: " + changed.Status + " (refused, because one key must always mean the same request)\n");

            Console.WriteLine("6. (blocked) The AI asks for a refund of 500. It needs a manager, so it waits.");
            var waiting = shield.Run(alice, aiTool, aiBigValues, "refund-ORD-48214");
            Console.WriteLine("Result: " + waiting.Status + "\n");

            Console.WriteLine("7. (blocked) The same request of 500 arrives again while it waits.");
            var waitingAgain = shield.Run(alice, aiTool, aiBigValues, "refund-ORD-48214");
            Console.WriteLine("Result: " + waitingAgain.Status + " (no second request was saved, so the manager sees only one)");
            Console.WriteLine("Waiting requests: " + shield.ListPending(maria).Count + "\n");

            Console.WriteLine("8. (blocked) A refund of 600 is rejected by the manager, and then the AI sends it again.");
            var aiRejectedValues = "{\"orderId\":\"ORD-48215\",\"amount\":600}";
            var toReject = shield.Run(alice, aiTool, aiRejectedValues, "refund-ORD-48215");
            shield.Reject(maria, toReject);
            var afterReject = shield.Run(alice, aiTool, aiRejectedValues, "refund-ORD-48215");
            Console.WriteLine("Result: " + afterReject.Status + " (a rejected request stays rejected, so it cannot be sent again with the same key)\n");
        }
    }
}
