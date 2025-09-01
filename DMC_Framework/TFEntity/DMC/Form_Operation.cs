using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    [Serializable]
    public class Form_Operation
    {
        public string FormID { get; set; }
        public string FormOperation { get; set; }
        public string sp_name { get; set; }
        public List<DMC_Form_Operation_TaskList> TaskList { get; set; } = new List<DMC_Form_Operation_TaskList>();
    }
}
