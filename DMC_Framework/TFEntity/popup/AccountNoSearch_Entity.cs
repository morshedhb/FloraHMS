using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.popup
{
    public class AccountNoSearch_Entity
    {
        public string AccountNo { get; set; }
        public DateTime OpenDate { get; set; }
        public decimal Balance_tk { get; set; }
        public decimal Balance_fc { get; set; }

        public string Customer { get; set; }

        public string Module_forPopupLoadGrid { get; set; }
    }
}
