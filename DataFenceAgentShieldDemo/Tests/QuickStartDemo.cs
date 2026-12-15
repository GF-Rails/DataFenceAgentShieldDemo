// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public class YourRefundCode
    {
        public int Calls;

        public string IssueRefund(Refund refund)
        {
            Calls++;
            return "Refunded " + refund.Amount;
        }
    }

    public record Refund(string OrderId, decimal Amount);

    public static class QuickStartDemo
    {
        // This demo is the quick start. It shows how to give AgentShield your refund method, add a
        // rule that a refund over 100 needs a person to approve, and then send it what the AI asks
        // for, so a small refund runs and a large one waits.
        public static void StartDemo()
        {
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            var shield = new AgentShield(options);
            var user = Caller.Create("user-1001");
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval);
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) The AI asks for a refund of 25, so it runs.");
            // API: AgentShieldOptions, AgentShield, Caller, Rules, Allow, Run, Caller.Create, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 25, below the rule's limit of 100.
            // It runs because the rule only asks for approval when the amount is over 100.

            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":25}";

            var result1 = shield.Run(user, aiTool, aiValues1);
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ActionId: " + result1.ActionId);
            Console.WriteLine("   ApprovalId: " + result1.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result1.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (blocked) The AI asks for a refund of 5000. It waits for a person to approve.");
            // API: AgentShieldOptions, AgentShield, Caller, Rules, Allow, Run, Caller.Create, ToolBuilder.If, Rules.NeedsApproval, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 5000, over the rule's limit of 100.
            // It is blocked from running until a person approves, so no refund is issued.

            var aiValues2 = "{\"orderId\":\"ORD-48213\",\"amount\":5000}";

            var result2 = shield.Run(user, aiTool, aiValues2);
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ApprovalId: " + result2.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();
        }
    }
}
