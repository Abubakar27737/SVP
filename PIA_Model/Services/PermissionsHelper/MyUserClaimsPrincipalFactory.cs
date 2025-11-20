//using Microsoft.AspNetCore.Identity;
//using Microsoft.Extensions.Options;
//using PIA_Model.Models;
//using System;
//using System.Collections.Generic;
//using System.Security.Claims;
//using System.Linq;
//using System.Threading.Tasks;

//namespace PIA_Model.Services.PermissionsHelper
//{
//    public class MyUserClaimsPrincipalFactory : UserClaimsPrincipalFactory  <PIAUser>
//    {
//        public MyUserClaimsPrincipalFactory(UserManager<PIAUser> userManager, IOptions<IdentityOptions> optionsAccessor)
//                : base(userManager, optionsAccessor)
//        {
//        }
//        public override async Task<ClaimsPrincipal> CreateAsync(PIAUser user)
//        {
//            var claimsPrincipal = await base.CreateAsync(user);
//            claimsPrincipal.Identities.FirstOrDefault().AddClaim(new Claim("GuyName", "dd"));
//            return claimsPrincipal;
//        }
//        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(PIAUser user)
//        {
//            var identity = await base.GenerateClaimsAsync(user);
//            identity.AddClaim(new Claim("GuyName", user.Name ?? "[Click to edit profile]"));
//            return identity;
//        }
//    }
//}
