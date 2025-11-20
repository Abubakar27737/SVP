using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Configurations
{
    [PermissionAuthorize("ViewInstitutions")]
    public class InstitutionsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        protected IInstitutionService _institutionService;
        protected IInstitutionTypeService _instTypeService;

        [BindProperty]
        public Institution Institution { get; set; }
        public List<Institution> Institutions { get; set; }

        public InstitutionsModel(IAuditTrailService auditTrailService, IUserManagementService userMgmtService, IInstitutionService institutionService,
            IInstitutionTypeService instTypeService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _institutionService = institutionService;
            _instTypeService = instTypeService;
        }

        public async Task OnGetAsync()
        {
            Institutions = _institutionService.GetAll().ToList();
            var user = await _userMgmtService.GetUserAsync(User);
            ViewData["InstitutionType"] = new SelectList(_instTypeService.GetAll(), "Id", "Name");
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Institution Page",
                ActivityDetail = "User attempted to view Institutions page",
                UserId = user.Id
            });
        }

        [PermissionAuthorize("CreateInstitution")]
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Institution Page",
                    ActivityDetail = $"User attempted to create new institution",
                    UserId = user.Id
                });
                _ = await _institutionService.CreateAsync(Institution, user.Id);
                return new JsonResult("PIA created successfully!");
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("ModifyInstitutions")]
        public async Task<IActionResult> OnPostUpdateInstitutionAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Institution Page",
                    ActivityDetail = $"User attempted to view modify institution with code {Institution.InstitutionCode}",
                    UserId = user.Id
                });
                await _institutionService.UpdateAsync(Institution, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("DeactivateInstitutions")]
        public async Task<IActionResult> OnPostDeactivateInstitutionAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Institution Page",
                    ActivityDetail = $"User attempted to deactivate institution with code {Institution.InstitutionCode}",
                    UserId = user.Id
                });
                await _institutionService.DeactivateAsync(Institution.InstitutionCode, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }
    }
}
