// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;
using DataFence.AgentShield.SqlServer;

namespace Demo.Tests
{
    public static class SqlServerDemo
    {
        // This demo shows the same scenarios on SQL Server, so records survive a restart.
        // Approved examples come first: tables, a stored refund, a restart approval and recovery.
        // Blocked examples come after: a retry, a waiting refund, a changed amount, a non-approver.
        public static async Task StartDemo()
        {
            string? connectionString = Environment.GetEnvironmentVariable("AGENTSHIELD_DEMO_SQL");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("This demo needs a SQL Server test database. Every other demo works without one.");
                Console.WriteLine("Example: Server=localhost;Database=TestDatabase;Integrated Security=true;TrustServerCertificate=true");
                Console.Write("Connection string (press Enter to skip): ");
                connectionString = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(connectionString)) { Console.WriteLine("Skipped.\n"); return; }
            }

            try { _ = new System.Data.Common.DbConnectionStringBuilder { ConnectionString = connectionString }; }
            catch (ArgumentException)
            {
                Console.WriteLine("That is not a valid connection string (expected key=value pairs separated by semicolons). Skipped.\n");
                return;
            }

            Console.WriteLine("1. (approved) Create the tables. EnsureSchemaAsync creates the AgentShield tables if they do not exist. Run it once at startup.");
            // API: SqlServerActionLifecycleStore, SqlServerActionLifecycleStore.EnsureSchemaAsync
            // The store creates the AgentShield tables in the test database.
            // It is approved because the tables are created only when they do not exist.

            var store1 = new SqlServerActionLifecycleStore(connectionString);

            await store1.EnsureSchemaAsync(CancellationToken.None);
            Console.WriteLine("   Tables are ready.");
            Console.WriteLine();

            Console.WriteLine("2. (approved) A refund of 20 is stored in the database. The same code as the in-memory demos. Only the store changed.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 and the record is written to SQL Server.
            // It is approved because 20 is not over 100, so the refund runs.

            var options2 = new AgentShieldOptions();
            options2.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options2.ApproverGroup = "Managers";
            options2.PayloadProtection = new EncryptingProtector();
            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice2 = Caller.CreateForTenant("demo-" + Guid.NewGuid().ToString("N")[..8], "alice");

            var result2 = await shield2.RunAsync(alice2, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":20}", "sql-server-refund-2");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ApprovalId: " + result2.ApprovalId);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A refund of 600 waits, the application restarts, and a manager approves. The restart is pretended with a brand new store and shield, as on another server.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, ApproveAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 600, and Maria approves it through a new store and shield.
            // It is approved because the waiting record is in the database and Maria is a manager.

            var protector3 = new EncryptingProtector();
            var options3 = new AgentShieldOptions();
            options3.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options3.ApproverGroup = "Managers";
            options3.PayloadProtection = protector3;
            var shield3 = new AgentShield(options3);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            string tenant3 = "demo-" + Guid.NewGuid().ToString("N")[..8];
            var alice3 = Caller.CreateForTenant(tenant3, "alice");
            var manager3 = Caller.CreateForTenant(tenant3, "maria", "Managers");
            var pending3 = await shield3.RunAsync(alice3, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":600}", "sql-server-refund-3");
            var restartedOptions3 = new AgentShieldOptions();
            restartedOptions3.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            restartedOptions3.ApproverGroup = "Managers";
            restartedOptions3.PayloadProtection = protector3;
            var restartedShield3 = new AgentShield(restartedOptions3);
            restartedShield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var approved3 = await restartedShield3.ApproveAsync(manager3, pending3.ApprovalId!);
            Console.WriteLine("   Status: " + approved3.Status);
            Console.WriteLine("   ActionId: " + approved3.ActionId);
            Console.WriteLine("   ApprovalId: " + approved3.ApprovalId);
            Console.WriteLine("   Output: " + approved3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Recovery runs against the same tables. The same recovery pass as in the in-memory demo.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RecoverAbandonedAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync
            // Recovery looks for refunds left unfinished in the same tables.
            // It is approved because recovery never makes an action executable again.

            var options4 = new AgentShieldOptions();
            options4.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options4.ApproverGroup = "Managers";
            options4.PayloadProtection = new EncryptingProtector();
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var report4 = await shield4.RecoverAbandonedAsync(10, null, CancellationToken.None);
            Console.WriteLine("   Report: " + report4);
            Console.WriteLine();

            Console.WriteLine("5. (approved) A retry of a refund of 20 returns the stored result from the database record.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice sends the same refund of 20 twice with the same key.
            // It is approved because the record replays the first result and the refund runs once.

            var options5 = new AgentShieldOptions();
            options5.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options5.ApproverGroup = "Managers";
            options5.PayloadProtection = new EncryptingProtector();
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice5 = Caller.CreateForTenant("demo-" + Guid.NewGuid().ToString("N")[..8], "alice");
            await shield5.RunAsync(alice5, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}", "sql-server-refund-5");

            var retry5 = await shield5.RunAsync(alice5, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}", "sql-server-refund-5");
            Console.WriteLine("   Status: " + retry5.Status);
            Console.WriteLine("   ActionId: " + retry5.ActionId);
            Console.WriteLine("   ApprovalId: " + retry5.ApprovalId);
            Console.WriteLine("   Output: " + retry5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + retry5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + retry5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund of 700 waits in the database. Nothing runs yet. The encrypted values wait in the table.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 700, and the rule sends it to a manager.
            // It is blocked because nothing runs until a manager decides.

            var options6 = new AgentShieldOptions();
            options6.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options6.ApproverGroup = "Managers";
            options6.PayloadProtection = new EncryptingProtector();
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice6 = Caller.CreateForTenant("demo-" + Guid.NewGuid().ToString("N")[..8], "alice");

            var pending6 = await shield6.RunAsync(alice6, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":700}", "sql-server-refund-6");
            Console.WriteLine("   Status: " + pending6.Status);
            Console.WriteLine("   ActionId: " + pending6.ActionId);
            Console.WriteLine("   ApprovalId: " + pending6.ApprovalId);
            Console.WriteLine("   Output: " + pending6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + pending6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + pending6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) The same key with a different amount (99) does not match the stored record, so it is refused.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice reuses a key from a refund of 20 for a refund of 99.
            // It is blocked because the key is bound to the first values.

            var options7 = new AgentShieldOptions();
            options7.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options7.ApproverGroup = "Managers";
            options7.PayloadProtection = new EncryptingProtector();
            var shield7 = new AgentShield(options7);
            shield7.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice7 = Caller.CreateForTenant("demo-" + Guid.NewGuid().ToString("N")[..8], "alice");
            await shield7.RunAsync(alice7, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":20}", "sql-server-refund-7");

            var changed7 = await shield7.RunAsync(alice7, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":99}", "sql-server-refund-7");
            Console.WriteLine("   Status: " + changed7.Status);
            Console.WriteLine("   ActionId: " + changed7.ActionId);
            Console.WriteLine("   ApprovalId: " + changed7.ApprovalId);
            Console.WriteLine("   Output: " + changed7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + changed7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + changed7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Alice, who is outside the approver group, cannot approve a refund of 700. The approver group is checked against the stored request.");
            // API: AgentShieldOptions, SqlServerActionLifecycleStore, AgentShield, Rules, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, RunAsync, ApproveAsync, AgentShieldOptions.RequestStatus, AgentShieldOptions.ApproverGroup, AgentShieldOptions.PayloadProtection, ToolBuilder.If, Rules.NeedsApproval, Caller.CreateForTenant, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 700 and then tries to approve it herself.
            // It is blocked because only people in the Managers group may approve.

            var options8 = new AgentShieldOptions();
            options8.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            options8.ApproverGroup = "Managers";
            options8.PayloadProtection = new EncryptingProtector();
            var shield8 = new AgentShield(options8);
            shield8.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice8 = Caller.CreateForTenant("demo-" + Guid.NewGuid().ToString("N")[..8], "alice");
            var pending8 = await shield8.RunAsync(alice8, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":700}", "sql-server-refund-8");

            var notAllowed8 = await shield8.ApproveAsync(alice8, pending8.ApprovalId!);
            Console.WriteLine("   Status: " + notAllowed8.Status);
            Console.WriteLine("   ActionId: " + notAllowed8.ActionId);
            Console.WriteLine("   ApprovalId: " + notAllowed8.ApprovalId);
            Console.WriteLine("   Output: " + notAllowed8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + notAllowed8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + notAllowed8.SafeMessage);
            Console.WriteLine();
        }
    }
}
