using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.API
{
	[Serializable]

	public class form_api_operation
    {
        public string api_id { get; set; }
        public string FormID { get; set; }
        public string op_name { get; set; }
        public string sp_name { get; set; }
        public string db_name { get; set; }
        public int status { get; set; }
        public DateTime tsys_date { get; set; }
        public string op_type { get; set; }

    }
}
