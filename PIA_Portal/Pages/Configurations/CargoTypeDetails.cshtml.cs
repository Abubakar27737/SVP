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
    public class CargoTypeDetailsModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private ICargoTypeService _cargoTypeService;

        public CargoTypeDetailsModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, ICargoTypeService cargoTypeService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _cargoTypeService = cargoTypeService;
        }

        public CargoType CargoType { get; set; }
        public bool DeletePage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? cargoTypeId, string deletePage)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to view cargo type details with id ==>{cargoTypeId}",
                UserId = user.Id
            });
            if (cargoTypeId == null)
            {
                return NotFound();
            }
            if (!String.IsNullOrEmpty(deletePage))
            {
                this.DeletePage = true;
            }
            CargoType = await _cargoTypeService.GetById(cargoTypeId.Value);

            if (CargoType == null)
            {
                return NotFound();
            }
            return Page();
        }

        [PermissionAuthorize("DeactivateCargoType")]
        public async Task<IActionResult> OnPostAsync(int? cargoTypeId)
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = $"User attempted to deactivate Cargo Type with id ==>{cargoTypeId}",
                UserId = user.Id
            });
            if (cargoTypeId == null)
            {
                return NotFound();
            }
            CargoType = await _cargoTypeService.GetById(cargoTypeId.Value);
            if (CargoType != null)
            {
                await _cargoTypeService.DeactivateCargoTypeAsync(CargoType.Id, user.Id);
            }

            return RedirectToPage("./SystemData");
        }
    }
}
