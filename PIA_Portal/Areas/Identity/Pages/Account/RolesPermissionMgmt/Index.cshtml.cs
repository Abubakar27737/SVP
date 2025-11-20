using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PIA_Model.Contexts;
using PIA_Model.Models;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Areas.Identity.Pages.Account.RolesPermissionMgmt
{
    [PermissionAuthorize("ConfigureRolePermissionMatrix")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<PIAUser> _userManager;
        private readonly RoleManager<PIARole> _roleManager;
        private readonly PIADbContext _context;

        public IndexModel(UserManager<PIAUser> userManager, RoleManager<PIARole> roleManager, PIADbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IList<PIARole> AllRoles { get; set; }
        public IList<PIAPermission> AllPermissions { get; set; }
        [BindProperty]
        public string RoleName { get; set; }
        [BindProperty]
        public string RoleDescription { get; set; }
        [BindProperty]
        public bool IsInWorkflow { get; set; }
        [BindProperty]
        public bool IsExternalOnly { get; set; }
        [BindProperty]
        public string RoleParentId { get; set; }
        [BindProperty]
        public string RoleSelected { get; set; }
        public string UserType { get; set; }
        public IList<PIAPermission> PermissionsInRole { get; set; }
        public IList<PIAUser> UsersInRole { get; set; }
        [BindProperty]
        public int ChoosenPermission { get; set; }
        public int RemovedPermissionId { get; set; }

        public async Task OnGetAsync()
        {
            AllPermissions = await _context.PIAPermission.ToListAsync();
            AllRoles = await _roleManager.Roles.ToListAsync();

            var role = await _roleManager.Roles.FirstOrDefaultAsync();
            ViewData["RoleSelected"] = new SelectList((await _roleManager.Roles.ToListAsync()), "Id", "Name", role);
            ViewData["RolesInWorkflow"] = new SelectList((await _roleManager.Roles.Where(x => x.InWorkflow).ToListAsync()), "Id", "Name");
            //RoleName = (await _roleManager.FindByIdAsync(roleId)).Name;
            PermissionsInRole = await _context.PIARolePermission.Include(x => x.Permission).Where(c => c.RoleId == role.Id).Select(c => c.Permission).ToListAsync();
            //UsersInRole = await _userManager.GetUsersInRoleAsync(RoleName);
            ViewData["ChoosenPermission"] = new SelectList(_context.PIAPermission, "SEQ_ID", "Name");
        }

        public async Task<JsonResult> OnGetRolePermissionsAsync(string IdOfRole)
        {
            PermissionsInRole = await _context.PIARolePermission.Include(x => x.Permission).Where(c => c.RoleId == IdOfRole).Select(c => c.Permission).ToListAsync();
            return new JsonResult(PermissionsInRole);
        }

        public async Task<JsonResult> OnGetRoleNEPermissionsAsync(string IdOfRole)
        {
            PermissionsInRole = await _context.PIARolePermission.Include(x => x.Permission).Where(c => c.RoleId == IdOfRole).Select(c => c.Permission).ToListAsync();
            var PermissionNotYetInRole = _context.PIAPermission.Except(PermissionsInRole);
            return new JsonResult(PermissionNotYetInRole);
        }

        public JsonResult OnPostAddPermissionToRole()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    PIARolePermission obj = JsonConvert.DeserializeObject<PIARolePermission>(requestBody);
                    if (obj != null)
                    {
                        PIARolePermission NewRolePermission = new PIARolePermission { RoleId = obj.RoleId, PermissionId = obj.PermissionId };
                        if (!RoleExistInPermission(NewRolePermission))
                        {
                            _context.PIARolePermission.Add(NewRolePermission);
                            _context.SaveChanges();

                            var perm = _context.PIAPermission.Find(obj.PermissionId);
                            if (perm != null)
                            {
                                return new JsonResult(new { dd = perm.Name, ee = perm.Description, ff = perm.SEQ_ID.ToString(), gg = "success" });
                            }
                        }
                    }
                }
            }
            return new JsonResult(new { dd = "An Error Occurred" });
        }

        //Once the X button beside a user is clicked, a modal should pop-up containing a hidden RemovedUserId field should be added to it and it should display a confirmation message withe yes/no buttons
        public JsonResult OnPostRemovePermissionFromRole()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    PIARolePermission obj = JsonConvert.DeserializeObject<PIARolePermission>(requestBody);
                    if (obj != null)
                    {
                        PIARolePermission RolePermissionToBeRemoved = _context.PIARolePermission.FirstOrDefault(a => a.RoleId == obj.RoleId && a.PermissionId == obj.PermissionId);
                        _context.PIARolePermission.Remove(RolePermissionToBeRemoved);
                        _context.SaveChanges();

                        return new JsonResult(new { dd = "Success" });
                    }
                }
            }
            return new JsonResult(new { dd = "An Error Occurred" });
        }

        public async Task<JsonResult> OnPostCreateRoleAsync()
        {
            IdentityResult IR = new IdentityResult();
            if (!await _roleManager.RoleExistsAsync(RoleName))
            {
                PIARole NewRole = new PIARole(RoleName) { Description = RoleDescription, InWorkflow = IsInWorkflow, ParentId = RoleParentId, ExternalOnly = IsExternalOnly };
                NewRole.DateCreated = DateTime.Now;
                NewRole.CreatedBy = (await _userManager.GetUserAsync(User)).Id;
                IR = await _roleManager.CreateAsync(NewRole);
            }
            return new JsonResult(IR);
        }

        bool RoleExistInPermission(PIARolePermission currentRolePermission)
        {
            bool result = _context.PIARolePermission.Any(t => t.PermissionId == currentRolePermission.PermissionId && t.RoleId == currentRolePermission.RoleId);
            return result;
        }
    }
}
