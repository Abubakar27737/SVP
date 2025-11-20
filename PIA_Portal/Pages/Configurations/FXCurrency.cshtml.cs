using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PIA_Model.Models;
using PIA_Model.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Configurations
{
    [PermissionAuthorize("ViewAllCurrencies")]
    public class FXCurrencyModel : PageModel
    {
        protected IUserManagementService _userMgmtService;
        protected IAuditTrailService _auditTrailService;
        private IFxRequestService _fxRequestService;


        public FXCurrencyModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService,
            IFxRequestService fxRequestService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _fxRequestService = fxRequestService;
        }


        [BindProperty]
        public FxCurrency MyFxCurrency { get; set; }
        public List<FxCurrency> FxCurrencies { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            FxCurrencies = _fxRequestService.GetAllCurrencies().ToList();
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "Index Page",
                ActivityDetail = "User attempted to view Configurations page",
                UserId = user.Id
            });
            return Page();
        }


        [PermissionAuthorize("ModifyExistingCurrency")]
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Index Page",
                    ActivityDetail = $"User attempted to view modify fxcurrency with id {MyFxCurrency.Id}",
                    UserId = user.Id
                });
                await _fxRequestService.UpdateFxCurrencyAsync(MyFxCurrency, user.Id);
                return new JsonResult(new OkObjectResult("Action submitted successfully"));
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }


        [PermissionAuthorize("CreateNewCurrency")]
        public async Task<IActionResult> OnPostCreateAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "Index Page",
                    ActivityDetail = $"User attempted to view create fxcurrency with name {MyFxCurrency.Name}",
                    UserId = user.Id
                });
                await _fxRequestService.CreateFxCurrencyAsync(MyFxCurrency, user.Id);
                return new JsonResult(new OkObjectResult("Action submitted successfully"));
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }


        [PermissionAuthorize("ApproveAllCurrencyUpdates")]
        public async Task<IActionResult> OnPostApproveAllCurrencyUpdatesAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "My Tasks Page",
                ActivityDetail = $"User attempted to approve all updates made to currency",
                UserId = user.Id
            });
            try
            {
                await _fxRequestService.ApproveAllFxCurrencyAsync(user.Id);
                return new JsonResult("Success");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
