// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class UsersDemo
    {
        private sealed class QuietRefundCode
        {
            public string IssueRefund(Refund refund) => "Refunded " + refund.Amount;
        }

        // This demo shows how the signed-in user of your application (a ClaimsPrincipal) becomes
        // the AgentShield Caller. Its id goes to the audit log and can be read by your authorization.
        // Approved examples come first, blocked examples after.
        public static void StartDemo()
        {
            var myCode = new QuietRefundCode();

            Console.WriteLine("1. (approved) A caller created from a plain user id");
            // API: AgentShield, Rules, Caller, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, Caller.CallerId, Caller.TenantId, Caller.IsValid, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Creates a caller for an application with one tenant. The tenant is named default.
            // Approved: the caller is valid and 10 is not over 100.

            var shield1 = new AgentShield();
            shield1.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller1 = Caller.Create("alice");
            var small1 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result1 = shield1.Run(caller1, "IssueRefund", small1);
            Console.WriteLine("   CallerId: " + caller1.CallerId + " Tenant: " + caller1.TenantId + " IsValid: " + caller1.IsValid);
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ActionId: " + result1.ActionId);
            Console.WriteLine("   ApprovalId: " + result1.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result1.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A signed-in user created with DataFenceUser");
            // API: AgentShield, Rules, Caller, DataFenceUser, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Creates the signed-in user from a plain user id, without a ClaimsPrincipal of your own.
            // Approved: the caller is valid and 10 is not over 100.

            var shield2 = new AgentShield();
            shield2.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller2 = Caller.FromPrincipal(DataFenceUser.Create("bob"));
            var small2 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result2 = shield2.Run(caller2, "IssueRefund", small2);
            Console.WriteLine("   CallerId: " + caller2.CallerId);
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ApprovalId: " + result2.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A signed-in user from a ClaimsPrincipal");
            // API: AgentShield, Rules, Caller, DataFenceClaims, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, Caller.CallerId, DataFenceClaims.TenantId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Converts the ClaimsPrincipal of your application, such as HttpContext.User.
            // Approved: the caller id is taken from the user, and 10 is not over 100.

            var shield3 = new AgentShield();
            shield3.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller3 = Caller.FromPrincipal(DemoOnly.GetUser("ann"));
            var small3 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result3 = shield3.Run(caller3, "IssueRefund", small3);
            Console.WriteLine("   CallerId: " + caller3.CallerId);
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ActionId: " + result3.ActionId);
            Console.WriteLine("   ApprovalId: " + result3.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A user with a tenant and roles");
            // API: AgentShield, Rules, Caller, DataFenceUser, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, Caller.CallerId, Caller.TenantId, Caller.Groups, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Creates a user with a tenant and a role. The caller keeps the tenant and the groups.
            // Approved: the caller is valid and 10 is not over 100.

            var shield4 = new AgentShield();
            shield4.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var roles4 = new string[] { "Managers" };
            var caller4 = Caller.FromPrincipal(DataFenceUser.Create("bob", "acme", roles4));
            var small4 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result4 = shield4.Run(caller4, "IssueRefund", small4);
            Console.WriteLine("   CallerId: " + caller4.CallerId + " Tenant: " + caller4.TenantId + " Groups: " + string.Join(",", caller4.Groups));
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ApprovalId: " + result4.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (approved) The audit log stores the caller as a hash");
            // API: AuditLog, AgentShieldOptions, AgentShield, Rules, Caller, DataFenceUser, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditLog, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Runs a refund for bob, then reads the log.
            // Approved: the entries name the caller as a hash, not as bob.

            var log5 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options5 = new AgentShieldOptions();
            options5.AuditLog = log5;
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller5 = Caller.FromPrincipal(DataFenceUser.Create("bob"));
            var small5 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result5 = shield5.Run(caller5, "IssueRefund", small5);
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ApprovalId: " + result5.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            foreach (var entry in log5.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("6. (approved) The audit log stores the caller id as it is");
            // API: AuditLog, AgentShieldOptions, AgentShield, Rules, Caller, DataFenceUser, Allow, Run, AuditLogMode.Create, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Sets AuditCallerIdMode to Raw, runs a refund for bob, then reads the log.
            // Approved: the entries name bob.

            var log6 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options6 = new AgentShieldOptions();
            options6.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options6.AuditLog = log6;
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller6 = Caller.FromPrincipal(DataFenceUser.Create("bob"));
            var small6 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result6 = shield6.Run(caller6, "IssueRefund", small6);
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ActionId: " + result6.ActionId);
            Console.WriteLine("   ApprovalId: " + result6.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            foreach (var entry in log6.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("7. (approved) A manager approves a waiting refund");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.ApprovalId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The requester is alice. The approver is maria, who is in the Managers group.
            // Approved: maria is a manager, so the refund runs.

            var options7 = new AgentShieldOptions();
            options7.ApproverGroup = "Managers";
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var requester7 = Caller.Create("alice");
            var manager7 = Caller.Create("maria", "Managers");
            var large7 = "{\"orderId\":\"ORD-48214\",\"amount\":5000}";
            var waiting7 = shield7.Run(requester7, "IssueRefund", large7);

            var approved7 = shield7.Approve(manager7, waiting7.ApprovalId!);
            Console.WriteLine("   Status: " + approved7.Status);
            Console.WriteLine("   ActionId: " + approved7.ActionId);
            Console.WriteLine("   ApprovalId: " + approved7.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + approved7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A signed-in user asks for a refund of 5000 and it waits");
            // API: AgentShield, Rules, Caller, DataFenceUser, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A valid caller is not enough. The rule still decides.
            // Blocked: the refund is over 100, so it waits for a person to approve.

            var shield8 = new AgentShield();
            shield8.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller8 = Caller.FromPrincipal(DataFenceUser.Create("bob"));
            var large8 = "{\"orderId\":\"ORD-48214\",\"amount\":5000}";

            var result8 = shield8.Run(caller8, "IssueRefund", large8);
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ActionId: " + result8.ActionId);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Your authorization refuses the user mallory");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, DataFenceClaims, Allow, Run, AgentShieldOptions.UserAuthorization, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, Caller.CallerId, Caller.Groups, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, DataFenceClaims.TenantId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Mallory is signed in, so the caller is valid and your authorization decides.
            // Blocked: the authorization answers ASA001 for mallory.

            var options9 = new AgentShieldOptions();
            options9.UserAuthorization = new EveryoneExceptMallory();
            var shield9 = new AgentShield(options9);
            shield9.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller9 = Caller.FromPrincipal(DemoOnly.GetUser("mallory"));
            var small9 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result9 = shield9.Run(caller9, "IssueRefund", small9);
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   ActionId: " + result9.ActionId);
            Console.WriteLine("   ApprovalId: " + result9.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result9.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result9.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result9.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) A user who is not signed in");
            // API: AgentShield, Rules, Caller, DataFenceUser, Allow, Run, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, DataFenceUser.Create, Caller.IsValid, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // An anonymous user gives a caller that is not valid.
            // Blocked: a caller without an id is not valid (AST005).

            var shield10 = new AgentShield();
            shield10.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller10 = Caller.FromPrincipal(DataFenceUser.Create());
            var small10 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result10 = shield10.Run(caller10, "IssueRefund", small10);
            Console.WriteLine("   IsValid: " + caller10.IsValid);
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ActionId: " + result10.ActionId);
            Console.WriteLine("   ApprovalId: " + result10.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result10.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) A user who is not a manager tries to approve");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, Allow, Run, Approve, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Bob is signed in but is not in the Managers group.
            // Blocked: only people in the Managers group may approve (ASA003).

            var options11 = new AgentShieldOptions();
            options11.ApproverGroup = "Managers";
            var shield11 = new AgentShield(options11);
            shield11.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var requester11 = Caller.Create("alice");
            var notManager11 = Caller.Create("bob");
            var large11 = "{\"orderId\":\"ORD-48214\",\"amount\":5000}";
            var waiting11 = shield11.Run(requester11, "IssueRefund", large11);

            var approved11 = shield11.Approve(notManager11, waiting11.ApprovalId!);
            Console.WriteLine("   Status: " + approved11.Status);
            Console.WriteLine("   ActionId: " + approved11.ActionId);
            Console.WriteLine("   ApprovalId: " + approved11.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + approved11.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved11.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved11.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) A refused request is written to the audit log with the caller");
            // API: AuditLog, AgentShieldOptions, AgentShield, Rules, Caller, PolicyResult, IAuthorizationHooks, DataFenceClaims, Allow, Run, AuditLogMode.Create, AgentShieldOptions.UserAuthorization, AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, ToolBuilder.If, Rules.NeedsApproval, Caller.FromPrincipal, Caller.CallerId, Caller.Groups, PolicyResult.Deny, PolicyResult.Allow, IAuthorizationHooks.AuthorizeToolAsync, IAuthorizationHooks.AuthorizeOriginalCallerAsync, IAuthorizationHooks.AuthorizeApproverAsync, DataFenceClaims.TenantId, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Runs a refund for mallory, then reads the log.
            // Blocked: your authorization refuses mallory, and the entries name the caller.

            var log12 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options12 = new AgentShieldOptions();
            options12.UserAuthorization = new EveryoneExceptMallory();
            options12.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options12.AuditLog = log12;
            var shield12 = new AgentShield(options12);
            shield12.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller12 = Caller.FromPrincipal(DemoOnly.GetUser("mallory"));
            var small12 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";

            var result12 = shield12.Run(caller12, "IssueRefund", small12);
            Console.WriteLine("   Status: " + result12.Status);
            Console.WriteLine("   ActionId: " + result12.ActionId);
            Console.WriteLine("   ApprovalId: " + result12.ApprovalId);
            Console.WriteLine("   ReplayableOutput: " + result12.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result12.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result12.SafeMessage);
            foreach (var entry in log12.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();
        }
    }
}
