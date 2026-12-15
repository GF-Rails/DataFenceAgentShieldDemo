// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class RecoveryDemo
    {
        // This demo shows recovery of refunds left unfinished when the program died.
        // Approved examples come first: nothing unfinished, a normal refund, and an expired lease.
        // Blocked examples come after: a waiting refund, a lease still running, and a repeated key.
        public static async Task StartDemo()
        {
            Console.WriteLine("1. (approved) Run recovery on a schedule, for example every minute. It looks for refunds left unfinished because the program died. Nothing is unfinished here.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, Allow, RecoverAbandonedAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval
            // Recovery is run with a batch size of 10, and nothing is unfinished.
            // It is approved because there is nothing unfinished, so the report shows no work.

            var clock1 = new DemoClock();
            var store1 = new InMemoryActionLifecycleStore(clock1);
            var options1 = new AgentShieldOptions { Clock = clock1, RequestStatus = store1 };
            var shield1 = new AgentShield(options1);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var report1 = await shield1.RecoverAbandonedAsync(10, null, CancellationToken.None);
            Console.WriteLine("   Report: " + report1);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A normal refund of 20 finishes by itself. Recovery has nothing to do with it.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, Caller, Allow, RunAsync, RecoverAbandonedAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20, and recovery runs after it finished.
            // It is approved because 20 is not over 100, and recovery finds nothing to do.

            var clock2 = new DemoClock();
            var store2 = new InMemoryActionLifecycleStore(clock2);
            var options2 = new AgentShieldOptions { Clock = clock2, RequestStatus = store2 };
            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice2 = Caller.Create("alice");

            var normal2 = await shield2.RunAsync(alice2, "IssueRefund", "{\"orderId\":\"ORD-48214\",\"amount\":20}", "normal-request-2");
            var report2 = await shield2.RecoverAbandonedAsync(10, null, CancellationToken.None);
            Console.WriteLine("   Status: " + normal2.Status);
            Console.WriteLine("   ActionId: " + normal2.ActionId);
            Console.WriteLine("   ApprovalId: " + normal2.ApprovalId);
            Console.WriteLine("   Output: " + normal2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + normal2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + normal2.SafeMessage);
            Console.WriteLine("   Report: " + report2);
            Console.WriteLine();

            Console.WriteLine("3. (approved) The program died in the middle of a refund of 50 (the claim and clock lines pretend that). Five minutes later, recovery runs and marks it OutcomeUnknown. It is never sent again.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, RequestBinding, ArgumentFingerprint, RequestIdentity, StoreResult, ActionRecord, Allow, RecoverAbandonedAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval, RequestBinding.Create, ArgumentFingerprint.Compute, RequestIdentity.Create, InMemoryActionLifecycleStore.RegisterAsync, InMemoryActionLifecycleStore.ClaimExecutionAsync, InMemoryActionLifecycleStore.GetAsync, StoreResult.Record, ActionRecord.ActionId, ActionRecord.Revision, ActionRecord.State
            // A refund of 50 is claimed, then five minutes pass and recovery runs.
            // It is approved because the lease expired, so the request is marked OutcomeUnknown.

            var ct3 = CancellationToken.None;
            var clock3 = new DemoClock();
            var store3 = new InMemoryActionLifecycleStore(clock3);
            var options3 = new AgentShieldOptions { Clock = clock3, RequestStatus = store3 };
            var shield3 = new AgentShield(options3);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var binding3 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48213", 50m)))!;
            var request3 = (await store3.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-3")!, binding3, ct3)).Record!;
            await store3.ClaimExecutionAsync("default", request3.ActionId, request3.Revision, binding3, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct3);
            clock3.Advance(TimeSpan.FromMinutes(5));

            var report3 = await shield3.RecoverAbandonedAsync(10, null, ct3);
            var state3 = (await store3.GetAsync("default", request3.ActionId, ct3)).Record!.State;
            Console.WriteLine("   ActionId: " + request3.ActionId);
            Console.WriteLine("   Report: " + report3);
            Console.WriteLine("   State: " + state3);
            Console.WriteLine();

            Console.WriteLine("4. (blocked) A refund of 500 waits for a manager. It never started, so recovery leaves it alone.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, Caller, Allow, RunAsync, RecoverAbandonedAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 500, which waits for a manager, and recovery runs.
            // It is blocked because it is waiting and never started, so recovery skips it.

            var clock4 = new DemoClock();
            var store4 = new InMemoryActionLifecycleStore(clock4);
            var options4 = new AgentShieldOptions { Clock = clock4, RequestStatus = store4 };
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice4 = Caller.Create("alice");

            var waiting4 = await shield4.RunAsync(alice4, "IssueRefund", "{\"orderId\":\"ORD-48215\",\"amount\":500}", "waiting-request-4");
            var report4 = await shield4.RecoverAbandonedAsync(10, null, CancellationToken.None);
            Console.WriteLine("   Status: " + waiting4.Status);
            Console.WriteLine("   ActionId: " + waiting4.ActionId);
            Console.WriteLine("   ApprovalId: " + waiting4.ApprovalId);
            Console.WriteLine("   Output: " + waiting4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + waiting4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + waiting4.SafeMessage);
            Console.WriteLine("   Report: " + report4);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) The program died in the middle of a refund of 50 (the claim and clock lines pretend that). Recovery runs only 30 seconds later. The refund may still be running, so recovery leaves it alone.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, RequestBinding, ArgumentFingerprint, RequestIdentity, StoreResult, ActionRecord, Allow, RecoverAbandonedAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval, RequestBinding.Create, ArgumentFingerprint.Compute, RequestIdentity.Create, InMemoryActionLifecycleStore.RegisterAsync, InMemoryActionLifecycleStore.ClaimExecutionAsync, InMemoryActionLifecycleStore.GetAsync, StoreResult.Record, ActionRecord.ActionId, ActionRecord.Revision, ActionRecord.State
            // A refund of 50 is claimed, then 30 seconds pass and recovery runs.
            // It is blocked because the lease has not expired, so the refund may still be running.

            var ct5 = CancellationToken.None;
            var clock5 = new DemoClock();
            var store5 = new InMemoryActionLifecycleStore(clock5);
            var options5 = new AgentShieldOptions { Clock = clock5, RequestStatus = store5 };
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var binding5 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48216", 50m)))!;
            var request5 = (await store5.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-5")!, binding5, ct5)).Record!;
            await store5.ClaimExecutionAsync("default", request5.ActionId, request5.Revision, binding5, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct5);
            clock5.Advance(TimeSpan.FromSeconds(30));

            var report5 = await shield5.RecoverAbandonedAsync(10, null, ct5);
            var state5 = (await store5.GetAsync("default", request5.ActionId, ct5)).Record!.State;
            Console.WriteLine("   ActionId: " + request5.ActionId);
            Console.WriteLine("   Report: " + report5);
            Console.WriteLine("   State: " + state5);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) The program died in the middle of a refund of 50 (the claim and clock lines pretend that). After recovery the same refund arrives again with the same key. It is not sent a second time.");
            // API: InMemoryActionLifecycleStore, AgentShieldOptions, AgentShield, Rules, Caller, RequestBinding, ArgumentFingerprint, RequestIdentity, StoreResult, ActionRecord, Allow, RecoverAbandonedAsync, RunAsync, AgentShieldOptions.Clock, AgentShieldOptions.RequestStatus, ToolBuilder.If, Rules.NeedsApproval, Caller.Create, RequestBinding.Create, ArgumentFingerprint.Compute, RequestIdentity.Create, InMemoryActionLifecycleStore.RegisterAsync, InMemoryActionLifecycleStore.ClaimExecutionAsync, StoreResult.Record, ActionRecord.ActionId, ActionRecord.Revision, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The same key arrives again after recovery marked the request OutcomeUnknown.
            // It is blocked because a repeated key never starts a second refund.

            var ct6 = CancellationToken.None;
            var clock6 = new DemoClock();
            var store6 = new InMemoryActionLifecycleStore(clock6);
            var options6 = new AgentShieldOptions { Clock = clock6, RequestStatus = store6 };
            var shield6 = new AgentShield(options6);
            shield6.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var alice6 = Caller.Create("alice");
            var binding6 = RequestBinding.Create("IssueRefund", 1, ArgumentFingerprint.Compute(new Refund("ORD-48218", 50m)))!;
            var request6 = (await store6.RegisterAsync(RequestIdentity.Create("default", "alice", "crashed-request-6")!, binding6, ct6)).Record!;
            await store6.ClaimExecutionAsync("default", request6.ActionId, request6.Revision, binding6, Guid.NewGuid(), TimeSpan.FromMinutes(1), ct6);
            clock6.Advance(TimeSpan.FromMinutes(5));
            await shield6.RecoverAbandonedAsync(10, null, ct6);

            var retry6 = await shield6.RunAsync(alice6, "IssueRefund", "{\"orderId\":\"ORD-48218\",\"amount\":50}", "crashed-request-6");
            Console.WriteLine("   Status: " + retry6.Status);
            Console.WriteLine("   ActionId: " + retry6.ActionId);
            Console.WriteLine("   ApprovalId: " + retry6.ApprovalId);
            Console.WriteLine("   Output: " + retry6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + retry6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + retry6.SafeMessage);
            Console.WriteLine();
        }
    }
}
