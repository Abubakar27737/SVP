using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Configurations
{
    [PermissionAuthorize("ViewConfigurations")]
    public class IndexModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        protected IApplicationVariableService _avService;

        [BindProperty]
        public ApplicationVariable ApplicationVariable { get; set; }
        public List<ApplicationVariable> ApplicationVariables { get; set; }

        public IndexModel(IAuditTrailService auditTrailService, IUserManagementService userMgmtService, IApplicationVariableService avService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _avService = avService;
        }

        public async Task OnGetAsync()
        {
            ApplicationVariables = _avService.GetAll().ToList();
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = "User attempted to view Configurations page",
                UserId = user.Id
            });
        }

        [PermissionAuthorize("ModifyConfigurations")]
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Index Page",
                    ActivityDetail = $"User attempted to view modify app variable with id {ApplicationVariable.Id}",
                    UserId = user.Id
                });
                await _avService.UpdateAsync(ApplicationVariable, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }
    }
}