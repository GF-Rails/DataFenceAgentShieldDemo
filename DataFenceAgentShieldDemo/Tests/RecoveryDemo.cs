// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class RecoveryDemo
    {
        public static async Task StartDemo()
        {
            var myCode = new YourRefundCode();
            var clock = new DemoClock();
            var store = new InMemoryActionLifecycleStore(clock);

            var options = new AgentShieldOptions { TestMode = true, Clock = clock, RequestStatus = store };
            var shield = new AgentShield(options);
            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var alice = Caller.Create("alice");
            var ct = CancellationToken.None;

            Console.WriteLine("1. (approved) Run recovery on a schedule, for example every minute. It looks for refunds left unfinished because the program died. Nothing is unfinished here.");
            var report1 = await shield.RecoverAbandonedAsync(10, null, ct);
            Console.WriteLine(report1 + "\n");

            Console.WriteLine("2. (approved) A normal refund of 20 finishes by itself. Recovery has nothing to do with it.");
            var normal2 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":20}", "normal-request-2");
            var report2 = await shield.RecoverAbandonedAsync(10, null, ct);
            Console.WriteLine("Result: " + normal2.Status);
            Console.WriteLine(report2 + "\n");

            Console.WriteLine("3. (approved) The program died in the middle of a refund of 50 (the first 3 lines pretend that). Five minutes later, recovery runs and marks it OutcomeUnknown. It is never sent again.");
            var binding3 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48213", 50m)))!;
            var request3 = (await store.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-3")!, binding3, ct)).Record!;
            await store.ClaimExecutionAsync("default", request3.ActionId, request3.Revision, binding3, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct);
            clock.Advance(TimeSpan.FromMinutes(5));
            var report3 = await shield.RecoverAbandonedAsync(10, null, ct);
            var state3 = (await store.GetAsync("default", request3.ActionId, ct)).Record!.State;
            Console.WriteLine(report3);
            Console.WriteLine("State: " + state3 + "\n");

            Console.WriteLine("4. (blocked) A refund of 500 waits for a manager. It never started, so recovery leaves it alone.");
            var waiting4 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":500}", "waiting-request-4");
            var report4 = await shield.RecoverAbandonedAsync(10, null, ct);
            Console.WriteLine("Result: " + waiting4.Status);
            Console.WriteLine(report4 + "\n");

            Console.WriteLine("5. (blocked) The program died in the middle of a refund of 50 (the first 3 lines pretend that). Recovery runs only 30 seconds later. The refund may still be running, so recovery leaves it alone.");
            var binding5 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48216", 50m)))!;
            var request5 = (await store.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-5")!, binding5, ct)).Record!;
            await store.ClaimExecutionAsync("default", request5.ActionId, request5.Revision, binding5, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct);
            clock.Advance(TimeSpan.FromSeconds(30));
            var report5 = await shield.RecoverAbandonedAsync(10, null, ct);
            var state5 = (await store.GetAsync("default", request5.ActionId, ct)).Record!.State;
            Console.WriteLine(report5);
            Console.WriteLine("State: " + state5 + "\n");

            Console.WriteLine("6. (blocked) The program died in the middle of a refund of 50 (the first 3 lines pretend that). After recovery the same refund arrives again with the same key. It is not sent a second time.");
            var binding6 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48218", 50m)))!;
            var request6 = (await store.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-6")!, binding6, ct)).Record!;
            await store.ClaimExecutionAsync("default", request6.ActionId, request6.Revision, binding6, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct);
            clock.Advance(TimeSpan.FromMinutes(5));
            await shield.RecoverAbandonedAsync(10, null, ct);
            var retry6 = await shield.RunAsync(alice, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":50}", "crashed-request-6");
            Console.WriteLine("Result: " + retry6.Status + " " + retry6.SafeMessage + "\n");
        }
    }
}
