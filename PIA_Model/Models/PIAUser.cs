using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class PIAUser : IdentityUser
    {
        public string Name { get; set; }
        public string EmployeeId { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string InstitutionCode { get; set; }
        public string CreatedBy { get; set; }
        public string LastModifiedBy { get; set; }
        public bool IsActive { get; set; }
        public bool IsInternalUser { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime LastDateModified { get; set; }

        public virtual ICollection<PIAUserClaim> Claims { get; set; }
        public virtual ICollection<PIAUserLogin> Logins { get; set; }
        public virtual ICollection<PIAUserToken> Tokens { get; set; }
        public virtual ICollection<PIAUserRole> UserRoles { get; set; }
    }

    public class PIARole : IdentityRole
    {
        public PIARole() : base() { }
        public PIARole(string roleName) : base(roleName) { }

        public string CreatedBy { get; set; }
        public bool InWorkflow { get; set; }
        public bool ExternalOnly { get; set; }
        public string ParentId { get; set; }
        //public string ChildId { get; set; }
        public DateTime DateCreated { get; set; }
        public string Description { get; set; }

        public virtual ICollection<PIAUserRole> UserRoles { get; set; }
        public virtual ICollection<PIARoleClaim> RoleClaims { get; set; }
        public virtual ICollection<PIAWorkFlow> PIAWorkFlows { get; set; }
        public virtual ICollection<PIARolePermission> PIARolePermissions { get; set; }
    }

    public class PIAPermission
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SEQ_ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? MaxLevel { get; set; }
        public bool Actionable { get; set; }
        public bool IsWorkflowActivated { get; set; }

        public virtual ICollection<PIARolePermission> PIARolePermissions { get; set; }
        public virtual ICollection<PIAWorkFlow> PIAWorkFlows { get; set; }
    }

    public class PIAWorkFlow
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SEQ_ID { get; set; }
        [ForeignKey("Role")]
        public string RoleId { get; set; }
        [ForeignKey("Permission")]
        public int PermissionId { get; set; }
        public string Name { get; set; }
        public int LevelNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }

        public virtual PIARole Role { get; set; }
        public virtual PIAPermission Permission { get; set; }
        public virtual ICollection<ProcessFlow> ProcessFlows { get; set; }
    }

    public class ProcessFlow
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SEQ_ID { get; set; }
        [ForeignKey("WorkFlow")]
        public int WorkFlowId { get; set; }
        public string CaseId { get; set; }
        public string UserId { get; set; }
        public bool IsOpen { get; set; }
        public string Subject { get; set; }
        public string Comment { get; set; }
        public string FileLocation { get; set; }
        public DateTime DateAndTime { get; set; }

        public virtual PIAWorkFlow WorkFlow { get; set; }
    }

    public class PIARolePermission
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SEQ_ID { get; set; }
        [ForeignKey("Role")]
        public string RoleId { get; set; }
        [ForeignKey("Permission")]
        public int PermissionId { get; set; }

        public virtual PIARole Role { get; set; }
        public virtual PIAPermission Permission { get; set; }
    }

    public class PIAUserRole : IdentityUserRole<string>
    {
        public virtual PIAUser User { get; set; }
        public virtual PIARole Role { get; set; }
    }

    public class PIAUserClaim : IdentityUserClaim<string>
    {
        public virtual PIAUser User { get; set; }
    }

    public class PIAUserLogin : IdentityUserLogin<string>
    {
        public virtual PIAUser User { get; set; }
    }

    public class PIARoleClaim : IdentityRoleClaim<string>
    {
        public virtual PIARole Role { get; set; }
    }

    public class PIAUserToken : IdentityUserToken<string>
    {
        public virtual PIAUser User { get; set; }
    }
}
