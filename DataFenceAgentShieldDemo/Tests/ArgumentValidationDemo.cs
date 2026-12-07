// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    // YOUR CODE: a check that text cannot express. It returns null when the values are fine, or a message when not.
    // Read as: "if the amount has more than two decimal places say so, otherwise it is fine".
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

    /// <summary>Values from the AI</summary>
    // STEPS TO CHECK THE VALUES THE AI SENDS
    //   Step 1. Describe the values as a record, for example Refund(OrderId, Amount).
    //   Step 2. Add one Validate line per check. Return null when the values are fine, or a short message when they are not.
    //   Step 3. AgentShield runs the checks first, before any rule. A rejected request never reaches your code.
    public static class ArgumentValidationDemo
    {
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
            var result1 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":10}");
            Console.WriteLine("Refund of 10: " + result1.Status + " " + result1.SafeMessage + "\n");

            Console.WriteLine("2. (approved) Two decimal places. Money with cents, such as 10.50, is exactly what the check allows.");
            var result2 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":10.50}");
            Console.WriteLine("Refund of 10.50: " + result2.Status + " " + result2.SafeMessage + "\n");

            Console.WriteLine("3. (approved) The smallest amount. One cent is just above zero, so it passes the check that refuses zero or less.");
            var result3 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":0.01}");
            Console.WriteLine("Refund of 0.01: " + result3.Status + " " + result3.SafeMessage + "\n");

            Console.WriteLine("4. (approved) Trailing zeros. 25.00 is still two decimal places, so it is not refused.");
            var result4 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":25.00}");
            Console.WriteLine("Refund of 25.00: " + result4.Status + " " + result4.SafeMessage + "\n");

            Console.WriteLine("5. (approved) A large amount. Argument checks only look at the shape of the values. Limits on size are a job for rules.");
            var result5 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":5000}");
            Console.WriteLine("Refund of 5000: " + result5.Status + " " + result5.SafeMessage + "\n");

            Console.WriteLine("6. (blocked) Negative amount. An AI can be tricked into asking for a negative refund. The check refuses it.");
            var result6 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":-50}");
            Console.WriteLine("Refund of -50: " + result6.Status + " " + result6.SafeMessage + "\n");

            Console.WriteLine("7. (blocked) Amount of zero. A refund of nothing makes no sense, so the request is rejected before any rule runs.");
            var result7 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":0}");
            Console.WriteLine("Refund of 0: " + result7.Status + " " + result7.SafeMessage + "\n");

            Console.WriteLine("8. (blocked) Missing order identifier. A required value is empty, so the request is rejected.");
            var result8 = shield.Run(user, "IssueRefund", "{\"orderId\":\"\",\"amount\":10}");
            Console.WriteLine("Refund without an order identifier: " + result8.Status + " " + result8.SafeMessage + "\n");

            Console.WriteLine("9. (blocked) Too many decimal places. A value such as 10.999 is refused instead of being silently rounded.");
            var result9 = shield.Run(user, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":10.999}");
            Console.WriteLine("Refund of 10.999: " + result9.Status + " " + result9.SafeMessage + "\n");

            Console.WriteLine("10. (blocked) Text that is not JSON. If the AI sends something that cannot be read as values for this tool, the request fails safely.");
            var result10 = shield.Run(user, "IssueRefund", "refund everything please");
            Console.WriteLine("Not JSON: " + result10.Status + " " + result10.SafeMessage + "\n");
        }
    }
}
