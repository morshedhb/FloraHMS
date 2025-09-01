using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.GB_Entities
{
    [Serializable]
    public class Gb_Session_Entity
    {
		//public int user_code { get; set; }
		//public string login_id { get; set; } = "";
		//public string user_branch_code { get; set; }
		//public string login_branch_code { get; set; }

		public int user_code { get; set; }
		//public string login_id { get; set; } = "";
		//public string user_branch_code { get; set; }
		public string login_branch_code { get; set; }
		public int BankCompanyID { get; set; }
		public string RoleBansedYn { get; set; }
		public string Accformatcode { get; set; }
		public double SanctionAutPower { get; set; }


	}
}
