using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PIA_Model.Helper;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<PIAUser> _userManager;
        private readonly RoleManager<PIARole> _roleManager;
        private IInstitutionRepo _instRepo;

        public UserManagementService(UserManager<PIAUser> userManager, RoleManager<PIARole> roleManager, IInstitutionRepo instRepo)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _instRepo = instRepo;
        }

        public IQueryable<PIAUser> GetAllUsers()
        {
            return _userManager.Users;
        }

        public bool DoesItemExist(int id) => throw new ArgumentException();

        public bool DoesItemExist(string id) => GetAllUsers().Any(x => x.Id == id);

        public async Task<PIAUser> GetUserAsync(ClaimsPrincipal User) => (await _userManager.GetUserAsync(User));
        public async Task<PIAUser> GetUserByUsernameAsync(string username) => (await _userManager.FindByNameAsync(username));

        public async Task<List<string>> GetUserRoleNamesAsync(PIAUser user) => ((await _userManager.GetRolesAsync(user)).ToList());

        public async Task<PIAUser> GetUserByIdAsync(string userId) => (await _userManager.FindByIdAsync(userId));

        public async Task<string> GetUserGroupParentNameAsync(PIAUser user) 
        {
            var allUserRoleNames = await GetUserRoleNamesAsync(user);
            foreach (var roleName in allUserRoleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role.InWorkflow)
                {
                    if(role.ParentId != null)
                    {
                        return (await _roleManager.FindByIdAsync(role.ParentId)).Name;
                    }
                }
            }
            return null;
        }

        public async Task<bool> IsUserInOilPIAAsync(PIAUser user)
        {
            var institution = await _instRepo.GetAll().Include(x => x.InstitutionType).FirstOrDefaultAsync(x => x.InstitutionCode == user.InstitutionCode);
            return institution.InstitutionType.Name == "Oil-Based PIA";
        }

        public async Task<bool> IsUserInOilPIAAsync(ClaimsPrincipal User)
        {
            var user = await GetUserAsync(User);
            var institution = await _instRepo.GetAll().Include(x => x.InstitutionType).FirstOrDefaultAsync(x => x.InstitutionCode == user.InstitutionCode);
            return institution.InstitutionType.Name == "Oil-Based PIA";
        }
        
        public async Task<string> GetUserGroupChildNameAsync(PIAUser user) 
        {
            var allUserRoleNames = await GetUserRoleNamesAsync(user);
            foreach (var roleName in allUserRoleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role.InWorkflow)
                {
                    var expectedRole = await _roleManager.Roles.FirstOrDefaultAsync(x => x.ParentId == role.Id);
                    return expectedRole == null ? null : expectedRole.Name;
                }
            }
            return null;
        }

        public async Task<string> GetUserWorkflowRoleNameAsync(PIAUser user)
        {
            var allUserRoleNames = await GetUserRoleNamesAsync(user);
            foreach (var roleName in allUserRoleNames)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role.InWorkflow)
                {
                    return role.Name;
                }
            }
            return null;
        }

        public async Task<bool> IsUserInstitutionActive(PIAUser user)
        {
            var institution = await _instRepo.Find(user.InstitutionCode);
            return institution.IsActive;
        }

        public async Task<List<PIAUser>> GetUsersInRoleAsync(string roleName) => (await _userManager.GetUsersInRoleAsync(roleName)).ToList();

        public async Task<List<PIAUser>> GetUsersInRoleWithinInstitutionAsync(string roleName, string instCode) => (await _userManager.GetUsersInRoleAsync(roleName)).Where(x => x.InstitutionCode == instCode).ToList();

        public async Task<IdentityResult> CreateUserAsync(PIAUser user, string employeeId, string title, string username, string email,
                                                            string phoneNumber, string name, string institutionCode, bool isInternalUser)
        {
            var InternalUser = new PIAUser
            {
                EmployeeId = employeeId,
                Title = title,
                UserName = username,
                Email = email,
                PhoneNumber = phoneNumber,
                Name = name,
                InstitutionCode = institutionCode,
                CreatedBy = user.Id,
                DateCreated = DateTime.Now,
                IsActive = true,
                IsInternalUser = isInternalUser,
                EmailConfirmed = true
            };

            return (isInternalUser && user.IsInternalUser) ? await _userManager.CreateAsync(InternalUser) : await _userManager.CreateAsync(InternalUser, "Greenchild$01");
        }

        public async Task<string> GeneratePasswordResetTokenAsync(PIAUser user)
        {
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            return code;
        }

        public async Task<List<PIAUser>> GetInspectionAgentsForSpecifiedInstitutionAsync(string institutionCode, string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            if (role == null) return null;
            var usersInInspectionAgentRole = await _userManager.Users.Include(b => b.UserRoles).Where(x => x.InstitutionCode == institutionCode && x.UserRoles.Any(a => a.RoleId == role.Id)).ToListAsync();
            //List<PIAUser> usersInInspectionAgentRole = new List<PIAUser>();
            //foreach(var instUser in allInstitutionUsers)
            //{
            //    if (await _userManager.IsInRoleAsync(instUser, roleName))
            //        usersInInspectionAgentRole.Add(instUser);
            //}
            return usersInInspectionAgentRole;
        }

        public async Task<bool> IsUserADOCUMENTATIONMANAGER(PIAUser user)
        {
            return await _userManager.IsInRoleAsync(user, "DOCUMENTATION MANAGER");
        }



        //public async Task<IdentityResult> CreateExternalUserAsync(string password, string employeeId, string title, string username, string email, string phoneNumber, string name, string institutionCode,
        //                                    string createdBy, bool isInternalUser)
        //{
        //    var InternalUser = new PIAUser
        //    {
        //        EmployeeId = employeeId,
        //        Title = title,
        //        UserName = username,
        //        Email = email,
        //        PhoneNumber = phoneNumber,
        //        Name = name,
        //        InstitutionCode = institutionCode,
        //        CreatedBy = createdBy,
        //        DateCreated = DateTime.Now,
        //        IsActive = true,
        //        IsInternalUser = isInternalUser
        //    };

        //    return await _userManager.CreateAsync(InternalUser, password);
        //}
        
    }
}
