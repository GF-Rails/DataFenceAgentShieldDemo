// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AsyncDemo
    {
        // This demo shows the async methods, which free the thread while AgentShield waits.
        // Approved examples come first: small refunds, the pending list, and a manager approval.
        // Blocked examples come after: big refunds, a non-manager, a rejection and an unknown tool.
        public static async Task StartDemo()
        {
            var user = Caller.Create("user-1001");
            var options = new AgentShieldOptions();
            options.ApproverGroup = "Managers";

            Console.WriteLine("1. (approved) The AI asks for a refund of 25 (using await shield.RunAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for a refund of 25.
            // It is approved because 25 is not over 100, so the refund runs.

            var shield1 = new AgentShield(options);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiSmallValues = "{\"orderId\":\"ORD-48213\",\"amount\":25}";

            var small = await shield1.RunAsync(user, "IssueRefund", aiSmallValues);
            Console.WriteLine("   Status: " + small.Status);
            Console.WriteLine("   ActionId: " + small.ActionId);
            Console.WriteLine("   ApprovalId: " + small.ApprovalId);
            Console.WriteLine("   Output: " + small.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + small.ErrorCode);
            Console.WriteLine("   SafeMessage: " + small.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The AI asks for a refund of 100 (using await shield.RunAsync). Exactly 100 is not over 100.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for a refund of exactly 100.
            // It is approved because the rule is Amount > 100, and 100 is not over 100.

            var shield2 = new AgentShield(options);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiExactValues = "{\"orderId\":\"ORD-48214\",\"amount\":100}";

            var exact = await shield2.RunAsync(user, "IssueRefund", aiExactValues);
            Console.WriteLine("   Status: " + exact.Status);
            Console.WriteLine("   ActionId: " + exact.ActionId);
            Console.WriteLine("   ApprovalId: " + exact.ApprovalId);
            Console.WriteLine("   Output: " + exact.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + exact.ErrorCode);
            Console.WriteLine("   SafeMessage: " + exact.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Maria opens her list of waiting requests (using await shield.ListPendingAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, ListPendingAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, WaitingRequest.ApprovalId, WaitingRequest.ToolName, WaitingRequest.RequestedBy, WaitingRequest.IdempotencyKey, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 3000 waits, and Maria lists the requests she may approve.
            // It is approved because Maria is in the Managers group, so she may see them.

            var shield3 = new AgentShield(options);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager3 = Caller.Create("maria", "Managers");
            var request3 = await shield3.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":3000}");

            var waitingList = await shield3.ListPendingAsync(manager3);
            Console.WriteLine("   Status: " + request3.Status);
            Console.WriteLine("   ActionId: " + request3.ActionId);
            Console.WriteLine("   ApprovalId: " + request3.ApprovalId);
            Console.WriteLine("   Output: " + request3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + request3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + request3.SafeMessage);
            Console.WriteLine("   Waiting requests: " + waitingList.Count);
            foreach (var waiting in waitingList)
                Console.WriteLine("   ApprovalId: " + waiting.ApprovalId + ", " + waiting.ToolName + ", asked by " + waiting.RequestedBy + ", key " + waiting.IdempotencyKey);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A refund of 5000 waits. Maria approves it (using await shield.ApproveAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, ApproveAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 5000, which waits, and Maria approves it.
            // It is approved because a manager decided, so the refund runs.

            var shield4 = new AgentShield(options);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager4 = Caller.Create("maria", "Managers");
            var waiting4 = await shield4.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":5000}");

            var approved = await shield4.ApproveAsync(manager4, waiting4.ApprovalId!);
            Console.WriteLine("   Status: " + approved.Status);
            Console.WriteLine("   ActionId: " + approved.ActionId);
            Console.WriteLine("   ApprovalId: " + approved.ApprovalId);
            Console.WriteLine("   Output: " + approved.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI asks for a refund of 5000, and then of 7000 (using await shield.RunAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 5000 and then for 7000.
            // It is blocked because both are over 100, so both wait for a manager.

            var shield5 = new AgentShield(options);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var big = await shield5.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":5000}");
            var second = await shield5.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":7000}");
            Console.WriteLine("   First Status: " + big.Status);
            Console.WriteLine("   First ActionId: " + big.ActionId);
            Console.WriteLine("   First ApprovalId: " + big.ApprovalId);
            Console.WriteLine("   First Output: " + big.ReplayableOutput);
            Console.WriteLine("   First ErrorCode: " + big.ErrorCode);
            Console.WriteLine("   First SafeMessage: " + big.SafeMessage);
            Console.WriteLine("   Second Status: " + second.Status);
            Console.WriteLine("   Second ActionId: " + second.ActionId);
            Console.WriteLine("   Second ApprovalId: " + second.ApprovalId);
            Console.WriteLine("   Second Output: " + second.ReplayableOutput);
            Console.WriteLine("   Second ErrorCode: " + second.ErrorCode);
            Console.WriteLine("   Second SafeMessage: " + second.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund of 7000 waits. Alice tries to approve it (using await shield.ApproveAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, ApproveAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 7000, and Alice tries to approve it.
            // It is blocked because only people in the Managers group may approve.

            var shield6 = new AgentShield(options);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice = Caller.Create("alice");
            var waiting6 = await shield6.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":7000}");

            var notAllowed = await shield6.ApproveAsync(alice, waiting6.ApprovalId!);
            Console.WriteLine("   Status: " + notAllowed.Status);
            Console.WriteLine("   ActionId: " + notAllowed.ActionId);
            Console.WriteLine("   ApprovalId: " + notAllowed.ApprovalId);
            Console.WriteLine("   Output: " + notAllowed.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + notAllowed.ErrorCode);
            Console.WriteLine("   SafeMessage: " + notAllowed.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) A refund of 7000 waits. Maria rejects it (using await shield.RejectAsync).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, RejectAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 7000, and Maria rejects it.
            // It is blocked because the manager rejected it, so no money was sent.

            var shield7 = new AgentShield(options);
            shield7.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager7 = Caller.Create("maria", "Managers");
            var waiting7 = await shield7.RunAsync(user, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":7000}");

            var rejected = await shield7.RejectAsync(manager7, waiting7.ApprovalId!);
            Console.WriteLine("   Status: " + rejected.Status);
            Console.WriteLine("   ActionId: " + rejected.ActionId);
            Console.WriteLine("   ApprovalId: " + rejected.ApprovalId);
            Console.WriteLine("   Output: " + rejected.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + rejected.ErrorCode);
            Console.WriteLine("   SafeMessage: " + rejected.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, Allow, RunAsync, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI names DeleteEverything, which was never registered with Allow.
            // It is blocked because only registered tools can run (AST001).

            var shield8 = new AgentShield(options);
            shield8.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var unknown = await shield8.RunAsync(user, "DeleteEverything", "{}");
            Console.WriteLine("   Status: " + unknown.Status);
            Console.WriteLine("   ActionId: " + unknown.ActionId);
            Console.WriteLine("   ApprovalId: " + unknown.ApprovalId);
            Console.WriteLine("   Output: " + unknown.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + unknown.ErrorCode);
            Console.WriteLine("   SafeMessage: " + unknown.SafeMessage);
            Console.WriteLine();
        }
    }
}
