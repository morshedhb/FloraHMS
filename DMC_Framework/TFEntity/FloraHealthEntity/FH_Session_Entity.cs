using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.FloraHealthEntity
{
    [Serializable]
    public class FH_Session_Entity
    {
        public int user_code { get; set; }
        public string login_branch_code { get; set; }
        public int CompanyID { get; set; }
        public dynamic userInfo { get; set; }

    }
}
