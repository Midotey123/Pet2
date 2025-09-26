using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pet2.Domain.Enums.Auth;
using Pet2.Domain.Models;
using Pet2.Infrastructure.Data.Postgresql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace Pet2.Infrastructure.Services.Auth
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; set; }
        public PermissionRequirement(string permission)
        {
            Permission = permission;
        }
    }
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        public PermissionAuthorizationHandler(IServiceScopeFactory serviceScopeFactory)
        {
            this.serviceScopeFactory = serviceScopeFactory;
        }
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var userId = context.User.Claims.FirstOrDefault(c => c.Type.ToLower() == "userid");
            if (userId == null || int.TryParse(userId.Value, out int id) == false)
                return;

            using var scope = serviceScopeFactory.CreateScope();
            var permissionService = scope.ServiceProvider.GetRequiredService<PermissionService>();
            var permissions = await permissionService.GetPermissionsEnumByUserId(id);
            if (permissions.Contains(Enum.Parse<PermissionEnum>(requirement.Permission)))
                context.Succeed(requirement);
        }
    }
    public class PermissionService
    {
        private readonly AppWriteDbContext context;
        public PermissionService(AppWriteDbContext context)
        {
            this.context = context;
        }
        internal async Task<HashSet<PermissionEnum>> GetPermissionsEnumByUserId(int userId)
        {
            var roles = await context.UserRole
                .AsNoTracking()
                .Where(uR => uR.UserId == userId)
                .ToListAsync();
            var permissions = (await context.RolePermission
                .AsNoTracking()
                .ToListAsync())
                .Where(rP => roles.Any(r => r.RoleId == rP.RoleId));
            var permissionsEnum = permissions.Select(p => (PermissionEnum)p.PermissionId).ToHashSet();
            return permissionsEnum;
        }
    }
}
