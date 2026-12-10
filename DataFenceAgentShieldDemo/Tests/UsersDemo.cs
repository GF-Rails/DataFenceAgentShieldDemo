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
            var small = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
            var large = "{\"orderId\":\"ORD-48214\",\"amount\":5000}";

            Console.WriteLine("1. (approved) A caller created from a plain user id");
            // API: Caller.Create, Caller.CallerId, Caller.TenantId, Caller.IsValid, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // Creates a caller for an application with one tenant. The tenant is named default.
            // Approved: the caller is valid and 10 is not over 100.

            var shield1 = new AgentShield();
            shield1.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller1 = Caller.Create("alice");

            var result1 = shield1.Run(caller1, "IssueRefund", small);
            Console.WriteLine("   CallerId: " + caller1.CallerId + " Tenant: " + caller1.TenantId + " IsValid: " + caller1.IsValid);
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ReplayableOutput: " + result1.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A signed-in user created with DataFenceUser");
            // API: DataFenceUser.Create, Caller.FromPrincipal, Caller.CallerId, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // Creates the signed-in user from a plain user id, without a ClaimsPrincipal of your own.
            // Approved: the caller is valid and 10 is not over 100.

            var shield2 = new AgentShield();
            shield2.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller2 = Caller.FromPrincipal(DataFenceUser.Create("bob"));

            var result2 = shield2.Run(caller2, "IssueRefund", small);
            Console.WriteLine("   CallerId: " + caller2.CallerId);
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ReplayableOutput: " + result2.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A signed-in user from a ClaimsPrincipal");
            // API: Caller.FromPrincipal, Caller.CallerId, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // Converts the ClaimsPrincipal of your application, such as HttpContext.User.
            // Approved: the caller id is taken from the user, and 10 is not over 100.

            var shield3 = new AgentShield();
            shield3.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller3 = Caller.FromPrincipal(DemoOnly.GetUser("ann"));

            var result3 = shield3.Run(caller3, "IssueRefund", small);
            Console.WriteLine("   CallerId: " + caller3.CallerId);
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ReplayableOutput: " + result3.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A user with a tenant and roles");
            // API: DataFenceUser.Create, Caller.FromPrincipal, Caller.CallerId, Caller.TenantId, Caller.Groups, Run, AgentShieldResult.Status
            // Creates a user with a tenant and a role. The caller keeps the tenant and the groups.
            // Approved: the caller is valid and 10 is not over 100.

            var shield4 = new AgentShield();
            shield4.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var roles4 = new string[] { "Managers" };
            var caller4 = Caller.FromPrincipal(DataFenceUser.Create("bob", "acme", roles4));

            var result4 = shield4.Run(caller4, "IssueRefund", small);
            Console.WriteLine("   CallerId: " + caller4.CallerId + " Tenant: " + caller4.TenantId + " Groups: " + string.Join(",", caller4.Groups));
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine();

            Console.WriteLine("5. (approved) The audit log stores the caller as a hash");
            // API: AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, Caller.FromPrincipal, Run
            // Runs a refund for bob, then reads the log.
            // Approved: the entries name the caller as a hash, not as bob.

            var log5 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options5 = new AgentShieldOptions();
            options5.AuditLog = log5;
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller5 = Caller.FromPrincipal(DataFenceUser.Create("bob"));

            var result5 = shield5.Run(caller5, "IssueRefund", small);
            Console.WriteLine("   Status: " + result5.Status);
            foreach (var entry in log5.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("6. (approved) The audit log stores the caller id as it is");
            // API: AgentShieldOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.CallerId, Caller.FromPrincipal, Run
            // Sets AuditCallerIdMode to Raw, runs a refund for bob, then reads the log.
            // Approved: the entries name bob.

            var log6 = new AuditLog("agentshield-audit-demo.log", AuditLogMode.Create);
            var options6 = new AgentShieldOptions();
            options6.AuditCallerIdMode = AuditCallerIdMode.Raw;
            options6.AuditLog = log6;
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller6 = Caller.FromPrincipal(DataFenceUser.Create("bob"));

            var result6 = shield6.Run(caller6, "IssueRefund", small);
            Console.WriteLine("   Status: " + result6.Status);
            foreach (var entry in log6.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("7. (approved) A manager approves a waiting refund");
            // API: AgentShieldOptions.ApproverGroup, Caller.Create, Run, Approve, AgentShieldResult.ApprovalId, AgentShieldResult.Status
            // The requester is alice. The approver is maria, who is in the Managers group.
            // Approved: maria is a manager, so the refund runs.

            var options7 = new AgentShieldOptions();
            options7.ApproverGroup = "Managers";
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var requester7 = Caller.Create("alice");
            var manager7 = Caller.Create("maria", "Managers");
            var waiting7 = shield7.Run(requester7, "IssueRefund", large);
            var approved7 = shield7.Approve(manager7, waiting7.ApprovalId!);
            Console.WriteLine("   Status: " + approved7.Status);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) A signed-in user asks for a refund of 5000 and it waits");
            // API: Caller.FromPrincipal, Run, AgentShieldResult.Status, AgentShieldResult.ApprovalId
            // A valid caller is not enough. The rule still decides.
            // Blocked: the refund is over 100, so it waits for a person to approve.

            var shield8 = new AgentShield();
            shield8.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller8 = Caller.FromPrincipal(DataFenceUser.Create("bob"));

            var result8 = shield8.Run(caller8, "IssueRefund", large);
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Your authorization refuses the user mallory");
            // API: AgentShieldOptions.UserAuthorization, Caller.FromPrincipal, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Mallory is signed in, so the caller is valid and your authorization decides.
            // Blocked: the authorization answers ASA001 for mallory.

            var options9 = new AgentShieldOptions();
            options9.UserAuthorization = new EveryoneExceptMallory();
            var shield9 = new AgentShield(options9);
            shield9.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller9 = Caller.FromPrincipal(DemoOnly.GetUser("mallory"));

            var result9 = shield9.Run(caller9, "IssueRefund", small);
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   ErrorCode: " + result9.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result9.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) A user who is not signed in");
            // API: DataFenceUser.Create, Caller.FromPrincipal, Caller.IsValid, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // An anonymous user gives a caller that is not valid.
            // Blocked: a caller without an id is not valid (AST005).

            var shield10 = new AgentShield();
            shield10.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var caller10 = Caller.FromPrincipal(DataFenceUser.Create());

            var result10 = shield10.Run(caller10, "IssueRefund", small);
            Console.WriteLine("   IsValid: " + caller10.IsValid);
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) A user who is not a manager tries to approve");
            // API: AgentShieldOptions.ApproverGroup, Caller.Create, Run, Approve, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Bob is signed in but is not in the Managers group.
            // Blocked: only people in the Managers group may approve (ASA003).

            var options11 = new AgentShieldOptions();
            options11.ApproverGroup = "Managers";
            var shield11 = new AgentShield(options11);
            shield11.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var requester11 = Caller.Create("alice");
            var notManager11 = Caller.Create("bob");
            var waiting11 = shield11.Run(requester11, "IssueRefund", large);
            var approved11 = shield11.Approve(notManager11, waiting11.ApprovalId!);
            Console.WriteLine("   Status: " + approved11.Status);
            Console.WriteLine("   ErrorCode: " + approved11.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved11.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) A refused request is written to the audit log with the caller");
            // API: AgentShieldOptions.UserAuthorization, AgentShieldOptions.AuditCallerIdMode, AgentShieldOptions.AuditLog, AuditLog, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, Run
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

            var result12 = shield12.Run(caller12, "IssueRefund", small);
            Console.WriteLine("   Status: " + result12.Status);
            foreach (var entry in log12.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();
        }
    }
}
