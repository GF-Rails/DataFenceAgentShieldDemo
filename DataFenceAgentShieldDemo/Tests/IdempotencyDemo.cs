// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class IdempotencyDemo
    {
        // This demo shows how a key that your application adds to a request stops the same request
        // from running twice. The same key and values return the first result, while the same key
        // with different values is refused.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice = Caller.Create("alice");
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) The AI asks for a refund of 10. Your application adds the key \"refund-ORD-48213\", built from your own data. The same key means the same request.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 10 and the call carries the key refund-ORD-48213.
            // It is approved because 10 is not over 100, so the refund runs.

            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var result1 = shield.Run(alice, aiTool, aiValues1, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The same request arrives again, and your application adds the same key.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The same values and the same key arrive a second time.
            // It is approved because the first result is returned, so the money is not sent twice.

            var aiValues2 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var result2 = shield.Run(alice, aiTool, aiValues2, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Another user, bob, uses the same key text for his own refund of 10.");
            // API: Caller.Create, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // Bob sends the same values with the same key text that alice used.
            // It is approved because a key belongs to one user, so this is a new request.

            var bob3 = Caller.Create("bob");
            var aiValues3 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var result3 = shield.Run(bob3, aiTool, aiValues3, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("4. (approved) The same values arrive with a different key, \"refund-ORD-48213-again\".");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // Alice sends the same values with the new key refund-ORD-48213-again.
            // It is approved because a new key is a new request, so your application decides.

            var aiValues4 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var result4 = shield.Run(alice, aiTool, aiValues4, "refund-ORD-48213-again");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI sends a different amount (99) and your application adds the same key.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The key refund-ORD-48213 was first used for an amount of 10, and now comes with 99.
            // It is blocked because one key must always mean the same request.

            var aiValues5 = "{\"orderId\":\"ORD-48213\",\"amount\":99}";
            var result5 = shield.Run(alice, aiTool, aiValues5, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) The AI asks for a refund of 500. It needs a manager, so it waits.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 500 with the key refund-ORD-48214.
            // It is blocked because the rule TooBig sends an amount over 100 to a manager.

            var aiValues6 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var result6 = shield.Run(alice, aiTool, aiValues6, "refund-ORD-48214");
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) The same request of 500 arrives again while it waits.");
            // API: Caller.Create, Run, ListPending, AgentShieldResult.Status, AgentShieldResult.ErrorCode
            // The request of 500 with the key refund-ORD-48214 arrives again, and maria lists them.
            // It is blocked because no second request is saved, so the manager sees only one.

            var maria7 = Caller.Create("maria", "Managers");
            var aiValues7 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var result7 = shield.Run(alice, aiTool, aiValues7, "refund-ORD-48214");
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine("   Waiting requests: " + shield.ListPending(maria7).Count);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A refund of 600 is rejected by the manager, and then the AI sends it again.");
            // API: Caller.Create, Run, Reject, AgentShieldResult.Status, AgentShieldResult.ErrorCode
            // The request of 600 is rejected by maria and then sent again with the same key.
            // It is blocked because a rejected request stays rejected, so it cannot be sent again.

            var maria8 = Caller.Create("maria", "Managers");
            var aiValues8 = "{\"orderId\":\"ORD-48215\",\"amount\":600}";
            var request8 = shield.Run(alice, aiTool, aiValues8, "refund-ORD-48215");
            shield.Reject(maria8, request8);
            var result8 = shield.Run(alice, aiTool, aiValues8, "refund-ORD-48215");
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();
        }
    }
}
