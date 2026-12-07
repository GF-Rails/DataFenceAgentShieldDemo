// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;
using DataFence.AgentShield.SqlServer;

namespace Demo.Tests
{
    /// <summary>
    /// The same scenarios on SQL Server. Records are written to the database, so they survive a restart and are shared
    /// by every server.
    /// Connection: the AGENTSHIELD_DEMO_SQL environment variable, or typed at the prompt. No credentials are stored in
    /// this demo.
    /// Use a test database. EnsureSchemaAsync creates the AgentShield tables if they do not exist.
    /// </summary>
    // STEPS TO USE SQL SERVER STORAGE
    //   Step 1. Create SqlServerActionLifecycleStore with your connection string and call EnsureSchemaAsync once at startup.
    //   Step 2. Assign the store to options.RequestStatus instead of using TestMode.
    //   Step 3. Pending approvals and results now survive a restart and are shared by every server.
    public static class SqlServerDemo
    {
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

            var myCode = new YourRefundCode();
            var store = new SqlServerActionLifecycleStore(connectionString);
            var protector = new EncryptingProtector();

            var options = new AgentShieldOptions();
            options.RequestStatus = store;
            options.ApproverGroup = "Managers";
            options.PayloadProtection = protector;
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var ct = CancellationToken.None;
            string tenant = "demo-" + Guid.NewGuid().ToString("N")[..8];   // unique, so repeated runs never collide
            var alice = Caller.CreateForTenant(tenant, "alice");
            var manager = Caller.CreateForTenant(tenant, "maria", "Managers");   // sign-in says maria is in Managers

            Console.WriteLine("1. (approved) Create the tables. EnsureSchemaAsync creates the AgentShield tables if they do not exist. Run it once at startup.");
            await store.EnsureSchemaAsync(ct);
            Console.WriteLine("Tables are ready.\n");

            Console.WriteLine("2. (approved) A refund of 20 is stored in the database. The same code as the in-memory demos. Only the store changed.");
            var result2 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":20}", "sql-server-refund-2");
            Console.WriteLine("Refund of 20: " + result2.Status + " " + result2.SafeMessage + "\n");

            Console.WriteLine("3. (approved) A refund of 600 waits, the application restarts, and a manager approves. The last 6 lines pretend the restart with a brand new store and shield, as on another server.");
            var pending3 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":600}", "sql-server-refund-3");
            var restartedOptions3 = new AgentShieldOptions();
            restartedOptions3.RequestStatus = new SqlServerActionLifecycleStore(connectionString);
            restartedOptions3.ApproverGroup = "Managers";
            restartedOptions3.PayloadProtection = protector;
            var restartedShield3 = new AgentShield(restartedOptions3);
            restartedShield3.Allow<Refund>(myCode.IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var approved3 = await restartedShield3.ApproveAsync(manager, pending3.ApprovalId!);
            Console.WriteLine("Manager approves after the restart: " + approved3.Status + " " + approved3.SafeMessage + "\n");

            Console.WriteLine("4. (approved) Recovery runs against the same tables. The same recovery pass as in the in-memory demo.");
            Console.WriteLine("Result of the recovery pass: " + await shield.RecoverAbandonedAsync(10, null, ct) + "\n");

            Console.WriteLine("5. (blocked) A retry of a refund of 20 is stopped by the database record, even from a new connection.");
            await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}", "sql-server-refund-5");
            var retry5 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":20}", "sql-server-refund-5");
            Console.WriteLine("Retry with the same key: " + retry5.Status + " " + retry5.SafeMessage + "\n");

            Console.WriteLine("6. (blocked) A refund of 700 waits in the database. Nothing runs yet. The encrypted values wait in the table.");
            var pending6 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48216\",\"amount\":700}", "sql-server-refund-6");
            Console.WriteLine("Refund of 700: " + pending6.Status + " " + pending6.SafeMessage + "\n");

            Console.WriteLine("7. (blocked) The same key with a different amount (99) does not match the stored record, so it is refused.");
            await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":20}", "sql-server-refund-7");
            var changed7 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48217\",\"amount\":99}", "sql-server-refund-7");
            Console.WriteLine("Same key, amount 99: " + changed7.Status + " " + changed7.SafeMessage + "\n");

            Console.WriteLine("8. (blocked) Alice, who is outside the approver group, cannot approve a refund of 700. The approver group is checked against the stored request.");
            var pending8 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":700}", "sql-server-refund-8");
            var notAllowed8 = await shield.ApproveAsync(alice, pending8.ApprovalId!);
            Console.WriteLine("Alice tries to approve the refund of 700: " + notAllowed8.Status + " " + notAllowed8.SafeMessage + "\n");
        }
    }
}
