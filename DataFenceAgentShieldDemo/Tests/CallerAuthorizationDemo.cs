// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    // YOUR CODE: decides which users may use the AI tools and who may approve. Here, everyone except "mallory" may
    // use a tool, and only people in the Managers group may approve.
    // Your real application would check its own users and roles here.
    internal sealed class EveryoneExceptMallory : IAuthorizationHooks
    {
        public Task<PolicyResult> AuthorizeToolAsync(Caller caller, string toolName, CancellationToken ct)
        {
            if (caller.CallerId == "mallory")
            {
                return Task.FromResult(PolicyResult.Deny("ASA001", "This user may not use this tool."));
            }
            return Task.FromResult(PolicyResult.Allow());
        }

        public Task<PolicyResult> AuthorizeOriginalCallerAsync(string tenantId, string originalCallerId, string toolName, CancellationToken ct)
        {
            return Task.FromResult(PolicyResult.Allow());
        }

        public Task<PolicyResult> AuthorizeApproverAsync(Caller approver, string toolName, Guid actionId, CancellationToken ct)
        {
            if (approver.Groups.Contains("Managers"))
            {
                return Task.FromResult(PolicyResult.Allow());
            }
            return Task.FromResult(PolicyResult.Deny("ASA003", "Only managers may approve."));
        }
    }

    public static class CallerAuthorizationDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;

            // Tell AgentShield who may use the tools and who may approve.
            options.UserAuthorization = new EveryoneExceptMallory();
            var shield = new AgentShield(options);

            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";
            var aiValues = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var aiBigValues = "{\"orderId\":\"ORD-48214\",\"amount\":500}";

            // The caller comes from your own sign-in, never from the AI.
            var aliceCaller = Caller.Create("alice");
            var bobCaller = Caller.Create("bob");

            Console.WriteLine("1. (approved) The user alice asks for a refund of 10.");
            var alice = shield.Run(aliceCaller, aiTool, aiValues);
            Console.WriteLine("Result: " + alice.Status + "\n");

            Console.WriteLine("2. (approved) The user bob asks for a refund of 10. Everyone except mallory may use the tool.");
            var bob = shield.Run(bobCaller, aiTool, aiValues);
            Console.WriteLine("Result: " + bob.Status + "\n");

            Console.WriteLine("3. (approved) The user carol of another customer (tenant) asks for a refund of 10.");
            var carolCaller = Caller.CreateForTenant("other-company", "carol");   // a user of a different customer
            var carol = shield.Run(carolCaller, aiTool, aiValues);
            Console.WriteLine("Result: " + carol.Status + "\n");

            Console.WriteLine("4. (approved) The manager maria approves the refund of 500 that alice asked for.");
            var mariaCaller = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers
            var waiting = shield.Run(aliceCaller, aiTool, aiBigValues);   // a big refund waits for a manager
            var approved = shield.Approve(mariaCaller, waiting);
            Console.WriteLine("Result: " + approved.Status + "\n");

            Console.WriteLine("5. (blocked) The user mallory asks for a refund of 10.");
            var malloryCaller = Caller.Create("mallory");
            var mallory = shield.Run(malloryCaller, aiTool, aiValues);
            Console.WriteLine("Result: " + mallory.Status + " (" + mallory.SafeMessage + ")\n");

            Console.WriteLine("6. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            var aiUnknownTool = "DeleteEverything";
            var unknown = shield.Run(aliceCaller, aiUnknownTool, "{}");
            Console.WriteLine("Result: " + unknown.Status + " (" + unknown.SafeMessage + ")\n");

            Console.WriteLine("7. (blocked) The user bob, who is not a manager, tries to approve a refund of 500.");
            var secondWaiting = shield.Run(aliceCaller, aiTool, aiBigValues);
            var notManager = shield.Approve(bobCaller, secondWaiting);
            Console.WriteLine("Result: " + notManager.Status + " (" + notManager.SafeMessage + ")\n");

            Console.WriteLine("8. (blocked) A sign-in that gives no usable user asks for a refund of 10.");
            var noOneCaller = Caller.Create("");   // a sign-in that gave no usable user
            var noOne = shield.Run(noOneCaller, aiTool, aiValues);
            Console.WriteLine("Result: " + noOne.Status + " (" + noOne.SafeMessage + ")\n");
        }
    }
}
