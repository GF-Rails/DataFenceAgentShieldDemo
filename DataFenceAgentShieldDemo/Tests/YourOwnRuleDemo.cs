// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    // YOUR CODE: stands in for your real database. It returns the owner of an order, or null when the order is not found.
    public class YourOrderDatabase
    {
        public string? GetOrderOwner(string orderId)
        {
            if (orderId == "order-2001") return "alice";
            if (orderId == "order-2002") return "bob";
            if (orderId == "order-2003") return "alice";
            return null;
        }

        public bool IsOnHold(string orderId)
        {
            return orderId == "order-2003";
        }

        // YOUR RULE: a normal method. AgentShield calls it with the user and the refund the AI asked for.
        // Read as: "if the owner of the order is this user it passes, unless the order is on hold, then a person must
        // approve it, otherwise deny it with this reason".
        public RuleOutcome CheckOrderOwner(Caller user, Refund refund)
        {
            string? owner = GetOrderOwner(refund.OrderId);
            if (owner != user.CallerId)
            {
                return Rules.Deny("This order does not belong to you.");
            }
            if (IsOnHold(refund.OrderId))
            {
                return Rules.NeedsApproval("This order is on hold.");
            }
            return Rules.Pass;
        }
    }

    /// <summary>Shows a rule of your own from start to finish, using facts from your own data.</summary>
    // STEPS TO WRITE A RULE FROM SCRATCH
    //   Step 1. Decide the business rule in plain words: "a user may only refund orders that belong to them".
    //   Step 2. Write it as a normal method that takes the user and the refund. It can look at your own data (here,
    //   the order owner from your database).
    //   Step 3. Answer Pass, NeedsApproval() or Deny(). When the rule lacks the facts it needs, answer Deny() so it
    //   fails safe.
    //   Step 4. Give the method to AgentShield with one Rule line. AgentShield runs your rule with the others, in the
    //   order written.
    public static class YourOwnRuleDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try a rule before building the infrastructure. Do not use TestMode in production.
            var myDatabase = new YourOrderDatabase();
            var refundService = new YourRefundCode();
            var options = new AgentShieldOptions();
            options.TestMode = true;
            var shield = new AgentShield(options);
            var refundTool = shield.Allow<Refund>(refundService.IssueRefund);
            refundTool.Rule("OwnOrderOnly", myDatabase.CheckOrderOwner);

            var alice = Caller.Create("alice");
            var bob = Caller.Create("bob");

            Console.WriteLine("1. (approved) Refund of the user's own order. The rule looks up the owner of order-2001. It is alice, and alice is the user, so your refund method runs.");
            var result1 = shield.Run(alice, "IssueRefund", "{\"orderId\":\"order-2001\",\"amount\":20}");
            Console.WriteLine("Alice refunds order-2001: " + result1.Status + " " + result1.SafeMessage + "\n");

            Console.WriteLine("2. (approved) Another user refunds their own order. order-2002 belongs to bob. The same rule works for every user, so your refund method runs for bob.");
            var result2 = shield.Run(bob, "IssueRefund", "{\"orderId\":\"order-2002\",\"amount\":20}");
            Console.WriteLine("Bob refunds order-2002: " + result2.Status + " " + result2.SafeMessage + "\n");

            Console.WriteLine("3. (approved) The rule only cares about the owner. Your rule says nothing about the amount, so a large refund of the user's own order passes this rule.");
            var result3 = shield.Run(alice, "IssueRefund", "{\"orderId\":\"order-2001\",\"amount\":5000}");
            Console.WriteLine("Alice refunds order-2001 for 5000: " + result3.Status + " " + result3.SafeMessage + "\n");

            Console.WriteLine("4. (blocked) Refund of someone else's order. order-2002 belongs to bob. The rule denies the request, so your refund method does not run.");
            var result4 = shield.Run(alice, "IssueRefund", "{\"orderId\":\"order-2002\",\"amount\":20}");
            Console.WriteLine("Alice refunds order-2002: " + result4.Status + " " + result4.SafeMessage + "\n");

            Console.WriteLine("5. (blocked) Refund of an order nobody owns. An unknown order has no owner, so the rule denies it. A good rule fails safe when it lacks the facts.");
            var result5 = shield.Run(alice, "IssueRefund", "{\"orderId\":\"order-9999\",\"amount\":20}");
            Console.WriteLine("Alice refunds order-9999: " + result5.Status + " " + result5.SafeMessage + "\n");

            Console.WriteLine("6. (blocked) Refund of an order that is on hold. order-2003 is alice's, but it is on hold. The rule answers NeedsApproval(), so a person must decide first.");
            var result6 = shield.Run(alice, "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}");
            Console.WriteLine("Alice refunds order-2003: " + result6.Status + " " + result6.SafeMessage + "\n");

            Console.WriteLine("7. (approved) TestMode off. Alice's order-2003 is on hold, so the rule answers NeedsApproval(). Waiting requests need a store, a protector and an approver group. Maria is a manager and approves, so your refund method runs.");
            var options7 = new AgentShieldOptions();
            options7.RequestStatus = new InMemoryActionLifecycleStore();
            options7.PayloadProtection = new EncryptingProtector();
            options7.ApproverGroup = "Managers";
            var shield7 = new AgentShield(options7);
            var tool7 = shield7.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool7.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);
            var waiting7 = shield7.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}", "own-rule-refund-7");
            var approved7 = shield7.Approve(Caller.Create("maria", "Managers"), waiting7);
            Console.WriteLine("Request: " + waiting7.Status + ", after Maria approves: " + approved7.Status + "\n");

            Console.WriteLine("8. (blocked) TestMode off. The same held order, but Maria rejects it, so your refund method never runs.");
            var options8 = new AgentShieldOptions();
            options8.RequestStatus = new InMemoryActionLifecycleStore();
            options8.PayloadProtection = new EncryptingProtector();
            options8.ApproverGroup = "Managers";
            var shield8 = new AgentShield(options8);
            var tool8 = shield8.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool8.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);
            var waiting8 = shield8.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}", "own-rule-refund-8");
            var rejected8 = shield8.Reject(Caller.Create("maria", "Managers"), waiting8);
            Console.WriteLine("Request: " + waiting8.Status + ", after Maria rejects: " + rejected8.Status + " (no refund was issued)\n");

            Console.WriteLine("9. (blocked) TestMode off. Two rules together: your OwnOrderOnly rule runs first, then Amount > 100 needs approval. Alice's own order passes the first rule, but 5000 waits for a manager.");
            var options9 = new AgentShieldOptions();
            options9.RequestStatus = new InMemoryActionLifecycleStore();
            options9.PayloadProtection = new EncryptingProtector();
            options9.ApproverGroup = "Managers";
            var shield9 = new AgentShield(options9);
            var tool9 = shield9.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool9.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);
            tool9.If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var own9 = shield9.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2001\",\"amount\":5000}", "own-rule-refund-9a");
            var notOwn9 = shield9.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2002\",\"amount\":5000}", "own-rule-refund-9b");
            Console.WriteLine("Alice, her own order, 5000: " + own9.Status + " " + own9.SafeMessage);
            Console.WriteLine("Alice, bob's order, 5000: " + notOwn9.Status + " " + notOwn9.SafeMessage + " (denied by the first rule, so nothing waits for a manager)\n");

            Console.WriteLine("10. (blocked) TestMode off. An order nobody owns is denied by your rule, so nothing is stored and no manager ever sees it.");
            var options10 = new AgentShieldOptions();
            options10.RequestStatus = new InMemoryActionLifecycleStore();
            options10.PayloadProtection = new EncryptingProtector();
            options10.ApproverGroup = "Managers";
            var shield10 = new AgentShield(options10);
            var tool10 = shield10.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool10.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);
            var unknown10 = shield10.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-9999\",\"amount\":20}", "own-rule-refund-10");
            Console.WriteLine("Alice refunds order-9999: " + unknown10.Status + " " + unknown10.SafeMessage);
            Console.WriteLine("Waiting requests for Maria: " + shield10.ListPending(Caller.Create("maria", "Managers")).Count + "\n");
        }
    }
}
