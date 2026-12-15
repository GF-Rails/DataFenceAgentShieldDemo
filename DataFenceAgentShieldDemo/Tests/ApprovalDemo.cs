// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class ApprovalDemo
    {
        // This demo shows how a refund waits when a rule says it needs approval, and how a manager
        // in the Managers group approves or rejects it. It also shows that a small refund needs no
        // approval, and that people outside the group, and the requester, may not approve.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.ApproverGroup = "Managers";
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) Maria lists the waiting requests she may decide.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, ListPending, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, WaitingRequest.ApprovalId, WaitingRequest.ToolName, WaitingRequest.RequestedBy, WaitingRequest.IdempotencyKey, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 500 waits for approval, then Maria, a manager, lists what she may decide.
            // Maria can list the request because she is in the Managers group.

            var alice1 = Caller.Create("alice");
            var maria1 = Caller.Create("maria", "Managers");
            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":500}";
            var request1 = shield.Run(alice1, aiTool, aiValues1, "refund-ORD-48213");

            var waiting1 = shield.ListPending(maria1);
            Console.WriteLine("   Status: " + request1.Status);
            Console.WriteLine("   ActionId: " + request1.ActionId);
            Console.WriteLine("   ApprovalId: " + request1.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + request1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + request1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + request1.SafeMessage);
            foreach (var waiting in waiting1)
                Console.WriteLine("   ApprovalId: " + waiting.ApprovalId + ", " + waiting.ToolName + ", asked by " + waiting.RequestedBy + ", key " + waiting.IdempotencyKey);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A refund of 500 waits. Maria approves it and your method runs.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Maria, a manager in the Managers group, approves a waiting refund of 500.
            // It is approved because she is in the group and is not the requester.

            var alice2 = Caller.Create("alice");
            var maria2 = Caller.Create("maria", "Managers");
            var aiValues2 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var request2 = shield.Run(alice2, aiTool, aiValues2, "refund-ORD-48214");

            var approved2 = shield.Approve(maria2, request2);
            Console.WriteLine("   Status: " + approved2.Status);
            Console.WriteLine("   ActionId: " + approved2.ActionId);
            Console.WriteLine("   ApprovalId: " + approved2.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + approved2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A refund of 300 waits. Tom, another manager, approves it.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Tom, a different manager in the Managers group, approves a waiting refund of 300.
            // It is approved because any person in the group may decide.

            var alice3 = Caller.Create("alice");
            var tom3 = Caller.Create("tom", "Managers");
            var aiValues3 = "{\"orderId\":\"ORD-48215\",\"amount\":300}";
            var request3 = shield.Run(alice3, aiTool, aiValues3, "refund-ORD-48215");

            var approved3 = shield.Approve(tom3, request3);
            Console.WriteLine("   Status: " + approved3.Status);
            Console.WriteLine("   ActionId: " + approved3.ActionId);
            Console.WriteLine("   ApprovalId: " + approved3.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + approved3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) The AI asks for a refund of 40. A small refund needs no manager.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 40, below the rule's limit of 100.
            // It runs at once because the rule only asks for approval when the amount is over 100.

            var alice4 = Caller.Create("alice");
            var aiValues4 = "{\"orderId\":\"ORD-48217\",\"amount\":40}";

            var result4 = shield.Run(alice4, aiTool, aiValues4, "refund-ORD-48217");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ApprovalId: " + result4.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The AI asks for a refund of 500. It waits for a manager.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 500, over the rule's limit of 100.
            // It is blocked from running until a manager decides, so the status is PendingApproval.

            var alice5 = Caller.Create("alice");
            var aiValues5 = "{\"orderId\":\"ORD-48218\",\"amount\":500}";

            var result5 = shield.Run(alice5, aiTool, aiValues5, "refund-ORD-48218");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ApprovalId: " + result5.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund of 700 waits. Alice is not in the Managers group.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice tries to approve a waiting refund of 700.
            // It is blocked because only people in the Managers group may approve.

            var alice6 = Caller.Create("alice");
            var aiValues6 = "{\"orderId\":\"ORD-48220\",\"amount\":700}";
            var request6 = shield.Run(alice6, aiTool, aiValues6, "refund-ORD-48220");

            var result6 = shield.Approve(alice6, request6);
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ActionId: " + result6.ActionId);
            Console.WriteLine("   ApprovalId: " + result6.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Maria asks for a refund of 450 and tries to approve it herself.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Maria, a manager, asks for a refund of 450 and then tries to approve it herself.
            // It is blocked because the requester may not approve their own request.

            var maria7 = Caller.Create("maria", "Managers");
            var aiValues7 = "{\"orderId\":\"ORD-48216\",\"amount\":450}";
            var request7 = shield.Run(maria7, aiTool, aiValues7, "refund-ORD-48216");

            var result7 = shield.Approve(maria7, request7);
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ActionId: " + result7.ActionId);
            Console.WriteLine("   ApprovalId: " + result7.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A refund of 700 waits. Maria rejects it, so your method never runs.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Reject, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Maria, a manager, rejects a waiting refund of 700.
            // It is blocked because a rejected request is never run.

            var alice8 = Caller.Create("alice");
            var maria8 = Caller.Create("maria", "Managers");
            var aiValues8 = "{\"orderId\":\"ORD-48221\",\"amount\":700}";
            var request8 = shield.Run(alice8, aiTool, aiValues8, "refund-ORD-48221");

            var result8 = shield.Reject(maria8, request8);
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ActionId: " + result8.ActionId);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();
        }
    }
}

