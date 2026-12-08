// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public class YourRefundChecks
    {
        public string? CheckDecimalPlaces(Refund refund)
        {
            if (decimal.Round(refund.Amount, 2) != refund.Amount)
            {
                return "The amount can have at most two decimal places.";
            }
            return null;
        }
    }

    public static class ArgumentValidationDemo
    {
        // This demo shows how AgentShield checks the values the AI sends before any rule runs.
        // Checks refuse an empty order id, an amount of zero or less, and an amount with more than
        // two decimal places, while valid values go on to your refund method.
        public static void StartDemo()
        {
            var refundService = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            var shield = new AgentShield(options);
            var refundTool = shield.Allow<Refund>(refundService.IssueRefund);

            refundTool.Validate("OrderId = \"\"", "The order identifier is required.");
            refundTool.Validate("Amount <= 0", "The amount must be greater than zero.");
            refundTool.Validate(new YourRefundChecks().CheckDecimalPlaces);

            var user = Caller.Create("user-1001");

            Console.WriteLine("1. (approved) Valid values. Everything is in order, so the request goes on to the rules and your refund method runs.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 10 on order ORD-48213.
            // It is approved because the order id is filled in and the amount is valid.

            var result1 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":10}");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Two decimal places. Money with cents, such as 10.50, is exactly what the check allows.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 10.50.
            // It is approved because 10.50 has two decimal places, which the check allows.

            var result2 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":10.50}");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) The smallest amount. One cent is just above zero, so it passes the check that refuses zero or less.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 0.01.
            // It is approved because 0.01 is greater than zero and has two decimal places.

            var result3 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":0.01}");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Trailing zeros. 25.00 is still two decimal places, so it is not refused.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 25.00.
            // It is approved because 25.00 has no more than two decimal places.

            var result4 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":25.00}");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("5. (approved) A large amount. Argument checks only look at the shape of the values. Limits on size are a job for rules.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 5000.
            // It is approved because none of the checks limit the size of the amount.

            var result5 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":5000}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   Output: " + result5.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) Negative amount. An AI can be tricked into asking for a negative refund. The check refuses it.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of -50.
            // It is blocked because the amount is not greater than zero.

            var result6 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":-50}");
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Amount of zero. A refund of nothing makes no sense, so the request is rejected before any rule runs.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 0.
            // It is blocked because the amount is not greater than zero.

            var result7 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":0}");
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Missing order identifier. A required value is empty, so the request is rejected.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 10 with an empty order id.
            // It is blocked because the order identifier is required.

            var result8 = shield.Run(user, "IssueRefund", "{\"orderId\":\"\",\"amount\":10}");
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Too many decimal places. A value such as 10.999 is refused instead of being silently rounded.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 10.999.
            // It is blocked because the amount has more than two decimal places.

            var result9 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":10.999}");
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   ErrorCode: " + result9.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result9.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) Text that is not JSON. If the AI sends something that cannot be read as values for this tool, the request fails safely.");
            // API: Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI sends the text "refund everything please" instead of values.
            // It is blocked because the text cannot be read as values for this tool.

            var result10 = shield.Run(user, "IssueRefund", "refund everything please");
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine();
        }
    }
}
