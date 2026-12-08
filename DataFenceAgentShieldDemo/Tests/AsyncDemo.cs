// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    // This demo shows the async methods, which free the thread while AgentShield waits.
    // Approved examples come first: small refunds, the pending list, and a manager approval.
    // Blocked examples come after: big refunds, a non-manager, a rejection and an unknown tool.
    public static class AsyncDemo
    {
        public static async Task StartDemo()
        {
            Console.WriteLine("1. (approved) The AI asks for a refund of 25 (using await shield.RunAsync).");
            // API: RunAsync, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The user asks for a refund of 25.
            // It is approved because 25 is not over 100, so the refund runs.

            var options1 = new AgentShieldOptions();
            options1.TestMode = true;
            options1.ApproverGroup = "Managers";
            var shield1 = new AgentShield(options1);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user1 = Caller.Create("user-1001");
            var aiSmallValues = "{\"orderId\":\"ORD-48213\",\"amount\":25}";

            var small = await shield1.RunAsync(user1, "IssueRefund", aiSmallValues);
            Console.WriteLine("   Status: " + small.Status);
            Console.WriteLine("   Output: " + small.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The AI asks for a refund of 100 (using await shield.RunAsync). Exactly 100 is not over 100.");
            // API: RunAsync, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The user asks for a refund of exactly 100.
            // It is approved because the rule is Amount > 100, and 100 is not over 100.

            var options2 = new AgentShieldOptions();
            options2.TestMode = true;
            options2.ApproverGroup = "Managers";
            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user2 = Caller.Create("user-1001");
            var aiExactValues = "{\"orderId\":\"ORD-48214\",\"amount\":100}";

            var exact = await shield2.RunAsync(user2, "IssueRefund", aiExactValues);
            Console.WriteLine("   Status: " + exact.Status);
            Console.WriteLine("   Output: " + exact.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) Maria opens her list of waiting requests (using await shield.ListPendingAsync).");
            // API: RunAsync, ListPendingAsync
            // A refund of 3000 waits, and Maria lists the requests she may approve.
            // It is approved because Maria is in the Managers group, so she may see them.

            var options3 = new AgentShieldOptions();
            options3.TestMode = true;
            options3.ApproverGroup = "Managers";
            var shield3 = new AgentShield(options3);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user3 = Caller.Create("user-1001");
            var manager3 = Caller.Create("maria", "Managers");
            await shield3.RunAsync(user3, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":3000}");

            var waitingList = await shield3.ListPendingAsync(manager3);
            Console.WriteLine("   Waiting requests: " + waitingList.Count);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A refund of 5000 waits. Maria approves it (using await shield.ApproveAsync).");
            // API: RunAsync, ApproveAsync, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The user asks for 5000, which waits, and Maria approves it.
            // It is approved because a manager decided, so the refund runs.

            var options4 = new AgentShieldOptions();
            options4.TestMode = true;
            options4.ApproverGroup = "Managers";
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user4 = Caller.Create("user-1001");
            var manager4 = Caller.Create("maria", "Managers");
            var waiting4 = await shield4.RunAsync(user4, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":5000}");

            var approved = await shield4.ApproveAsync(manager4, waiting4.ApprovalId!);
            Console.WriteLine("   Status: " + approved.Status);
            Console.WriteLine("   Output: " + approved.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI asks for a refund of 5000, and then of 7000 (using await shield.RunAsync).");
            // API: RunAsync, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 5000 and then for 7000.
            // It is blocked because both are over 100, so both wait for a manager.

            var options5 = new AgentShieldOptions();
            options5.TestMode = true;
            options5.ApproverGroup = "Managers";
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user5 = Caller.Create("user-1001");

            var big = await shield5.RunAsync(user5, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":5000}");
            var second = await shield5.RunAsync(user5, "IssueRefund", "{\"orderId\":\"ORD-48219\",\"amount\":7000}");
            Console.WriteLine("   First Status: " + big.Status);
            Console.WriteLine("   First ErrorCode: " + big.ErrorCode);
            Console.WriteLine("   First SafeMessage: " + big.SafeMessage);
            Console.WriteLine("   Second Status: " + second.Status);
            Console.WriteLine("   Second ErrorCode: " + second.ErrorCode);
            Console.WriteLine("   Second SafeMessage: " + second.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund of 7000 waits. Alice tries to approve it (using await shield.ApproveAsync).");
            // API: RunAsync, ApproveAsync, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 7000, and Alice tries to approve it.
            // It is blocked because only people in the Managers group may approve.

            var options6 = new AgentShieldOptions();
            options6.TestMode = true;
            options6.ApproverGroup = "Managers";
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user6 = Caller.Create("user-1001");
            var alice = Caller.Create("alice");
            var waiting6 = await shield6.RunAsync(user6, "IssueRefund", "{\"orderId\":\"ORD-48220\",\"amount\":7000}");

            var notAllowed = await shield6.ApproveAsync(alice, waiting6.ApprovalId!);
            Console.WriteLine("   Status: " + notAllowed.Status);
            Console.WriteLine("   ErrorCode: " + notAllowed.ErrorCode);
            Console.WriteLine("   SafeMessage: " + notAllowed.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) A refund of 7000 waits. Maria rejects it (using await shield.RejectAsync).");
            // API: RunAsync, RejectAsync, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The user asks for 7000, and Maria rejects it.
            // It is blocked because the manager rejected it, so no money was sent.

            var options7 = new AgentShieldOptions();
            options7.TestMode = true;
            options7.ApproverGroup = "Managers";
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user7 = Caller.Create("user-1001");
            var manager7 = Caller.Create("maria", "Managers");
            var waiting7 = await shield7.RunAsync(user7, "IssueRefund", "{\"orderId\":\"ORD-48221\",\"amount\":7000}");

            var rejected = await shield7.RejectAsync(manager7, waiting7.ApprovalId!);
            Console.WriteLine("   Status: " + rejected.Status);
            Console.WriteLine("   ErrorCode: " + rejected.ErrorCode);
            Console.WriteLine("   SafeMessage: " + rejected.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            // API: RunAsync, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI names DeleteEverything, which was never registered with Allow.
            // It is blocked because only registered tools can run (AST001).

            var options8 = new AgentShieldOptions();
            options8.TestMode = true;
            options8.ApproverGroup = "Managers";
            var shield8 = new AgentShield(options8);
            shield8.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var user8 = Caller.Create("user-1001");

            var unknown = await shield8.RunAsync(user8, "DeleteEverything", "{}");
            Console.WriteLine("   Status: " + unknown.Status);
            Console.WriteLine("   ErrorCode: " + unknown.ErrorCode);
            Console.WriteLine("   SafeMessage: " + unknown.SafeMessage);
            Console.WriteLine();
        }
    }
}
