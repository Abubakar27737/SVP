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
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Services.PermissionsHelper;

namespace PIA_Portal.Areas.Identity.Pages.Account.RolesPermissionMgmt
{
    [PermissionAuthorize("CreateUsers")]
    public class UserToRoleModel : PageModel
    {
        private readonly UserManager<PIAUser> _userManager;
        private readonly RoleManager<PIARole> _roleManager;
        private readonly PIADbContext _context;

        public UserToRoleModel(UserManager<PIAUser> userManager, RoleManager<PIARole> roleManager, PIADbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public IList<PIARole> AllRoles { get; set; }
        public IList<PIAUser> AllUsers { get; set; }
        [BindProperty]
        public string RoleSelected { get; set; }
        public string UserType { get; set; }
        public IList<PIARole> RolesInUser { get; set; }
        public IList<PIAUser> UsersInRole { get; set; }
        [BindProperty]
        public string ChoosenUser { get; set; }
        public int RemovedPermissionId { get; set; }

        public async Task OnGetAsync(string userid = null)
        {            
            var user = await _userManager.GetUserAsync(User);
            AllUsers = await _context.Users.ToListAsync();
            AllRoles = await _roleManager.Roles.ToListAsync();

            var firstuser = new PIAUser();
            if (!string.IsNullOrWhiteSpace(userid))
                firstuser = AllUsers.FirstOrDefault(x => x.Id == userid);
            else
                firstuser = AllUsers.FirstOrDefault();
            var firstrole = AllRoles.FirstOrDefault();
            ViewData["RoleSelected"] = new SelectList(AllRoles, "Id", "Name", firstrole);
            ViewData["ChoosenUser"] = new SelectList(AllUsers, "Id", "Name", firstuser);
            RolesInUser = await _context.UserRoles.Include(x => x.Role).Where(c => c.UserId == firstuser.Id).Select(c => c.Role).ToListAsync();
            UsersInRole = await _context.UserRoles.Include(x => x.User).Where(c => c.RoleId == firstrole.Id).Select(c => c.User).ToListAsync();
            if (user.IsInternalUser && !User.IsInRole("CBN ISMD ADMIN USER"))
            {
                var ISMDRole = _roleManager.Roles.Where(x => x.Name == "CBN ISMD ADMIN USER").ToList();
                var cbnAdminRole = _roleManager.Roles.FirstOrDefault(x => x.Name == "CBN ADMIN USER"); //prevent user from giving a role of his own hierarchy to another user
                var inaccessibleRoles = ISMDRole.Append(cbnAdminRole);
                var usersInISMDRole = await _userManager.GetUsersInRoleAsync("CBN ISMD ADMIN USER");
                ViewData["RoleSelected"] = new SelectList(AllRoles.Except(inaccessibleRoles), "Id", "Name", firstrole);
                ViewData["ChoosenUser"] = new SelectList(AllUsers.Except(usersInISMDRole), "Id", "Name", firstuser);
            }
            else if (!user.IsInternalUser)
            {
                var externalAdminRole = _roleManager.Roles.Where(x => x.Name == "EXTERNAL ADMIN USER"); //prevent user from giving a role of his own hierarchy to another user
                var role = _roleManager.Roles.FirstOrDefault(x => x.Name == "FI USER");
                ViewData["RoleSelected"] = User.IsInRole("FI ADMIN USER")? new SelectList(new List<PIARole> { role }, "Id", "Name", firstrole)
                    : new SelectList(AllRoles.Where(x => x.ExternalOnly).Except(externalAdminRole), "Id", "Name", firstrole);
                ViewData["ChoosenUser"] = new SelectList(AllUsers.Where(x => x.InstitutionCode == user.InstitutionCode), "Id", "Name", firstuser);
                RolesInUser = string.IsNullOrWhiteSpace(userid) ? await _context.UserRoles.Include(x => x.Role).Where(c => c.UserId == AllUsers.FirstOrDefault(x => x.InstitutionCode == user.InstitutionCode).Id).Select(c => c.Role).ToListAsync() : null; //Take userid having a value as a new user being assigned a role
                UsersInRole = _context.UserRoles.Include(x => x.User).Where(c => c.RoleId == AllRoles.Where(x => x.ExternalOnly).Except(externalAdminRole).FirstOrDefault().Id && c.User.InstitutionCode == user.InstitutionCode).Select(c => c.User).ToList();
            }
        }

        public async Task<JsonResult> OnGetUserRolesAsync(string IdOfUser)
        {
            RolesInUser = await _context.UserRoles.Include(x => x.Role).Where(c => c.UserId == IdOfUser).Select(c => c.Role).ToListAsync();
            return new JsonResult(RolesInUser);
        }

        public async Task<JsonResult> OnGetRolesUserAsync(string IdOfRole)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user.IsInternalUser)
            { 
                UsersInRole = await _context.UserRoles.Include(x => x.User).Where(c => c.RoleId == IdOfRole).Select(c => c.User).ToListAsync();
            }
            else 
            { 
                UsersInRole = await _context.UserRoles.Include(x => x.User).Where(c => c.RoleId == IdOfRole && c.User.InstitutionCode == user.InstitutionCode).Select(c => c.User).ToListAsync();
            }
            return new JsonResult(UsersInRole);
        }

        public JsonResult OnPostAddRoleToUser()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    PIAUserRole obj = JsonConvert.DeserializeObject<PIAUserRole>(requestBody);
                    if (obj != null)
                    {
                        PIAUserRole NewUserRole = new PIAUserRole { RoleId = obj.RoleId, UserId = obj.UserId };
                        if (!RoleExistInUser(NewUserRole))
                        {
                            _context.UserRoles.Add(NewUserRole);
                            _context.SaveChanges();
                            var role = _context.Roles.Find(obj.RoleId);
                            if (role != null)
                            {
                                return new JsonResult(new { dd = role.Name, ee = role.Description, ff = role.Id, gg = "success" });
                            }
                        }
                    }
                }
            }
            return new JsonResult(new { dd = "An Error Occurred", gg = "error" });
        }

        //Once the X button beside a user is clicked, a modal should pop-up containing a hidden RemovedUserId field should be added to it and it should display a confirmation message withe yes/no buttons
        public async Task<JsonResult> OnPostRemoveUserFromRoleAsync()
        {
            MemoryStream stream = new MemoryStream();
            Request.Body.CopyTo(stream);
            stream.Position = 0;
            using (StreamReader reader = new StreamReader(stream))
            {
                string requestBody = reader.ReadToEnd();
                if (requestBody.Length > 0)
                {
                    PIAUserRole obj = JsonConvert.DeserializeObject<PIAUserRole>(requestBody);
                    if (obj != null)
                    {
                        PIAUserRole UserRoleToBeRemoved = _context.UserRoles.Include(a => a.User).Include(a => a.Role).FirstOrDefault(a => a.RoleId == obj.RoleId && a.UserId == obj.UserId);
                        //_context.UserRoles.Remove(UserRoleToBeRemoved);
                        await _userManager.RemoveFromRoleAsync(UserRoleToBeRemoved.User, UserRoleToBeRemoved.Role.Name);
                        //await _userManager.UpdateAsync(UserRoleToBeRemoved.User);
                        return new JsonResult(new { dd = "Success" });
                    }
                }
            }
            return new JsonResult(new { dd = "An Error Occurred" });
        }

        bool RoleExistInUser(PIAUserRole currentUserRole)
        {
            bool result = _context.UserRoles.Any(t => t.UserId == currentUserRole.UserId && t.RoleId == currentUserRole.RoleId);
            return result;
        }
    }
}
