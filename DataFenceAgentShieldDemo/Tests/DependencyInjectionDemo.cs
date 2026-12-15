// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;
using DataFence.AgentShield.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Demo.Tests
{
    public static class DependencyInjectionDemo
    {
        // This demo shows AgentShield registered in a .NET dependency injection container.
        // Approved examples come first: registration, the recovery service, a run and an approval.
        // Blocked examples come after: an unregistered tool, a waiting refund, a non-approver, bad JSON
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Register your services and AgentShield. Tools are never discovered automatically.");
            // API: InMemoryActionLifecycleStore, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync
            // The application registers its own store, approver group, protector and refund tool.
            // It is approved because only tools you register can run.

            var services1 = new ServiceCollection();
            services1.AddSingleton<YourRefundCode>();
            services1.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();

            services1.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            Console.WriteLine("   Registered: " + services1.Count + " services");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Register the background recovery service. It is meant for a hosted application.");
            // API: InMemoryActionLifecycleStore, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldServiceCollectionExtensions.AddAgentShieldRecovery, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync
            // One line adds a hosted service that runs a recovery pass on a schedule.
            // It is approved because the hosted service is registered, which the count shows.

            var services2 = new ServiceCollection();
            services2.AddSingleton<YourRefundCode>();
            services2.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services2.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });

            services2.AddAgentShieldRecovery(TimeSpan.FromMinutes(1));
            using var provider2 = services2.BuildServiceProvider();
            Console.WriteLine("   Hosted services registered: " + provider2.GetServices<IHostedService>().Count());
            Console.WriteLine();

            Console.WriteLine("3. (approved) Ask for AgentShield and run a request for a refund of 30.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 30 through the AgentShield the container created.
            // It is approved because 30 is not over 100, so the refund runs.

            var services3 = new ServiceCollection();
            services3.AddSingleton<YourRefundCode>();
            services3.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services3.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider3 = services3.BuildServiceProvider();
            var shield3 = provider3.GetRequiredService<AgentShield>();
            var alice3 = Caller.Create("alice");

            var result3 = shield3.Run(alice3, "IssueRefund", "{\"orderId\":\"ORD-48213\",\"amount\":30}", "dependency-injection-refund");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ActionId: " + result3.ActionId);
            Console.WriteLine("   ApprovalId: " + result3.ApprovalId);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A manager approves a waiting refund of 600.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Approve, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 600, which waits, and Maria in Managers approves it.
            // It is approved because the registered store keeps the request and Maria is a manager.

            var services4 = new ServiceCollection();
            services4.AddSingleton<YourRefundCode>();
            services4.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services4.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider4 = services4.BuildServiceProvider();
            var shield4 = provider4.GetRequiredService<AgentShield>();
            var alice4 = Caller.Create("alice");
            var maria = Caller.Create("maria", "Managers");
            var bigRefund = shield4.Run(alice4, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":600}", "dependency-injection-big-refund");

            var result4 = shield4.Approve(maria, bigRefund);
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ApprovalId: " + result4.ApprovalId);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) A tool that was never registered cannot run.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for SendEmail, which was not registered.
            // It is blocked because only registered tools can run.

            var services5 = new ServiceCollection();
            services5.AddSingleton<YourRefundCode>();
            services5.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services5.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider5 = services5.BuildServiceProvider();
            var shield5 = provider5.GetRequiredService<AgentShield>();
            var alice5 = Caller.Create("alice");
            string unregisteredToolFromAI = "SendEmail";

            var result5 = shield5.Run(alice5, unregisteredToolFromAI, "{\"orderId\":\"ORD-48213\",\"amount\":30}", "dependency-injection-unregistered-tool");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ApprovalId: " + result5.ApprovalId);
            Console.WriteLine("   Output: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A big refund waits for approval.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 700, and the rule from AddAgentShield sends it to a manager.
            // It is blocked because nothing runs until a manager decides.

            var services6 = new ServiceCollection();
            services6.AddSingleton<YourRefundCode>();
            services6.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services6.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider6 = services6.BuildServiceProvider();
            var shield6 = provider6.GetRequiredService<AgentShield>();
            var alice6 = Caller.Create("alice");

            var secondBigRefund = shield6.Run(alice6, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":700}", "dependency-injection-second-big-refund");
            Console.WriteLine("   Status: " + secondBigRefund.Status);
            Console.WriteLine("   ActionId: " + secondBigRefund.ActionId);
            Console.WriteLine("   ApprovalId: " + secondBigRefund.ApprovalId);
            Console.WriteLine("   Output: " + secondBigRefund.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + secondBigRefund.ErrorCode);
            Console.WriteLine("   SafeMessage: " + secondBigRefund.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Someone outside the approver group cannot approve.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Approve, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice tries to approve the refund of 700.
            // It is blocked because the approver group set in AddAgentShield is enforced.

            var services7 = new ServiceCollection();
            services7.AddSingleton<YourRefundCode>();
            services7.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services7.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider7 = services7.BuildServiceProvider();
            var shield7 = provider7.GetRequiredService<AgentShield>();
            var alice7 = Caller.Create("alice");
            var waiting7 = shield7.Run(alice7, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":700}", "dependency-injection-waiting-refund");

            var result7 = shield7.Approve(alice7, waiting7);
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ActionId: " + result7.ActionId);
            Console.WriteLine("   ApprovalId: " + result7.ApprovalId);
            Console.WriteLine("   Output: " + result7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Text that is not JSON.");
            // API: InMemoryActionLifecycleStore, Rules, AgentShield, Caller, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, AgentShieldServiceCollectionExtensions.AddAgentShield, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI sends text that cannot be read as values for the tool.
            // It is blocked because the values are not valid JSON, so the request fails safely.

            var services8 = new ServiceCollection();
            services8.AddSingleton<YourRefundCode>();
            services8.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services8.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();
                    options.ApproverGroup = "Managers";
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            using var provider8 = services8.BuildServiceProvider();
            var shield8 = provider8.GetRequiredService<AgentShield>();
            var alice8 = Caller.Create("alice");
            string notJsonFromAI = "refund everything please";

            var result8 = shield8.Run(alice8, "IssueRefund", notJsonFromAI, "dependency-injection-not-json");
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ActionId: " + result8.ActionId);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine("   Output: " + result8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();
        }
    }
}
