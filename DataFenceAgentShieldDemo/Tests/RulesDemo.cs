// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class RulesDemo
    {
        public static void StartDemo()
        {
            // TestMode lets you try a rule before building the infrastructure. Do not use TestMode in production.
            var testOptions = new AgentShieldOptions { TestMode = true };
            var user = Caller.Create("user-1001");

            Console.WriteLine("1. (approved) TestMode. No rule. The AI asks for a refund of 25, so it runs.");
            var shield1 = new AgentShield(testOptions);
            var tool1 = shield1.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            var result1 = shield1.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("Result: " + result1.Status + "\n");

            Console.WriteLine("2. (approved) TestMode. Rule: a refund over 100 needs a person to approve. The refund is 50, so it runs.");
            var shield2 = new AgentShield(testOptions);
            var tool2 = shield2.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool2.If("Amount > 100", Rules.NeedsApproval, "OverLimit");
            var result2 = shield2.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":50}");
            Console.WriteLine("Result: " + result2.Status + "\n");

            Console.WriteLine("3. (approved) TestMode. Rule: refuse any order id containing TEST. The order is ORD-1, so it runs.");
            var shield3 = new AgentShield(testOptions);
            var tool3 = shield3.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool3.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");
            var result3 = shield3.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("Result: " + result3.Status + "\n");

            Console.WriteLine("4. (approved) Not TestMode. Rule: a refund over 100 needs a person to approve. The refund is 50, so it runs.");
            var options4 = new AgentShieldOptions();
            options4.RequestStatus = new InMemoryActionLifecycleStore();   // where AgentShield saves each request. Use a database store in production.
            options4.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options4.ApproverGroup = "Managers";                           // only people in the Managers group may approve
            var shield4 = new AgentShield(options4);
            var tool4 = shield4.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool4.If("Amount > 100", Rules.NeedsApproval, "OverLimit");
            var result4 = shield4.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":50}");
            Console.WriteLine("Result: " + result4.Status + "\n");

            Console.WriteLine("5. (approved) Not TestMode. Rule: refuse any order id ending with -VOID. The order is ORD-VOID-1, where VOID is not at the end, so it runs.");
            var options5 = new AgentShieldOptions();
            options5.RequestStatus = new InMemoryActionLifecycleStore();
            options5.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options5.ApproverGroup = "Managers";
            var shield5 = new AgentShield(options5);
            var tool5 = shield5.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool5.If("OrderId ends with -VOID", Rules.Deny, "NoVoidOrders");
            var result5 = shield5.Run(user, "IssueRefund", "{\"orderId\":\"ORD-VOID-1\",\"amount\":25}");
            Console.WriteLine("Result: " + result5.Status + "\n");

            Console.WriteLine("6. (approved) Not TestMode. Rule: a VIP order over 50 needs a person to approve. The refund is 40, so only one of the two tests is true and it runs.");
            var options6 = new AgentShieldOptions();
            options6.RequestStatus = new InMemoryActionLifecycleStore();
            options6.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options6.ApproverGroup = "Managers";
            var shield6 = new AgentShield(options6);
            var tool6 = shield6.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool6.If("OrderId starts with VIP- and Amount > 50", Rules.NeedsApproval, "VipReview");
            var result6 = shield6.Run(user, "IssueRefund", "{\"orderId\":\"VIP-1\",\"amount\":40}");
            Console.WriteLine("Result: " + result6.Status + "\n");

            Console.WriteLine("7. (blocked) TestMode. Rule: a refund over 100 needs a person to approve. The refund is 5000, so it waits for a person.");
            var shield7 = new AgentShield(testOptions);
            var tool7 = shield7.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool7.If("Amount > 100", Rules.NeedsApproval, "OverLimit");
            var result7 = shield7.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":5000}");
            Console.WriteLine("Result: " + result7.Status + " (" + result7.SafeMessage + ")\n");

            Console.WriteLine("8. (blocked) TestMode. Rule: refuse any order id containing TEST. The order is ORD-TEST-5, so it is refused.");
            var shield8 = new AgentShield(testOptions);
            var tool8 = shield8.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool8.If("OrderId contains TEST", Rules.Deny, "NoTestOrders");
            var result8 = shield8.Run(user, "IssueRefund", "{\"orderId\":\"ORD-TEST-5\",\"amount\":25}");
            Console.WriteLine("Result: " + result8.Status + " (" + result8.SafeMessage + ")\n");

            Console.WriteLine("9. (blocked) TestMode. A rule with a typo (Amout instead of Amount). Check() reports it and every request is refused.");
            var shield9 = new AgentShield(testOptions);
            var tool9 = shield9.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool9.If("Amout > 100", Rules.NeedsApproval, "Typo");
            foreach (var problem in shield9.Check())
                Console.WriteLine("Check found: " + problem);
            var result9 = shield9.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":25}");
            Console.WriteLine("Result: " + result9.Status + " (" + result9.SafeMessage + ")\n");

            Console.WriteLine("10. (blocked) Not TestMode. Rule: a refund of 100 or more needs a person to approve. The refund is exactly 100, so it waits for a person.");
            var options10 = new AgentShieldOptions();
            options10.RequestStatus = new InMemoryActionLifecycleStore();
            options10.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options10.ApproverGroup = "Managers";
            var shield10 = new AgentShield(options10);
            var tool10 = shield10.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool10.If("Amount >= 100", Rules.NeedsApproval, "FromLimit");
            var result10 = shield10.Run(user, "IssueRefund", "{\"orderId\":\"ORD-1\",\"amount\":100}");
            Console.WriteLine("Result: " + result10.Status + " (" + result10.SafeMessage + ")\n");

            Console.WriteLine("11. (blocked) Not TestMode. Rule: refuse any order id ending with -VOID. The order is ORD-2-VOID, so it is refused.");
            var options11 = new AgentShieldOptions();
            options11.RequestStatus = new InMemoryActionLifecycleStore();
            options11.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options11.ApproverGroup = "Managers";
            var shield11 = new AgentShield(options11);
            var tool11 = shield11.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool11.If("OrderId ends with -VOID", Rules.Deny, "NoVoidOrders");
            var result11 = shield11.Run(user, "IssueRefund", "{\"orderId\":\"ORD-2-VOID\",\"amount\":25}");
            Console.WriteLine("Result: " + result11.Status + " (" + result11.SafeMessage + ")\n");

            Console.WriteLine("12. (blocked) Not TestMode. Rule: a VIP order over 50 needs a person to approve. The refund is 60 on VIP-2, so both tests are true and it waits for a person.");
            var options12 = new AgentShieldOptions();
            options12.RequestStatus = new InMemoryActionLifecycleStore();
            options12.PayloadProtection = new EncryptingProtector();   // locks the saved values while a request waits for a person
            options12.ApproverGroup = "Managers";
            var shield12 = new AgentShield(options12);
            var tool12 = shield12.Tool<Refund>("IssueRefund", new MyRefund().IssueRefund);
            tool12.If("OrderId starts with VIP- and Amount > 50", Rules.NeedsApproval, "VipReview");
            var result12 = shield12.Run(user, "IssueRefund", "{\"orderId\":\"VIP-2\",\"amount\":60}");
            Console.WriteLine("Result: " + result12.Status + " (" + result12.SafeMessage + ")\n");
        }
    }

    // YOUR CODE: the method you already have. The AI asks to use it.
    public class MyRefund
    {
        public string IssueRefund(Refund refund)
        {
            Console.WriteLine("Refund of " + refund.Amount + " issued for order " + refund.OrderId);
            return "Refunded " + refund.Amount;
        }
    }
}
