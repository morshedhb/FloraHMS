using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TFEntity.DMC
{
    [Serializable]
    public class DMC_SacntionScreening
    {
        public DataTable Screening_Result { get; set; } = new DataTable();
        public Int64 RefId { get; set; }
        public string Name { get; set; } = "";
        public string MatchName { get; set; } = "";
        public string Address { get; set; } = "";
        public string MatchAddress { get; set; } = "";
        public string Type { get; set; } = "";
        public string Programs { get; set; } = "";
        public string List { get; set; } = "";
        public decimal Score { get; set; }
        public string WatchListName { get; set; } = "";
        public string vCode { get; set; } = "";
        public string vMsg { get; set; } = "";


    
    }
}
