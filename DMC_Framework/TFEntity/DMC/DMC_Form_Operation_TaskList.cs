using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    public class DMC_Form_Operation_TaskList
    {
        public string TaskID { get; set; }
        public string sp_name { get; set; }
        public string rollbackYN { get; set; } = "N"; // if error on this task, then Fulll operation will stop and rollbank all changes.
        public int executionOrder { get; set; }

        public string vCode { get; set; }
        public string vMsg { get; set; }

    }
}
