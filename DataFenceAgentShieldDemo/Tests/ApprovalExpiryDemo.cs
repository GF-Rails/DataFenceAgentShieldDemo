// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class ApprovalExpiryDemo
    {
        // This demo shows that a waiting request must be decided within the approval lifetime, here
        // 1 hour on a clock the demo controls. It shows approvals that come in time, approvals that
        // come too late, and an approval by someone who is not a manager.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var clock = new DemoClock();
            var options = new AgentShieldOptions();
            options.Clock = clock;
            options.ApproverGroup = "Managers";
            options.ApprovalLifetime = TimeSpan.FromHours(1);
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice = Caller.Create("alice");
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) A refund of 400 waits. The manager approves after 30 minutes.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 400 waits, the demo clock moves on 30 minutes, then Maria approves it.
            // It is approved because 30 minutes is inside the 1 hour approval lifetime.

            var manager1 = Caller.Create("maria", "Managers");
            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":400}";
            var request1 = shield.Run(alice, aiTool, aiValues1);

            clock.Advance(TimeSpan.FromMinutes(30));
            var result1 = shield.Approve(manager1, request1.ApprovalId!);
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ActionId: " + result1.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result1.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Another refund of 400 waits. The manager approves after 59 minutes.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 400 waits, the demo clock moves on 59 minutes, then Maria approves it.
            // It is approved because 59 minutes is just inside the 1 hour approval lifetime.

            var manager2 = Caller.Create("maria", "Managers");
            var aiValues2 = "{\"orderId\":\"ORD-48214\",\"amount\":400}";
            var request2 = shield.Run(alice, aiTool, aiValues2);

            clock.Advance(TimeSpan.FromMinutes(59));
            var result2 = shield.Approve(manager2, request2.ApprovalId!);
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A new refund of 400 waits. The manager approves it at once.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A new refund of 400 waits and Maria approves it straight away.
            // It is approved because the request was only just made, so its hour has not run out.

            var manager3 = Caller.Create("maria", "Managers");
            var aiValues3 = "{\"orderId\":\"ORD-48215\",\"amount\":400}";
            var request3 = shield.Run(alice, aiTool, aiValues3);

            var result3 = shield.Approve(manager3, request3.ApprovalId!);
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ActionId: " + result3.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (blocked) A refund of 400 waits. The manager approves after 61 minutes.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 400 waits, the demo clock moves on 61 minutes, and Maria tries to approve
            // It is blocked because 61 minutes is past the 1 hour approval lifetime.

            var manager4 = Caller.Create("maria", "Managers");
            var aiValues4 = "{\"orderId\":\"ORD-48216\",\"amount\":400}";
            var request4 = shield.Run(alice, aiTool, aiValues4);

            clock.Advance(TimeSpan.FromMinutes(61));
            var result4 = shield.Approve(manager4, request4.ApprovalId!);
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) A refund of 400 waits. The manager approves after 2 hours.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A refund of 400 waits, the demo clock moves on 2 hours, then Maria tries to approve.
            // It is blocked because 2 hours is past the 1 hour approval lifetime.

            var manager5 = Caller.Create("maria", "Managers");
            var aiValues5 = "{\"orderId\":\"ORD-48217\",\"amount\":400}";
            var request5 = shield.Run(alice, aiTool, aiValues5);

            clock.Advance(TimeSpan.FromHours(2));
            var result5 = shield.Approve(manager5, request5.ApprovalId!);
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) Alice tries to approve a new refund of 400 before the manager does.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.Clock, AgentShieldOptions.ApproverGroup, AgentShieldOptions.ApprovalLifetime, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.ActionId, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A new refund of 400 waits and Alice, who is not in Managers, tries to approve it.
            // It is blocked because only people in the Managers group may approve.

            var aiValues6 = "{\"orderId\":\"ORD-48218\",\"amount\":400}";
            var request6 = shield.Run(alice, aiTool, aiValues6);

            var result6 = shield.Approve(alice, request6.ApprovalId!);
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ActionId: " + result6.ActionId);
            Console.WriteLine("   ReplayableOutput: " + result6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();
        }
    }
}
