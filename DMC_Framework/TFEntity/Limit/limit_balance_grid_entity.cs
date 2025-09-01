using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.Limit
{
    public class limit_balance_grid_entity
    {
        public string LimitId { get; set; }
        public decimal CustomerLimit { get; set; }
        public decimal AccountUseAmt { get; set; }
        public decimal LogicalBalance { get; set; }
        public decimal BalnaceFinal { get; set; }
        public string Customer { get; set; }
        public string CustomerName { get; set; }
        public string RefLimitId { get; set; }
        public string MainLimitId { get; set; }
        public string AtypeCode { get; set; }
        public string RefAtypeCode { get; set; }
        public string MainAtypeCode { get; set; }
        public string FundedYN { get; set; }
        public string RevolvingYN { get; set; }
        public DateTime Expire_Date { get; set; }
        public int extra_expire_days { get; set; }
        public string PassYN { get; set; }
        public decimal SwapIn { get; set; }
        public decimal SwapOut { get; set; }
        public decimal TransferIn { get; set; }
        public decimal TransferOut { get; set; }
        public decimal BalanceFlat { get; set; }
        public decimal ModifiedCustomerLimit { get; set; }
        public string Remarks { get; set; }
    }
}
