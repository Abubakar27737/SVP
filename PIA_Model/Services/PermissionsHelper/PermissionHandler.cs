using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PIA_Model.Contexts;
using PIA_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services.PermissionsHelper
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        UserManager<PIAUser> _userManager;
        PIADbContext _context;

        public PermissionHandler(UserManager<PIAUser> userManager, PIADbContext dbContext)
        {
            _userManager = userManager;
            _context = dbContext;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
                                                       PermissionRequirement requirement)
        {
            if (!context.User.Identity.IsAuthenticated)
            {
                // Return Task.FromResult(0) if targeting a version of
                // .NET Framework older than 4.6:
                return Task.CompletedTask;
            }

            var allRoles = _context.PIARolePermission.Include(x => x.Role).Include(x => x.Permission).Where(x => x.Permission.Name == requirement.Name).Select(x => x.Role.Name).ToList();

            if (allRoles != null)
            {
                foreach (var role in allRoles)
                {
                    if (context.User.IsInRole(role))
                    {
                        context.Succeed(requirement);
                    }
                }
            }

            return Task.CompletedTask;
        }
    }
}
