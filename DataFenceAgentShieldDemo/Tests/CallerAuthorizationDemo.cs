// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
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
        // This demo shows how your own code decides who may use a tool and who may approve.
        // Approved examples come first: ordinary users, another tenant, and a manager approval.
        // Blocked examples come after: mallory, an unknown tool, a non-manager and no usable user.
        public static void StartDemo()
        {
            var options = new AgentShieldOptions();
            options.UserAuthorization = new EveryoneExceptMallory();

            Console.WriteLine("1. (approved) The user alice asks for a refund of 10.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice is not mallory, so the authorization hook lets her use the tool.
            // It is approved because 10 is not over 100, so the refund runs.

            var shield1 = new AgentShield(options);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aliceCaller = Caller.Create("alice");
            var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var alice = shield1.Run(aliceCaller, "IssueRefund", aiValues1);
            Console.WriteLine("   Status: " + alice.Status);
            Console.WriteLine("   ActionId: " + alice.ActionId);
            Console.WriteLine("   Output: " + alice.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + alice.ErrorCode);
            Console.WriteLine("   SafeMessage: " + alice.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The user bob asks for a refund of 10. Everyone except mallory may use the tool.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Bob is not mallory, so the authorization hook lets him use the tool.
            // It is approved because 10 is not over 100, so the refund runs.

            var shield2 = new AgentShield(options);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var bobCaller = Caller.Create("bob");
            var aiValues2 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var bob = shield2.Run(bobCaller, "IssueRefund", aiValues2);
            Console.WriteLine("   Status: " + bob.Status);
            Console.WriteLine("   ActionId: " + bob.ActionId);
            Console.WriteLine("   Output: " + bob.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + bob.ErrorCode);
            Console.WriteLine("   SafeMessage: " + bob.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) The user carol of another customer (tenant) asks for a refund of 10.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Carol signs in for a different tenant, and the hook still allows her.
            // It is approved because she is not mallory and 10 is not over 100.

            var shield3 = new AgentShield(options);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiValues3 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var carolCaller = Caller.CreateForTenant("other-company", "carol");
            var carol = shield3.Run(carolCaller, "IssueRefund", aiValues3);
            Console.WriteLine("   Status: " + carol.Status);
            Console.WriteLine("   ActionId: " + carol.ActionId);
            Console.WriteLine("   Output: " + carol.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + carol.ErrorCode);
            Console.WriteLine("   SafeMessage: " + carol.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) The manager maria approves the refund of 500 that alice asked for.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, Approve, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 500, which waits for a manager, and Maria is in Managers.
            // It is approved because the hook allows managers to approve, so the refund runs.

            var shield4 = new AgentShield(options);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aliceCaller4 = Caller.Create("alice");
            var mariaCaller = Caller.Create("maria", "Managers");
            var aiBigValues4 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var waiting = shield4.Run(aliceCaller4, "IssueRefund", aiBigValues4);

            var approved = shield4.Approve(mariaCaller, waiting);
            Console.WriteLine("   Status: " + approved.Status);
            Console.WriteLine("   ActionId: " + approved.ActionId);
            Console.WriteLine("   Output: " + approved.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The user mallory asks for a refund of 10.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Mallory asks for a refund of 10, and the authorization hook denies her.
            // It is blocked because the hook answers ASA001 for the user mallory.

            var shield5 = new AgentShield(options);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiValues5 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var malloryCaller = Caller.Create("mallory");
            var mallory = shield5.Run(malloryCaller, "IssueRefund", aiValues5);
            Console.WriteLine("   Status: " + mallory.Status);
            Console.WriteLine("   ActionId: " + mallory.ActionId);
            Console.WriteLine("   Output: " + mallory.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + mallory.ErrorCode);
            Console.WriteLine("   SafeMessage: " + mallory.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI names DeleteEverything, which was never registered with Allow.
            // It is blocked because only registered tools can run (AST001).

            var shield6 = new AgentShield(options);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aliceCaller6 = Caller.Create("alice");
            var aiUnknownTool = "DeleteEverything";

            var unknown = shield6.Run(aliceCaller6, aiUnknownTool, "{}");
            Console.WriteLine("   Status: " + unknown.Status);
            Console.WriteLine("   ActionId: " + unknown.ActionId);
            Console.WriteLine("   Output: " + unknown.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + unknown.ErrorCode);
            Console.WriteLine("   SafeMessage: " + unknown.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) The user bob, who is not a manager, tries to approve a refund of 500.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, Approve, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 500, which waits, and Bob tries to approve it.
            // It is blocked because the hook answers ASA003 for anyone outside Managers.

            var shield7 = new AgentShield(options);
            shield7.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aliceCaller7 = Caller.Create("alice");
            var bobCaller7 = Caller.Create("bob");
            var aiBigValues7 = "{\"orderId\":\"ORD-48214\",\"amount\":500}";
            var secondWaiting = shield7.Run(aliceCaller7, "IssueRefund", aiBigValues7);

            var notManager = shield7.Approve(bobCaller7, secondWaiting);
            Console.WriteLine("   Status: " + notManager.Status);
            Console.WriteLine("   ActionId: " + notManager.ActionId);
            Console.WriteLine("   Output: " + notManager.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + notManager.ErrorCode);
            Console.WriteLine("   SafeMessage: " + notManager.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A sign-in that gives no usable user asks for a refund of 10.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The sign-in gave an empty user id, so there is no usable caller.
            // It is blocked because a caller without an id is not valid (AST005).

            var shield8 = new AgentShield(options);
            shield8.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiValues8 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var noOneCaller = Caller.Create("");
            var noOne = shield8.Run(noOneCaller, "IssueRefund", aiValues8);
            Console.WriteLine("   Status: " + noOne.Status);
            Console.WriteLine("   ActionId: " + noOne.ActionId);
            Console.WriteLine("   Output: " + noOne.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + noOne.ErrorCode);
            Console.WriteLine("   SafeMessage: " + noOne.SafeMessage);
            Console.WriteLine();
        }
    }
}
