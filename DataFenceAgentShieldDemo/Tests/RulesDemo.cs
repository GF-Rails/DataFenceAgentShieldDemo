// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class RulesDemo
    {
        // This demo shows how rules decide what happens to an AI request: a refund over a limit
        // waits for a person, and an order id with a certain pattern is refused. It runs in
        // TestMode and in a configured setup, and shows how Check reports a rule with a typo.
        public static void StartDemo()
        {
            var user = Caller.Create("user-1001");

            Console.WriteLine("1. (approved) TestMode. No rule. The AI asks for a refund of 25, so it runs.");
            // API: AgentShieldOptions.TestMode, Tool, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 25 and no rule is added.
            // It runs because nothing in the setup asks for approval or refuses it.

            var testOptions1 = new AgentShieldOptions { TestMode = true };
            var shield1 = new AgentShield(testOptions1);
            var tool1 = shield1.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);

            var result1 = shield1.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("   Status: " + result1.Status);
            Console.WriteLine("   Output: " + result1.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("2. (approved) TestMode. Rule: a refund over 100 needs a person to approve. The refund is 50.");
            // API: AgentShieldOptions.TestMode, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 50 and a rule asks for approval over 100.
            // It runs because 50 is not over 100.

            var testOptions2 = new AgentShieldOptions { TestMode = true };
            var shield2 = new AgentShield(testOptions2);
            var tool2 = shield2.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool2.If("Amount > 100", Rules.NeedsApproval, "OverLimit");

            var result2 = shield2.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":50}");
            Console.WriteLine("   Status: " + result2.Status);
            Console.WriteLine("   Output: " + result2.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("3. (approved) TestMode. Rule: refuse any order id containing TEST. The order is ORD-1.");
            // API: AgentShieldOptions.TestMode, Tool, If, Rules.Deny, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund on order ORD-1 and a rule refuses order ids containing TEST.
            // It runs because ORD-1 does not contain TEST.

            var testOptions3 = new AgentShieldOptions { TestMode = true };
            var shield3 = new AgentShield(testOptions3);
            var tool3 = shield3.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool3.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");

            var result3 = shield3.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("   Status: " + result3.Status);
            Console.WriteLine("   Output: " + result3.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("4. (approved) Not TestMode. Rule: a refund over 100 needs a person to approve. The refund is 50.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // A refund of 50 in a configured setup, with a rule that asks for approval over 100.
            // It runs because 50 is not over 100.

            var options4 = new AgentShieldOptions();
            options4.RequestStatus = new InMemoryActionLifecycleStore();
            options4.PayloadProtection = new EncryptingProtector();
            options4.ApproverGroup = "Managers";
            var shield4 = new AgentShield(options4);
            var tool4 = shield4.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool4.If("Amount > 100", Rules.NeedsApproval, "OverLimit");

            var result4 = shield4.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":50}");
            Console.WriteLine("   Status: " + result4.Status);
            Console.WriteLine("   Output: " + result4.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("5. (approved) Not TestMode. Rule: refuse any order id ending with -VOID. The order is ORD-VOID-1.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.Deny, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund on ORD-VOID-1. A rule refuses order ids ending with -VOID.
            // It runs because VOID is in the middle of the order id, not at the end.

            var options5 = new AgentShieldOptions();
            options5.RequestStatus = new InMemoryActionLifecycleStore();
            options5.PayloadProtection = new EncryptingProtector();
            options5.ApproverGroup = "Managers";
            var shield5 = new AgentShield(options5);
            var tool5 = shield5.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool5.If("OrderId ends with -VOID", Rules.Deny, "NoVoidOrders");

            var result5 = shield5.Run(user, "IssueRefund", "{\"orderId\":\"ORD-VOID-1\",\"amount\":25}");
            Console.WriteLine("   Status: " + result5.Status);
            Console.WriteLine("   Output: " + result5.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("6. (approved) Not TestMode. Rule: a VIP order over 50 needs a person to approve. The refund is 40.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
            // The AI asks for a refund of 40 on VIP-1. A rule needs approval on VIP orders over 50.
            // It runs because only one test is true: the order is VIP but 40 is not over 50.

            var options6 = new AgentShieldOptions();
            options6.RequestStatus = new InMemoryActionLifecycleStore();
            options6.PayloadProtection = new EncryptingProtector();
            options6.ApproverGroup = "Managers";
            var shield6 = new AgentShield(options6);
            var tool6 = shield6.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool6.If("OrderId starts with VIP- and Amount > 50", Rules.NeedsApproval, "VipReview");

            var result6 = shield6.Run(user, "IssueRefund", "{\"orderId\":\"VIP-1\",\"amount\":40}");
            Console.WriteLine("   Status: " + result6.Status);
            Console.WriteLine("   Output: " + result6.ReplayableOutput);
            Console.WriteLine();

            Console.WriteLine("7. (blocked) TestMode. Rule: a refund over 100 needs a person to approve. The refund is 5000.");
            // API: AgentShieldOptions.TestMode, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 5000 and a rule asks for approval over 100.
            // It is blocked from running until a person approves, so it waits.

            var testOptions7 = new AgentShieldOptions { TestMode = true };
            var shield7 = new AgentShield(testOptions7);
            var tool7 = shield7.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool7.If("Amount > 100", Rules.NeedsApproval, "OverLimit");

            var result7 = shield7.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":5000}");
            Console.WriteLine("   Status: " + result7.Status);
            Console.WriteLine("   ErrorCode: " + result7.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result7.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) TestMode. Rule: refuse any order id containing TEST. The order is ORD-TEST-5.");
            // API: AgentShieldOptions.TestMode, Tool, If, Rules.Deny, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund on ORD-TEST-5 and a rule refuses order ids containing TEST.
            // It is blocked because the order id contains TEST.

            var testOptions8 = new AgentShieldOptions { TestMode = true };
            var shield8 = new AgentShield(testOptions8);
            var tool8 = shield8.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool8.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");

            var result8 = shield8.Run(user, "IssueRefund", "{\"orderId\":\"ORD-TEST-5\",\"amount\":25}");
            Console.WriteLine("   Status: " + result8.Status);
            Console.WriteLine("   ErrorCode: " + result8.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result8.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) TestMode. A rule with a typo (Amout instead of Amount).");
            // API: AgentShieldOptions.TestMode, Tool, If, Rules.NeedsApproval, Check, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // A rule names Amout, a property that does not exist, and Check lists the mistake.
            // It is blocked because the tool refuses its requests until the mistake is fixed.

            var testOptions9 = new AgentShieldOptions { TestMode = true };
            var shield9 = new AgentShield(testOptions9);
            var tool9 = shield9.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool9.If("Amout > 100", Rules.NeedsApproval, "Typo");

            foreach (var problem in shield9.Check())
                Console.WriteLine("   Check found: " + problem);
            var result9 = shield9.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("   Status: " + result9.Status);
            Console.WriteLine("   ErrorCode: " + result9.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result9.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) Not TestMode. Rule: a refund of 100 or more needs a person to approve. The refund is 100.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of exactly 100 and a rule asks for approval from 100 up.
            // It is blocked from running until a person approves, because 100 is not under 100.

            var options10 = new AgentShieldOptions();
            options10.RequestStatus = new InMemoryActionLifecycleStore();
            options10.PayloadProtection = new EncryptingProtector();
            options10.ApproverGroup = "Managers";
            var shield10 = new AgentShield(options10);
            var tool10 = shield10.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool10.If("Amount >= 100", Rules.NeedsApproval, "FromLimit");

            var result10 = shield10.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":100}");
            Console.WriteLine("   Status: " + result10.Status);
            Console.WriteLine("   ErrorCode: " + result10.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result10.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("11. (blocked) Not TestMode. Rule: refuse any order id ending with -VOID. The order is ORD-2-VOID.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.Deny, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund on ORD-2-VOID. A rule refuses order ids ending with -VOID.
            // It is blocked because the order id ends with -VOID.

            var options11 = new AgentShieldOptions();
            options11.RequestStatus = new InMemoryActionLifecycleStore();
            options11.PayloadProtection = new EncryptingProtector();
            options11.ApproverGroup = "Managers";
            var shield11 = new AgentShield(options11);
            var tool11 = shield11.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool11.If("OrderId ends with -VOID", Rules.Deny, "NoVoidOrders");

            var result11 = shield11.Run(user, "IssueRefund", "{\"orderId\":\"ORD-2-VOID\",\"amount\":25}");
            Console.WriteLine("   Status: " + result11.Status);
            Console.WriteLine("   ErrorCode: " + result11.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result11.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("12. (blocked) Not TestMode. Rule: a VIP order over 50 needs a person to approve. The refund is 60 on VIP-2.");
            // API: AgentShieldOptions.RequestStatus, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, Tool, If, Rules.NeedsApproval, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for a refund of 60 on VIP-2. A rule needs approval on VIP orders over 50.
            // It is blocked from running until a person approves, because both tests are true.

            var options12 = new AgentShieldOptions();
            options12.RequestStatus = new InMemoryActionLifecycleStore();
            options12.PayloadProtection = new EncryptingProtector();
            options12.ApproverGroup = "Managers";
            var shield12 = new AgentShield(options12);
            var tool12 = shield12.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool12.If("OrderId starts with VIP- and Amount > 50", Rules.NeedsApproval, "VipReview");

            var result12 = shield12.Run(user, "IssueRefund", "{\"orderId\":\"VIP-2\",\"amount\":60}");
            Console.WriteLine("   Status: " + result12.Status);
            Console.WriteLine("   ErrorCode: " + result12.ErrorCode);
            Console.WriteLine("   SafeMessage: " + result12.SafeMessage);
            Console.WriteLine();
        }
    }

    public class MyRefund
    {
        public string IssueRefund(Refund refund)
        {
            Console.WriteLine("Refund of " + refund.Amount + " issued for order " + refund.OrderId);
            return "Refunded " + refund.Amount;
        }
    }
}
