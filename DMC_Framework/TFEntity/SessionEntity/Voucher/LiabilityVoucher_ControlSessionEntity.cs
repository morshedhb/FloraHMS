using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.SessionEntity.Voucher
{
    public class LiabilityVoucher_ControlSessionEntity
    {
        public string Token { get; set; }
        public string MenuID { get; set; }
        public string lcNo { get; set; }
        public string BillNo { get; set; }
        public string Module { get; set; }
        public string LcTypeCode { get; set; }
        public string rptType { get; set; }
        public string batchNumber { get; set; }
        public DateTime mserverdate { get; set; }
        public string pub_bank_id { get; set; }
        public string refNum { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string ActionType { get; set; }
        public string OperationType { get; set; }

    }
}
