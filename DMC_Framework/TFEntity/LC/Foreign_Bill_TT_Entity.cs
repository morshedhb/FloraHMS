using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
   public class Foreign_Bill_TT_Entity
    {
       public string FBTT_No { get; set; }
        public DateTime opend_dt { get; set; }
        public string Master_lc_no { get; set; }
        public string master_lc_importer_name { get; set; }
        public string name_add_open_bank { get; set; }
        public string customer { get; set; }
        public string curr_code { get; set; }
        public decimal fe_rate { get; set; }
        public decimal amount_fc { get; set; }
        public decimal amount_local { get; set; }
        public string bill_exchange { get; set; }
        public string bill_lading_awb { get; set; }
        public string invoice { get; set; }
        public string other { get; set; }
        public string Branch_code { get; set; }
        public int user_code { get; set; }
        public string name_collecting_bank { get; set; }
        public string reim_bank_code { get; set; }
        public string name_reimburse_bank { get; set; }
        public string remarks { get; set; }
        public string Bill_Status { get; set; }
        public DateTime date_of_acceptance { get; set; }
        public DateTime date_of_maturity { get; set; }
        public string nostro_ac { get; set; }
        public string bank_code { get; set; }
        public string IRM_No { get; set; }
        public decimal IRM_amount { get; set; }
        public DateTime mServerDate { get; set; }
        public int florabankId { get; set; }
        public DateTime edit_date { set; get; }
        public int edit_user { set; get; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }
        public string status { get; set; }
        public DateTime change_status_dt { get; set; }
        public string controlNo { get; set; }
        public string AdCode { get; set; }

        public List<Foreign_Bill_TT_Detail_Entity> FBTT_Detail_List { get; set; }

        public DataTable FBTT_Detail_DT { get; set; }


        /*Added by hira date :17.02.2020*/
        public string Doc_NO { set; get; }

    }
}
