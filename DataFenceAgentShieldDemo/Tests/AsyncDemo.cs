// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class AsyncDemo
    {
        // WHEN TO USE THIS: in a web server that handles many requests at the same time.
        // RunAsync does exactly the same as Run. The only difference is that the thread
        // is free to serve other requests while AgentShield waits (for example for a database).
        //   Run      -> simplest. Use it in console apps, scripts and tests.
        //   RunAsync -> use it in web servers. Put "await" in front of it.
        //   Approve / Reject / ListPending have the same pair: ApproveAsync, RejectAsync and ListPendingAsync.
        public static async Task StartDemo()
        {
            // TestMode lets you try the rules before building the infrastructure. Do not use TestMode in production.
            var myCode = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            options.ApproverGroup = "Managers";   // only people in the Managers group may approve
            var shield = new AgentShield(options);
            var user = Caller.Create("user-1001");
            var manager = Caller.Create("maria", "Managers");   // sign-in says maria is in Managers

            var tool = shield.Allow<Refund>(myCode.IssueRefund);
            tool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            // What the AI sent. This is text from the AI, not something you wrote.
            var aiTool = "IssueRefund";

            Console.WriteLine("1. (approved) The AI asks for a refund of 25 (using await shield.RunAsync).");
            var aiSmallValues = "{\"orderId\":\"ORD-48213\",\"amount\":25}";
            var small = await shield.RunAsync(user, aiTool, aiSmallValues);
            Console.WriteLine("Result: " + small.Status + "\n");

            Console.WriteLine("2. (approved) The AI asks for a refund of 100 (using await shield.RunAsync). Exactly 100 is not over 100.");
            var aiExactValues = "{\"orderId\":\"ORD-48214\",\"amount\":100}";
            var exact = await shield.RunAsync(user, aiTool, aiExactValues);
            Console.WriteLine("Result: " + exact.Status + "\n");

            Console.WriteLine("3. (approved) Maria opens her list of waiting requests (using await shield.ListPendingAsync).");
            await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48217\",\"amount\":3000}");   // a big refund waits for a manager
            var waitingList = await shield.ListPendingAsync(manager);
            Console.WriteLine("Waiting requests: " + waitingList.Count + "\n");

            Console.WriteLine("4. (approved) A refund of 5000 waits. Maria approves it (using await shield.ApproveAsync).");
            var waiting4 = await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48215\",\"amount\":5000}");
            var approved = await shield.ApproveAsync(manager, waiting4.ApprovalId!);
            Console.WriteLine("Result: " + approved.Status + "\n");

            Console.WriteLine("5. (blocked) The AI asks for a refund of 5000, and then of 7000 (using await shield.RunAsync).");
            var big = await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48218\",\"amount\":5000}");
            var second = await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48219\",\"amount\":7000}");
            Console.WriteLine("Result: " + big.Status + " (no money was sent)");
            Console.WriteLine("Result: " + second.Status + " (no money was sent)\n");

            Console.WriteLine("6. (blocked) A refund of 7000 waits. Alice tries to approve it (using await shield.ApproveAsync).");
            var waiting6 = await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48220\",\"amount\":7000}");
            var alice = Caller.Create("alice");
            var notAllowed = await shield.ApproveAsync(alice, waiting6.ApprovalId!);
            Console.WriteLine("Result: " + notAllowed.Status + " " + notAllowed.SafeMessage + "\n");

            Console.WriteLine("7. (blocked) A refund of 7000 waits. Maria rejects it (using await shield.RejectAsync).");
            var waiting7 = await shield.RunAsync(user, aiTool, "{\"orderId\":\"ORD-48221\",\"amount\":7000}");
            var rejected = await shield.RejectAsync(manager, waiting7.ApprovalId!);
            Console.WriteLine("Result: " + rejected.Status + " (no money was sent)\n");

            Console.WriteLine("8. (blocked) The AI asks for a tool that was never registered (DeleteEverything).");
            var unknown = await shield.RunAsync(user, "DeleteEverything", "{}");
            Console.WriteLine("Result: " + unknown.Status + " (" + unknown.SafeMessage + ")\n");
        }
    }
}
