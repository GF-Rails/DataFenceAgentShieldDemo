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
            options.ApproverGroup = "Managers";
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice = Caller.Create("alice");
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) The AI asks for a refund of 10. Your application adds the key \"refund-ORD-48213\", built from your own data. The same key means the same request.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 10 and the call carries the key refund-ORD-48213.
            // It is approved because 10 is not over 100, so the refund runs.

            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result1 = shield.Run(alice, aiTool, aiValues1, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ActionId: " + result1.ActionId);
            Console.WriteLine("   ApprovalId: " + result1.ApprovalId);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result1.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The same request arrives again, and your application adds the same key.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The same values and the same key arrive a second time.
            // It is approved because the first result is returned, so the money is not sent twice.

            var aiValues2 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            shield.Run(alice, aiTool, aiValues2, "refund-ORD-48213-example2");

            var result2 = shield.Run(alice, aiTool, aiValues2, "refund-ORD-48213-example2");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ApprovalId: " + result2.ApprovalId);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Another user, bob, uses the same key text for his own refund of 10.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Bob sends the same values with the same key text that alice used.
            // It is approved because a key belongs to one user, so this is a new request.

            var bob3 = Caller.Create("bob");
            var aiValues3 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            shield.Run(alice, aiTool, aiValues3, "refund-ORD-48213-example3");

            var result3 = shield.Run(bob3, aiTool, aiValues3, "refund-ORD-48213-example3");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ActionId: " + result3.ActionId);
            Console.WriteLine("   ApprovalId: " + result3.ApprovalId);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) The same values arrive with a different key, \"refund-ORD-48213-again\".");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice sends the same values with the new key refund-ORD-48213-again.
            // It is approved because a new key is a new request, so your application decides.

            var aiValues4 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            shield.Run(alice, aiTool, aiValues4, "refund-ORD-48213-example4");

            var result4 = shield.Run(alice, aiTool, aiValues4, "refund-ORD-48213-again");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ApprovalId: " + result4.ApprovalId);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI sends a different amount (99) and your application adds the same key.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The key refund-ORD-48213 was first used for an amount of 10, and now comes with 99.
            // It is blocked because one key must always mean the same request.

            shield.Run(alice, aiTool, "{\"orderId\":\"ORD-48213\",\"amount\":10}", "refund-ORD-48213");
            var aiValues5 = "{\"orderId\":\"ORD-48213\",\"amount\":99}";

            var result5 = shield.Run(alice, aiTool, aiValues5, "refund-ORD-48213");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ApprovalId: " + result5.ApprovalId);
            Console.WriteLine("   Output: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) The AI asks for a refund of 500. It needs a manager, so it waits.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 500 with the key refund-ORD-48214.
            // It is blocked because the rule TooBig sends an amount over 100 to a manager.

            var aiValues6 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";

            var result6 = shield.Run(alice, aiTool, aiValues6, "refund-ORD-48214");
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ActionId: " + result6.ActionId);
            Console.WriteLine("   ApprovalId: " + result6.ApprovalId);
            Console.WriteLine("   Output: " + result6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) The same request of 500 arrives again while it waits.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, ListPending, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage, WaitingRequest.ApprovalId, WaitingRequest.IdempotencyKey
            // A request of 500 arrives twice with the same key, and Maria lists matching requests.
            // It waits for approval and only one matching request is saved.

            var maria7 = Caller.Create("maria", "Managers");
            var aiValues7 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var first7 = shield.Run(alice, aiTool, aiValues7, "refund-ORD-48214-example7");

            var result7 = shield.Run(alice, aiTool, aiValues7, "refund-ORD-48214-example7");
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ActionId: " + result7.ActionId);
            Console.WriteLine("   ApprovalId: " + result7.ApprovalId);
            Console.WriteLine("   Output: " + result7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine("   Original SafeMessage: " + first7.SafeMessage);
            var waiting7 = shield.ListPending(maria7).Where(request => request.IdempotencyKey == "refund-ORD-48214-example7").ToList();
            Console.WriteLine("   Waiting requests: " + waiting7.Count);
            foreach (var waiting in waiting7)
                Console.WriteLine("   Waiting ApprovalId: " + waiting.ApprovalId);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A refund of 600 is rejected by the manager, and then the AI sends it again.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Reject, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The request of 600 is rejected by maria and then sent again with the same key.
            // It is blocked because a rejected request stays rejected, so it cannot be sent again.

            var maria8 = Caller.Create("maria", "Managers");
            var aiValues8 = "{\"orderId\":\"ORD-48215\",\"amount\":600}";
            var request8 = shield.Run(alice, aiTool, aiValues8, "refund-ORD-48215");
            shield.Reject(maria8, request8);

            var result8 = shield.Run(alice, aiTool, aiValues8, "refund-ORD-48215");
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ActionId: " + result8.ActionId);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine("   Output: " + result8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();
        }
    }
}
