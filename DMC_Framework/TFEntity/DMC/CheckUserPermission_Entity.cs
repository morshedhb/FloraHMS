using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class CheckUserPermission_Entity
    {
        public string FormID { get; set; }
        public MySession mSession { get; set; }
        public FormMaster fMaster { get; set; }
    }
}
