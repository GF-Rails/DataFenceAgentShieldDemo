// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;
using DataFence.AgentShield.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Demo.Tests
{
    /// <summary>AgentShield registered in a .NET dependency injection container, as an ASP.NET or worker app
    /// would.</summary>
    // STEPS TO USE DEPENDENCY INJECTION
    //   Step 1. Register your own services, your store and your authorization hooks.
    //   Step 2. Call AddAgentShield and, inside it, set the settings and register your tools.
    //   Step 3. Optionally add the recovery job with AddAgentShieldRecovery.
    //   Step 4. Ask for AgentShield wherever you handle AI requests.
    public static class DependencyInjectionDemo
    {
        public static void StartDemo()
        {
            string toolNameFromAI = "IssueRefund";
            string valuesFromAI = "{\"orderId\":\"ORD-48213\",\"amount\":30}";

            Console.WriteLine("1. (approved) Register your services and AgentShield");
            Console.WriteLine("Your application registers its own store, approver group and refund service. Tools are never discovered automatically, so only tools you register can run.");
            var services = new ServiceCollection();
            services.AddSingleton<YourRefundCode>();
            services.AddSingleton<IActionLifecycleStore, InMemoryActionLifecycleStore>();
            services.AddAgentShield(
                (provider, options) =>
                {
                    options.RequestStatus = provider.GetRequiredService<IActionLifecycleStore>();
                    options.PayloadProtection = new EncryptingProtector();   // waiting requests are stored locked
                    options.ApproverGroup = "Managers";   // only people in the Managers group may approve
                },
                (provider, shield) =>
                {
                    var refundService = provider.GetRequiredService<YourRefundCode>();
                    var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
                    refundTool.If("Amount > 100", Rules.NeedsApproval, "RefundOverLimit");
                });
            Console.WriteLine("Registered.\n");

            Console.WriteLine("2. (approved) Register the background recovery service");
            Console.WriteLine("One line adds a hosted service that runs a recovery pass on a schedule. This demo only shows that it is registered, because it is meant for a hosted application.");
            services.AddAgentShieldRecovery(TimeSpan.FromMinutes(1));
            using var provider = services.BuildServiceProvider();
            Console.WriteLine($"Hosted services registered: {provider.GetServices<IHostedService>().Count()}\n");

            Console.WriteLine("3. (approved) Ask for AgentShield and run a request");
            var shield = provider.GetRequiredService<AgentShield>();
            var alice = Caller.Create("alice");
            Console.WriteLine("Anywhere in your application, ask for AgentShield and call Run (or RunAsync).");
            var result = shield.Run(alice, toolNameFromAI, valuesFromAI, "dependency-injection-refund");
            Console.WriteLine("Refund of 30" + ": " + result.Status + " " + result.SafeMessage + "\n");

            Console.WriteLine("4. (approved) A manager approves a waiting refund");
            var bigRefund = shield.Run(alice, toolNameFromAI, "{\"orderId\":\"ORD-48214\",\"amount\":600}", "dependency-injection-big-refund");
            Console.WriteLine("The store you registered keeps the waiting request, so the approval works anywhere in the application.");
            var maria = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers
            result = shield.Approve(maria, bigRefund);
            Console.WriteLine("Maria approves the refund of 600" + ": " + result.Status + " " + result.SafeMessage + "\n");

            Console.WriteLine("5. (blocked) A tool that was never registered cannot run");
            string unregisteredToolFromAI = "SendEmail";
            Console.WriteLine("SendEmail was not registered, so the request is refused.");
            result = shield.Run(alice, unregisteredToolFromAI, valuesFromAI, "dependency-injection-unregistered-tool");
            Console.WriteLine("Tool SendEmail" + ": " + result.Status + " " + result.SafeMessage + "\n");

            Console.WriteLine("6. (blocked) A big refund waits for approval");
            var secondBigRefund = shield.Run(alice, toolNameFromAI, "{\"orderId\":\"ORD-48215\",\"amount\":700}", "dependency-injection-second-big-refund");
            Console.WriteLine("The rule registered in AddAgentShield sends a refund over 100 to a manager. Nothing runs yet.");
            Console.WriteLine("Refund of 700" + ": " + secondBigRefund.Status + " " + secondBigRefund.SafeMessage + "\n");

            Console.WriteLine("7. (blocked) Someone outside the approver group cannot approve");
            Console.WriteLine("The approver group you set in AddAgentShield is enforced.");
            result = shield.Approve(alice, secondBigRefund);
            Console.WriteLine("Alice tries to approve the refund of 700" + ": " + result.Status + " " + result.SafeMessage + "\n");

            Console.WriteLine("8. (blocked) Text that is not JSON");
            string notJsonFromAI = "refund everything please";
            Console.WriteLine("If the AI sends something that cannot be read as values for this tool, the request fails safely.");
            result = shield.Run(alice, toolNameFromAI, notJsonFromAI, "dependency-injection-not-json");
            Console.WriteLine("Not JSON" + ": " + result.Status + " " + result.SafeMessage + "\n");
        }
    }
}
