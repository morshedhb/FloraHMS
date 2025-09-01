using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity
{
    public class UserRoleEntity
    {
        public DateTime iDate { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int UserCode { get; set; }
        public int Status { get; set; }
        public string Role_Type { get; set; }

    }
}
