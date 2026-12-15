// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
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

    public static class YourOwnRuleDemo
    {
        // This demo shows a rule of your own that uses facts from your own data. The rule refuses
        // an order that does not belong to the user and holds an order that is on hold for a
        // manager. It runs with the defaults and in a configured setup, alone and with another rule.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Refund of the user's own order. The rule looks up the owner of order-2001. It is alice, and alice is the user, so your refund method runs.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 on order-2001, and the rule looks up the order owner.
            // It is approved because the owner is alice, who is the user.

            var options1 = new AgentShieldOptions();
            var shield1 = new AgentShield(options1);
            var tool1 = shield1.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool1.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var alice1 = Caller.Create("alice");
            var result1 = shield1.Run(alice1, "IssueRefund", "{\"orderId\":\"order-2001\",\"amount\":20}");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   ActionId: " + result1.ActionId);
            Console.WriteLine("   ApprovalId: " + result1.ApprovalId);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result1.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result1.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) Another user refunds their own order. order-2002 belongs to bob. The same rule works for every user, so your refund method runs for bob.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Bob asks for a refund of 20 on order-2002, and the same rule looks up the owner.
            // It is approved because the owner is bob, who is the user.

            var options2 = new AgentShieldOptions();
            var shield2 = new AgentShield(options2);
            var tool2 = shield2.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool2.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var bob2 = Caller.Create("bob");
            var result2 = shield2.Run(bob2, "IssueRefund", "{\"orderId\":\"order-2002\",\"amount\":20}");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   ActionId: " + result2.ActionId);
            Console.WriteLine("   ApprovalId: " + result2.ApprovalId);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result2.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result2.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("3. (approved) The rule only cares about the owner. Your rule says nothing about the amount, so a large refund of the user's own order passes this rule.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 5000 on her own order-2001.
            // It is approved because this rule only checks the owner and never looks at the amount.

            var options3 = new AgentShieldOptions();
            var shield3 = new AgentShield(options3);
            var tool3 = shield3.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool3.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var alice3 = Caller.Create("alice");
            var result3 = shield3.Run(alice3, "IssueRefund", "{\"orderId\":\"order-2001\",\"amount\":5000}");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   ActionId: " + result3.ActionId);
            Console.WriteLine("   ApprovalId: " + result3.ApprovalId);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result3.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result3.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A manager approves a refund for an order on hold.");
            // API: AgentShieldOptions, InMemoryActionLifecycleStore, AgentShield, Rules, Caller, RuleOutcome, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Approve, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 20 on her order-2003 that is on hold, and Maria approves it.
            // It is approved because Maria is in the Managers group and a person decided.

            var options7 = new AgentShieldOptions();
            options7.RequestStatus = new InMemoryActionLifecycleStore();
            options7.PayloadProtection = new EncryptingProtector();
            options7.ApproverGroup = "Managers";
            var shield7 = new AgentShield(options7);
            var tool7 = shield7.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool7.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var waiting7 = shield7.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}", "own-rule-refund-7");
            var result7 = shield7.Approve(Caller.Create("maria", "Managers"), waiting7);
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ActionId: " + result7.ActionId);
            Console.WriteLine("   ApprovalId: " + result7.ApprovalId);
            Console.WriteLine("   Output: " + result7.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("5. (blocked) Alice asks to refund an order that belongs to Bob.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 on order-2002, which belongs to bob.
            // It is blocked because the rule denies an order that does not belong to the user.

            var options4 = new AgentShieldOptions();
            var shield4 = new AgentShield(options4);
            var tool4 = shield4.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool4.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var alice4 = Caller.Create("alice");
            var result4 = shield4.Run(alice4, "IssueRefund", "{\"orderId\":\"order-2002\",\"amount\":20}");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   ActionId: " + result4.ActionId);
            Console.WriteLine("   ApprovalId: " + result4.ApprovalId);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result4.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result4.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("6. (blocked) An unknown order has no owner, so the rule denies the refund.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 on order-9999, which the database does not know.
            // It is blocked because an unknown order has no owner, so the rule denies it.

            var options5 = new AgentShieldOptions();
            var shield5 = new AgentShield(options5);
            var tool5 = shield5.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool5.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var alice5 = Caller.Create("alice");
            var result5 = shield5.Run(alice5, "IssueRefund", "{\"orderId\":\"order-9999\",\"amount\":20}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   ActionId: " + result5.ActionId);
            Console.WriteLine("   ApprovalId: " + result5.ApprovalId);
            Console.WriteLine("   Output: " + result5.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result5.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result5.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Alice's order is on hold, so the refund needs approval.");
            // API: AgentShieldOptions, AgentShield, Rules, Caller, RuleOutcome, Allow, Run, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 on order-2003, which is hers but is on hold.
            // It is blocked because the rule answers NeedsApproval, so a person must decide first.

            var options6 = new AgentShieldOptions();
            var shield6 = new AgentShield(options6);
            var tool6 = shield6.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool6.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var alice6 = Caller.Create("alice");
            var result6 = shield6.Run(alice6, "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}");
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   ActionId: " + result6.ActionId);
            Console.WriteLine("   ApprovalId: " + result6.ApprovalId);
            Console.WriteLine("   Output: " + result6.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result6.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result6.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) Configured. The same held order, but Maria rejects it, so your refund method never runs.");
            // API: AgentShieldOptions, InMemoryActionLifecycleStore, AgentShield, Rules, Caller, RuleOutcome, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Reject, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 20 on her order-2003 that is on hold, and Maria rejects it.
            // It is blocked because the manager rejected the request, so the refund never runs.

            var options8 = new AgentShieldOptions();
            options8.RequestStatus = new InMemoryActionLifecycleStore();
            options8.PayloadProtection = new EncryptingProtector();
            options8.ApproverGroup = "Managers";
            var shield8 = new AgentShield(options8);
            var tool8 = shield8.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool8.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var waiting8 = shield8.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-2003\",\"amount\":20}", "own-rule-refund-8");
            var result8 = shield8.Reject(Caller.Create("maria", "Managers"), waiting8);
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ActionId: " + result8.ActionId);
            Console.WriteLine("   ApprovalId: " + result8.ApprovalId);
            Console.WriteLine("   Output: " + result8.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) Configured. Two rules together: your OwnOrderOnly rule runs first, then Amount > 100 needs approval. Alice's own order passes the first rule, but 5000 waits for a manager.");
            // API: AgentShieldOptions, InMemoryActionLifecycleStore, AgentShield, Rules, Caller, RuleOutcome, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.Rule, ToolBuilder.If, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 5000 on her own order-2001, and then on bob's order-2002.
            // It is blocked because the first waits for a manager and the second is denied.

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
            Console.WriteLine("   Own order Status: " + own9.Status);
            Console.WriteLine("   Own order ActionId: " + own9.ActionId);
            Console.WriteLine("   Own order ApprovalId: " + own9.ApprovalId);
            Console.WriteLine("   Own order Output: " + own9.ReplayableOutput);
            Console.WriteLine("   Own order ErrorCode: " + own9.ErrorCode);
            Console.WriteLine("   Own order SafeMessage: " + own9.SafeMessage);
            Console.WriteLine("   Bob's order Status: " + notOwn9.Status);
            Console.WriteLine("   Bob's order ActionId: " + notOwn9.ActionId);
            Console.WriteLine("   Bob's order ApprovalId: " + notOwn9.ApprovalId);
            Console.WriteLine("   Bob's order Output: " + notOwn9.ReplayableOutput);
            Console.WriteLine("   Bob's order ErrorCode: " + notOwn9.ErrorCode);
            Console.WriteLine("   Bob's order SafeMessage: " + notOwn9.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) An unknown order is denied and does not appear in the pending list.");
            // API: AgentShieldOptions, InMemoryActionLifecycleStore, AgentShield, Rules, Caller, RuleOutcome, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, ListPending, AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.Rule, Rules.Deny, Rules.NeedsApproval, Rules.Pass, Caller.Create, Caller.CallerId, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 20 on order-9999, which nobody owns, and Maria lists waiting requests.
            // It is blocked because the rule denies it instead of sending it for approval.

            var options10 = new AgentShieldOptions();
            options10.RequestStatus = new InMemoryActionLifecycleStore();
            options10.PayloadProtection = new EncryptingProtector();
            options10.ApproverGroup = "Managers";
            var shield10 = new AgentShield(options10);
            var tool10 = shield10.Allow<Refund>(new YourRefundCode().IssueRefund);
            tool10.Rule("OwnOrderOnly", new YourOrderDatabase().CheckOrderOwner);

            var result10 = shield10.Run(Caller.Create("alice"), "IssueRefund", "{\"orderId\":\"order-9999\",\"amount\":20}", "own-rule-refund-10");
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ActionId: " + result10.ActionId);
            Console.WriteLine("   ApprovalId: " + result10.ApprovalId);
            Console.WriteLine("   Output: " + result10.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine("   Waiting requests: " + shield10.ListPending(Caller.Create("maria", "Managers")).Count);
            Console.WriteLine();
        }
    }
}
