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
    [PermissionAuthorize("ViewSystemData")]
    public class QualityGradeDetailsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private IQualityGradeService _qGradeService;

        public QualityGradeDetailsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, IQualityGradeService qGradeService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _qGradeService = qGradeService;
        }

        public QualityGrade QualityGrade { get; set; }
        public bool DeletePage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? qGradeId, string deletePage)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view quality grade details with id ==>{qGradeId}",
                UserId = user.Id
            });
            if (qGradeId == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            QualityGrade = await _qGradeService.GetById(qGradeId.Value);

            if (QualityGrade == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivateQualityGrade")]
        public async Task<IActionResult> OnPostAsync(int? qGradeId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to deactivate quality grade with id ==>{qGradeId}",
                UserId = user.Id
            });
            if (qGradeId == null)
            {
                return NotFound();
            }
            QualityGrade = await _qGradeService.GetById(qGradeId.Value);
            if (QualityGrade != null)
            {
                await _qGradeService.DeactivateAsync(QualityGrade, user.Id);
            }

            return RedirectToPage("./SystemData");
        }
    }
}
