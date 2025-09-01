using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
	[Serializable]

	public class FormVoucherList
    {
        public string FormID { get; set; }
        public string operation_Type { get; set; }
        public int Status { get; set; }
        public string Show_In_Tab_YN { get; set; } = "N";
        public string operation_name { get; set; }

    }
}
