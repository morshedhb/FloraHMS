using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.FxTransactions
{
    public class VoucherData
    {
        public string ReferenceNo { get; set; } = "";
        public string LcTypeCode { get; set; } = "";
        public string ModuleType { get; set; } = "";
        public string Customer { get; set; } = "";
        public string AccountNo { get; set; } = "";
        public string CurrCode { get; set; } = "";
        public decimal Rate { get; set; }
        public decimal AmountFC { get; set; }
        public decimal AmountLCY { get; set; }
        public string BillNo { get; set; } = "";
        public string BillTypeCode { get; set; } = "";
        public int UserCode { get; set; }
        public string BranchCode { get; set; } = "";

    }
}
