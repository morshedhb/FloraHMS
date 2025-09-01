using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
 public class ImportShippingGuaranteeEntity
    {
     public string Branch_code { set; get; }
     public string SG_no { set; get; }
     public int user_code { set; get; }
     public string lc_type_code { set; get; }
     public DateTime Date_Issued { set; get; }
     public string lc_no { set; get; }
     public string customer { set; get; }
     public decimal Amount_fc { set; get; }
     public string curr_code { set; get; }
     public decimal BC_SELLING_Rate { set; get; }
     public decimal Amount { set; get; }
     public string steamer { set; get; }
     public string Remarks { set; get; }
     public string fixedYN { set; get; }
     public decimal SG_comm_percentage { set; get; }
     public decimal SG_Comm { set; get; }
     public decimal margin_percentage { set; get; }
     public decimal margin { set; get; }
     public string pad_abp_no { set; get; }
     public DateTime date_redeemed { set; get; }
     public string marginbatchno { set; get; }
     public string chargebatchno { set; get; }
     public string status { set; get; }
     public DateTime change_status_dt { set; get; }
     public string completedYN { set; get; }
     public string retire_link_acno { set; get; }
     public string margin_generatedYN { set; get; }
     public string toleranceYN { set; get; }
     public string other_brYN { set; get; }
     public decimal rm_code { set; get; }
     public decimal monitor_rm_code { set; get; }
     public string ad_code { set; get; }
     public DateTime Server_Date { set; get; }
     public string D_DocYN { get; set; }
     /*>>>>>>>>>>>>>>LinkAccountNo<<<<<<<<<<<<<<<<<<*/
     public string accountno { set; get; }
    // public string curr_code { set; get; }
     public DateTime opend { set; get; }
     public string Bal_tk { set; get; }
     public string bal_fc { set; get; }
     public string glhead { set; get; }

     /*>>>>>>>>>>>>>>>>>>RelationShipManagerPopup>>>>>>>>>>>>>>>>>>>>*/
     public string rm_id { set; get; }
     public string present_adds { set; get; }
     public string present_dist { set; get; }
     public string father_name { set; get; }
     public string mother_name { set; get; }

     /*>>>>>>>>>>>>>>>>>>>>>>>>Gl Sub<<<<<<<<<<<<<<<*/
     public string sub_head_name { set; get; }
     public string sub_head_addr { set; get; }
     /*>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>*/
     public string LC_No { set; get; }
     public DateTime serverdate { set; get; }
     public string LCPAD { set; get; }
     public string branch_code { set; get; }

     public decimal lc_margin { set; get; }

     public decimal sg_aditional_margin_per { set; get; }

     public string AmountBalance { set; get; }
     public string LC_PAD { set; get; }

     #region Non AD Branch

     public string non_ad_YN { get; set; }
     public string trn_Assign_Branch { get; set; }
     #endregion

     //Added by hira date:26.06.2018
     public DateTime edit_date { set; get; }
     public int edit_user { set; get; }
    }
}
