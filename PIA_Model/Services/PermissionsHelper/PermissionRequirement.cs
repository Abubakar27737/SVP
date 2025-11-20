using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Services.PermissionsHelper
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Name { get; private set; }

        public PermissionRequirement(string name)
        {
            Name = name;
        }
    }
}
