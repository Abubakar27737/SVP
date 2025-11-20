using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PIA_Model.Models;
using PIA_Model.Services;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Pages.Configurations
{
    [PermissionAuthorize("ViewSystemData")]
    public class SystemDataModel : PageModel
    {
        private IUserManagementService _userMgmtService;
        private IAuditTrailService _auditTrailService;
        private ITerminalService _portService;
        private IRegulatorService _regulatorService;
        private ICargoTypeService _cargoTypeService;
        private IApplicationVariableService _appVariableService;
        private IQualityGradeService _qGradeService;

        public IList<Terminal> Ports { get; set; }
        public IList<Regulator> Regulators { get; set; }
        public IList<QualityGrade> QualityGrades { get; set; }
        public IList<CargoType> CargoTypes { get; set; }
        public IList<Country> Countries { get; set; }

        [BindProperty] public int SelectedCountryId { get; set; }
        [BindProperty] public string RegulatorName { get; set; }
        [BindProperty] public string PortName { get; set; }
        [BindProperty] public string PortType { get; set; }
        [BindProperty] public int PortCountry { get; set; }
        [BindProperty] public int? PortId { get; set; }
        [BindProperty] public int? RegulatorId { get; set; }
        [BindProperty] public QualityGrade QualityGrade { get; set; }
        [BindProperty] public CargoType CargoType { get; set; }
        [BindProperty] public Country Country { get; set; }
        [BindProperty] public string QGCargoType { get; set; }

        public SystemDataModel(IUserManagementService userMgmtService, IAuditTrailService auditTrailService, ITerminalService portService,
            IRegulatorService regulatorService, IQualityGradeService qGradeService, ICargoTypeService cargoTypeService, IApplicationVariableService appVariableService)
        {
            _userMgmtService = userMgmtService;
            _auditTrailService = auditTrailService;
            _portService = portService;
            _regulatorService = regulatorService;
            _qGradeService = qGradeService;
            _cargoTypeService = cargoTypeService;
            _appVariableService = appVariableService;
        }
        public async Task OnGetAsync(int? portCountryId = null)
        {
            Regulators = _regulatorService.GetAll().ToList();
            Countries = _appVariableService.GetAllCountries().ToList();
            Ports = portCountryId == null ?
                _portService.GetAll(Countries.First().ID).ToList()
                : _portService.GetAll(portCountryId.Value).ToList();
            QualityGrades = _qGradeService.GetAll().ToList();
            CargoTypes = _cargoTypeService.GetAll().ToList();
            var user = await _userMgmtService.GetUserAsync(User);
            ViewData["CargoTypes"] = new SelectList(_cargoTypeService.GetAll(), "Id", "Name");
            ViewData["AllCountries"] = new SelectList(Countries, "ID", "Name");
            await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
            {
                AccessedModule = "SystemData Page",
                ActivityDetail = $"User attempted to view System Data page",
                UserId = user.Id
            });
        }
        public async Task<IActionResult> OnPostAsync()
        {
            return RedirectToPage(new { portCountryId = SelectedCountryId });
        }

        [PermissionAuthorize("CreateRegulator")]
        public async Task<IActionResult> OnPostCreateRegulatorAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to create new product",
                    UserId = user.Id
                });
                var newProduct = await _regulatorService.CreateAsync(new Regulator() { Name = RegulatorName }, user.Id);
                return new JsonResult(new { newProduct });
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("EditRegulator")]
        public async Task<IActionResult> OnPostEditRegulatorAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to edit regulator with id ==> {RegulatorId.Value}",
                    UserId = user.Id
                });
                await _regulatorService.UpdateAsync(new Regulator() { Id = RegulatorId.Value, Name = RegulatorName}, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("CreateCargoType")]
        public async Task<IActionResult> OnPostCreateCargoTypeAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to create new CargoType",
                    UserId = user.Id
                });
                var cargoType = await _cargoTypeService.CreateCargoTypeAsync(CargoType, user.Id);
                return new JsonResult(new { cargoType });
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("EditCargoType")]
        public async Task<IActionResult> OnPostEditCargoTypeAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to edit regulator with id ==> {CargoType.Id}",
                    UserId = user.Id
                });
                await _cargoTypeService.UpdateCargoTypeAsync(CargoType, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("CreateCountry")]
        public async Task<IActionResult> OnPostCreateCountryAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to create new Country",
                    UserId = user.Id
                });
                var country = await _appVariableService.CreateCountryAsync(Country, user.Id);
                return new JsonResult(new { country });
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("EditCountry")]
        public async Task<IActionResult> OnPostEditCountryAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to edit regulator with id ==> {Country.ID}",
                    UserId = user.Id
                });
                await _appVariableService.UpdateCountryAsync(Country, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("CreatePort")]
        public async Task<IActionResult> OnPostCreatePortAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to create new port",
                    UserId = user.Id
                });
                var newPort = await _portService.CreateAsync(new Terminal() { Name = PortName }, user.Id);
                return new JsonResult(new { newPort });
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("EditPort")]
        public async Task<IActionResult> OnPostEditPortAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to edit port with id ==> {PortId}",
                    UserId = user.Id
                });
                await _portService.UpdateAsync(new Terminal() { Id = PortId.Value, Name = PortName, CountryID = PortCountry, Type = PortType}, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("CreateQualityGrade")]
        public async Task<IActionResult> OnPostCreateQualityGradeAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to create new quality grade",
                    UserId = user.Id
                });
                //QualityGrade.CargoTypeId = string.IsNullOrEmpty(QGCargoType) ? QualityGrade.CargoTypeId : QGCargoType;
                QualityGrade.CargoTypeId = QualityGrade.CargoTypeId;
                var newQualityGrade = await _qGradeService.CreateAsync(QualityGrade, user.Id);
                return new JsonResult(new { newQualityGrade });
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }

        [PermissionAuthorize("EditQualityGrade")]
        public async Task<IActionResult> OnPostEditQualityGradeAsync()
        {
            var user = await _userMgmtService.GetUserAsync(User);
            try
            {
                await _auditTrailService.AddAuditTrailItemAsync(new AuditTrail
                {
                    AccessedModule = "SystemData Page",
                    ActivityDetail = $"User attempted to edit quality grade with id ==> {PortId}",
                    UserId = user.Id
                });
                //QualityGrade.CargoTypeId = string.IsNullOrEmpty(QGCargoType) ? QualityGrade.CargoTypeId : QGCargoType;
                QualityGrade.CargoTypeId = QualityGrade.CargoTypeId;
                await _qGradeService.UpdateAsync(QualityGrade, user.Id);
                return new JsonResult(new OkResult());
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }
        }
    }
}