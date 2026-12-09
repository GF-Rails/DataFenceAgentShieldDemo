// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.AgentShield;

namespace Demo.Tests
{
    // Demo only, not part of the components. Small helpers shared by the demo files.
    public static class DemoOnly
    {
        // A signed-in caller. In a real web application you pass the signed-in user directly:
        //     var user = HttpContext.User;
        // and, when your user is not a ClaimsPrincipal yet, you convert it with DataFenceUser.Create(userId, tenantId, roles).
        public static ClaimsPrincipal GetUser(string name, string? tenant = null, string? role = null, string? classification = null)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, name));
            if (tenant is not null)
            {
                claims.Add(new Claim(DataFenceClaims.TenantId, tenant));
            }
            if (role is not null)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            if (classification is not null)
            {
                claims.Add(new Claim("Classification", classification));
            }
            var identity = new ClaimsIdentity(claims, "demo");
            return new ClaimsPrincipal(identity);
        }
    }
}
