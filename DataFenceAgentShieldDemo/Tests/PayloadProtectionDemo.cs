// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class PayloadProtectionDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();

            // A waiting request has to remember what the AI asked for, until a person decides.
            // The protector locks (encrypts) those values first. This demo's protector keeps its key in memory only.
            var protector = new EncryptingProtector();

            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.PayloadProtection = protector;
            options.ApproverGroup = "Managers";   // only people in the Managers group may approve
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var alice = Caller.Create("alice");
            var manager = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";
            var aiValues = "{\"orderId\":\"SECRET-77\",\"amount\":900}";

            // Two big refunds wait for approval. The protector locks the values of each one.
            var waiting = shield.Run(alice, aiTool, aiValues);

            Console.WriteLine("1. (approved) The manager approves. The values are unlocked and your method runs.");
            var approved = shield.Approve(manager, waiting.ApprovalId!);
            Console.WriteLine("Result: " + approved.Status + "\n");

            Console.WriteLine("2. (approved) The manager opens the list of waiting requests. It shows the function, who asked and the key, never the values from the AI.");
            foreach (var pending in shield.ListPending(manager))
                Console.WriteLine(pending.ToolName + ", asked by " + pending.RequestedBy + " (the values stay locked)");
            Console.WriteLine();

            Console.WriteLine("3. (approved) The AI asks for a refund of 20. It needs no approval, so nothing has to be stored or locked.");
            var aiSmallValues = "{\"orderId\":\"SECRET-79\",\"amount\":20}";
            var small = shield.Run(alice, aiTool, aiSmallValues);
            Console.WriteLine("Result: " + small.Status + "\n");

            Console.WriteLine("4. (blocked) The AI asks for a refund of 900 for order SECRET-77. It waits for approval.");
            Console.WriteLine("Result: " + waiting.Status);
            string stored = System.Text.Encoding.UTF8.GetString(protector.LastStored!);
            Console.WriteLine("   Can the stored data be read as text? " + (stored.Contains("SECRET-77") ? "Yes" : "No, it is locked.") + "\n");

            Console.WriteLine("5. (blocked) Alice, who is not a manager, tries to approve the second refund.");
            var aiSecondValues = "{\"orderId\":\"SECRET-78\",\"amount\":800}";
            var second = shield.Run(alice, aiTool, aiSecondValues);
            var notAllowed = shield.Approve(alice, second);
            Console.WriteLine("Result: " + notAllowed.Status + " " + notAllowed.SafeMessage);
            Console.WriteLine("   Can the stored data be read as text? " + (System.Text.Encoding.UTF8.GetString(protector.LastStored!).Contains("SECRET-78") ? "Yes" : "No, it is still locked.") + "\n");

            Console.WriteLine("6. (blocked) No protector and no TestMode. AgentShield will not store waiting values unlocked, so it refuses every request.");
            var plainOptions = new AgentShieldOptions();
            plainOptions.ApproverGroup = "Managers";
            var plainShield = new AgentShield(plainOptions);
            var plainTool = plainShield.Allow<Refund>(myCode.IssueRefund);
            plainTool.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var noProtector = plainShield.Run(alice, aiTool, aiValues);
            Console.WriteLine("Result: " + noProtector.Status + " " + noProtector.SafeMessage + "\n");
        }
    }
}
