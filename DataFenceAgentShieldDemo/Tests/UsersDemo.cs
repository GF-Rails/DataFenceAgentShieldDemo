// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.AgentShield;

namespace Demo.Tests
{
	// This demo shows how the signed-in user of your application (a ClaimsPrincipal) becomes the AgentShield caller.
	// Approved examples come first, blocked examples after.
	public static class UsersDemo
	{
		public static void StartDemo()
		{
			Console.WriteLine("1. (approved) The signed-in user alice of the tenant acme asks for a refund of 10.");
			// API: Caller.FromPrincipal, Run, AgentShieldResult.Status, AgentShieldResult.ReplayableOutput
			// The signed-in user is converted to a caller, and the tenant comes from the TenantId claim.
			// It is approved because alice is signed in, is not mallory, and 10 is not over 100.
			var options1 = new AgentShieldOptions();
			options1.TestMode = true;
			options1.UserAuthorization = new EveryoneExceptMallory();
			var shield1 = new AgentShield(options1);
			shield1.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
			var aliceCaller = Caller.FromPrincipal(DemoOnly.GetUser("alice", "acme"));
			var aiValues1 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
			var alice = shield1.Run(aliceCaller, "IssueRefund", aiValues1);
			Console.WriteLine("   Status: " + alice.Status);
			Console.WriteLine("   ReplayableOutput: " + alice.ReplayableOutput);
			Console.WriteLine();

			Console.WriteLine("2. (blocked) A user who is not signed in asks for a refund of 10.");
			// API: Caller.FromPrincipal, DataFenceUser.Create, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
			// An anonymous user gives a caller that is not valid.
			// It is blocked because a caller without an id is not valid (AST005).
			var options2 = new AgentShieldOptions();
			options2.TestMode = true;
			options2.UserAuthorization = new EveryoneExceptMallory();
			var shield2 = new AgentShield(options2);
			shield2.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
			var aiValues2 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
			var anonymousCaller = Caller.FromPrincipal(DataFenceUser.Create());
			var anonymous = shield2.Run(anonymousCaller, "IssueRefund", aiValues2);
			Console.WriteLine("   Status: " + anonymous.Status);
			Console.WriteLine("   ErrorCode: " + anonymous.ErrorCode);
			Console.WriteLine("   SafeMessage: " + anonymous.SafeMessage);
			Console.WriteLine();

			Console.WriteLine("3. (blocked) The signed-in user mallory asks for a refund of 10.");
			// API: Caller.FromPrincipal, Run, AgentShieldResult.Status, AgentShieldResult.ErrorCode, AgentShieldResult.SafeMessage
			// Mallory is signed in, so the caller is valid and your authorization hook decides.
			// It is blocked because the hook answers ASA001 for mallory.
			var options3 = new AgentShieldOptions();
			options3.TestMode = true;
			options3.UserAuthorization = new EveryoneExceptMallory();
			var shield3 = new AgentShield(options3);
			shield3.Allow<Refund>(new YourRefundCode().IssueRefund).If("Amount > 100", Rules.NeedsApproval, "TooBig");
			var aiValues3 = "{\"orderId\":\"ORD-48213\",\"amount\":10}";
			var malloryCaller = Caller.FromPrincipal(DemoOnly.GetUser("mallory"));
			var mallory = shield3.Run(malloryCaller, "IssueRefund", aiValues3);
			Console.WriteLine("   Status: " + mallory.Status);
			Console.WriteLine("   ErrorCode: " + mallory.ErrorCode);
			Console.WriteLine("   SafeMessage: " + mallory.SafeMessage);
			Console.WriteLine();
		}
	}
}
