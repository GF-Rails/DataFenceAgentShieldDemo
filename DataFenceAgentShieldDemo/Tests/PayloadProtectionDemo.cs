// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
    public static class PayloadProtectionDemo
    {
        // This demo shows that values of waiting requests are locked (encrypted) by a protector.
        // Approved examples come first: an approval, the pending list, and a small refund.
        // Blocked examples come after: a waiting refund, a non-manager approval, and no protector.
        public static void StartDemo()
        {
            var alice = Caller.Create("alice");

            Console.WriteLine("1. (approved) The manager approves. The values are unlocked and your method runs.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Approve, Caller.Create, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Maria is in Managers, and she approves the waiting refund of 900.
            // It is approved because a manager decided, so the values are unlocked and it runs.

            var options1 = new AgentShieldOptions();
            options1.PayloadProtection = new EncryptingProtector();
            options1.ApproverGroup = "Managers";
            var shield1 = new AgentShield(options1);
            shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager1 = Caller.Create("maria", "Managers");
            var waiting1 = shield1.Run(alice, "IssueRefund", "{\"orderId\":\"SECRET-77\",\"amount\":900}");

            var approved = shield1.Approve(manager1, waiting1.ApprovalId!);
            Console.WriteLine("   Status: " + approved.Status);
            Console.WriteLine("   ActionId: " + approved.ActionId);
            Console.WriteLine("   ApprovalId: " + approved.ApprovalId);
            Console.WriteLine("   Output: " + approved.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + approved.ErrorCode);
            Console.WriteLine("   SafeMessage: " + approved.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("2. (approved) The manager opens the list of waiting requests. It shows the function, who asked and the key, never the values from the AI.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, ListPending, Caller.Create, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, WaitingRequest.ApprovalId, WaitingRequest.ToolName, WaitingRequest.RequestedBy, WaitingRequest.IdempotencyKey
            // Maria lists the waiting requests that she may approve.
            // It is approved because managers may see them, and the values stay locked.

            var options2 = new AgentShieldOptions();
            options2.PayloadProtection = new EncryptingProtector();
            options2.ApproverGroup = "Managers";
            var shield2 = new AgentShield(options2);
            shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var manager2 = Caller.Create("maria", "Managers");
            shield2.Run(alice, "IssueRefund", "{\"orderId\":\"SECRET-77\",\"amount\":900}");

            foreach (var pending in shield2.ListPending(manager2))
                Console.WriteLine("   " + pending.ApprovalId + ": " + pending.ToolName + ", asked by " + pending.RequestedBy + ", key " + pending.IdempotencyKey + " (the values stay locked)");
            Console.WriteLine();

            Console.WriteLine("3. (approved) The AI asks for a refund of 20. It needs no approval, so nothing has to be stored or locked.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Caller.Create, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for a refund of 20 on SECRET-79.
            // It is approved because 20 is not over 100, so nothing is stored.

            var options3 = new AgentShieldOptions();
            options3.PayloadProtection = new EncryptingProtector();
            options3.ApproverGroup = "Managers";
            var shield3 = new AgentShield(options3);
            shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiSmallValues = "{\"orderId\":\"SECRET-79\",\"amount\":20}";

            var small = shield3.Run(alice, "IssueRefund", aiSmallValues);
            Console.WriteLine("   Status: " + small.Status);
            Console.WriteLine("   ActionId: " + small.ActionId);
            Console.WriteLine("   ApprovalId: " + small.ApprovalId);
            Console.WriteLine("   Output: " + small.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + small.ErrorCode);
            Console.WriteLine("   SafeMessage: " + small.SafeMessage);
            Console.WriteLine();

            Console.WriteLine("4. (blocked) The AI asks for a refund of 900 for order SECRET-77. It waits for approval.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Caller.Create, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // The AI asks for 900 on SECRET-77, and the refund waits.
            // It is blocked because it waits for a manager, and the stored data is locked.

            var protector4 = new EncryptingProtector();
            var options4 = new AgentShieldOptions();
            options4.PayloadProtection = protector4;
            options4.ApproverGroup = "Managers";
            var shield4 = new AgentShield(options4);
            shield4.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var waiting = shield4.Run(alice, "IssueRefund", "{\"orderId\":\"SECRET-77\",\"amount\":900}");
            Console.WriteLine("   Status: " + waiting.Status);
            Console.WriteLine("   ActionId: " + waiting.ActionId);
            Console.WriteLine("   ApprovalId: " + waiting.ApprovalId);
            Console.WriteLine("   Output: " + waiting.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + waiting.ErrorCode);
            Console.WriteLine("   SafeMessage: " + waiting.SafeMessage);
            string stored = System.Text.Encoding.UTF8.GetString(protector4.LastStored!);
            Console.WriteLine("   Can the stored data be read as text? " + (stored.Contains("SECRET-77") ? "Yes" : "No, it is locked."));
            Console.WriteLine();

            Console.WriteLine("5. (blocked) Alice, who is not a manager, tries to approve the second refund.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Approve, Caller.Create, AgentShieldOptions.PayloadProtection, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 800 and then tries to approve it herself.
            // It is blocked because only people in the Managers group may approve.

            var protector5 = new EncryptingProtector();
            var options5 = new AgentShieldOptions();
            options5.PayloadProtection = protector5;
            options5.ApproverGroup = "Managers";
            var shield5 = new AgentShield(options5);
            shield5.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
            var aiSecondValues = "{\"orderId\":\"SECRET-78\",\"amount\":800}";
            var second = shield5.Run(alice, "IssueRefund", aiSecondValues);

            var notAllowed = shield5.Approve(alice, second);
            Console.WriteLine("   Status: " + notAllowed.Status);
            Console.WriteLine("   ActionId: " + notAllowed.ActionId);
            Console.WriteLine("   ApprovalId: " + notAllowed.ApprovalId);
            Console.WriteLine("   Output: " + notAllowed.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + notAllowed.ErrorCode);
            Console.WriteLine("   SafeMessage: " + notAllowed.SafeMessage);
            Console.WriteLine("   Can the stored data be read as text? " + (System.Text.Encoding.UTF8.GetString(protector5.LastStored!).Contains("SECRET-78") ? "Yes" : "No, it is still locked."));
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A refund waits without an encrypting protector.");
            // API: Caller, AgentShieldOptions, AgentShield, Rules, PendingPayload, PayloadProtectionException, IPayloadProtector, Allow, Run, Caller.Create, AgentShieldOptions.ApproverGroup, ToolBuilder.If, Rules.NeedsApproval, PayloadKind.CustomerProtectedInline, PendingPayload.Create, PendingPayload.Data, IPayloadProtector.ProtectAsync, IPayloadProtector.UnprotectAsync, AgentShieldResult.Status, AgentShieldResult.ActionId, AgentShieldResult.ApprovalId, AgentShieldResult.ReplayableOutput, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
            // Alice asks for 900 without configuring an encrypting protector.
            // It waits for approval; the default facade protector does not encrypt the values.

            var plainOptions = new AgentShieldOptions();
            plainOptions.ApproverGroup = "Managers";
            var plainShield = new AgentShield(plainOptions);
            var plainTool = plainShield.Allow<Refund>(new YourRefundCode().IssueRefund);
            plainTool.If("Amount > 100", Rules.NeedsApproval, "TooBig");

            var noProtector = plainShield.Run(alice, "IssueRefund", "{\"orderId\":\"SECRET-77\",\"amount\":900}");
            Console.WriteLine("   Status: " + noProtector.Status);
            Console.WriteLine("   ActionId: " + noProtector.ActionId);
            Console.WriteLine("   ApprovalId: " + noProtector.ApprovalId);
            Console.WriteLine("   Output: " + noProtector.ReplayableOutput);
            Console.WriteLine("   ErrorCode: " + noProtector.ErrorCode);
            Console.WriteLine("   SafeMessage: " + noProtector.SafeMessage);
            Console.WriteLine();
        }
    }
}
