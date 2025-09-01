using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.LC
{
  public class LcOpeningBTB_Ex_Entity
    {
        public string lc_no { get; set; }
        public string customer { get; set; }
        public string Deposit_accountno { get; set; }
        public int user_code { get; set; }
        public string lc_type { get; set; }
        public string applicant_bank_code { get; set; }
        public string applicant_bank_party_identifier_O51A { get; set; }
        public string applicant_bank_option_type_O51A { get; set; }
        public string Beneficiary { get; set; }
        public string beneficiary_acNo_M59 { get; set; }
        public int Tenor { get; set; }
        public string goods_O45A { get; set; }
        public DateTime tdate { get; set; }
        public DateTime shipment_date { get; set; }
        public int nagotiated_days { get; set; }
        public DateTime Expire_date { get; set; }
        public DateTime actual_expiry_date { get; set; }
        public string place_of_expiry_M31D { get; set; }
        public string CountryOrigin_Code { get; set; }
        public string Pershipment { get; set; }
        public string Transhipment { get; set; }
        public string transportation_to_O44B { get; set; }
        public string loading_on_board_O44A { get; set; }
        public string LCA_NO { get; set; }
        public string IRC_No { get; set; }
        public string Reim_Account { get; set; }
        public string Reim_Bank_code { get; set; }
        public string Reim_Bank_option_type_O53A { get; set; }
        public string reim_bank_name_address_O53 { get; set; }
        public string Remarks { get; set; }
        public string doc_required_O46A { get; set; }
        public string additional_condition_O47A { get; set; }
        public string status { get; set; }
        public string LC_Sector { get; set; }
        public string Source_of_Fund { get; set; }
        public string Branch_code { get; set; }
        public string imp_no { get; set; }
        public string Advising_bank_name_addr { get; set; }
        public string avd_bank_option_type_O57A { get; set; }
        public string adv_bank_party_identity_O57A { get; set; }
        public string Adv_bank_bic_O57A { get; set; }
        public string adv_bank_name_address_O57A { get; set; }
        public string adv_bank_location_O57A { get; set; }
        public string control_no { get; set; }
        public DateTime change_status_dt { get; set; }
        public string other_brYN { get; set; }
        public int Insurance_ID { get; set; }
        public string steamer_air_truck { get; set; }
        public string b_reg_no { get; set; }
        public string cfr_other { get; set; }
        public string CH_Confirmation { get; set; }
        public string applicant_bank { get; set; }
        public string lc_mode { get; set; }
        public string lc_payment_mode { get; set; }
        public string cover_note_no { get; set; }
        public string confirmation_instruction_M49 { get; set; }
        public string commodity_code { get; set; }
        public string port_of_loading_044E { get; set; }
        public string port_of_discharge_044F { get; set; }
        public string CountryOrigin { get; set; }
        public string Tenor_detail { get; set; }
        public string Govt_YN { get; set; }
        public decimal bin_no { get; set; }
        public string des_country_code { get; set; }
        public string org_country_code { get; set; }
        public string place_of_expiry_code { get; set; }
        public string incoterm_code { get; set; }
        public string import_type { get; set; }
        public string import_comm_type { get; set; }
        public string type_of_lc { get; set; }
        public string bank_refno { get; set; }
        public decimal lcaf_no { get; set; }
        public string sub_head_name { get; set; }
        public string sub_head_addr { get; set; }
        public decimal rm_code { get; set; }
        public decimal monitor_rm_code { get; set; }
        public decimal customer_limit { get; set; }
        public decimal curr_balance { get; set; }
        public string Area_Code { get; set; }
        public string EXP_RegNo { get; set; }
        public decimal Credit_Limit { get; set; }
        public decimal Utilize_Limit { get; set; }
        public string Approval_Auth { get; set; }
        public string BOI_Reg { get; set; }
        public string BWareHouse { get; set; }


        /*Benificiary Find Customer Account*/
        public string Non_Cus_ID { get; set; }
        public string Non_Cus_Name { get; set; }
        public string Address { get; set; }
        public string Phone_No { get; set; }
        public string Email { get; set; }
        public string Contract_Person { get; set; }


        /*Insurence Company*/

        public string address { get; set; }
        public string Company { get; set; }
        public string Phone { get; set; }
        public string Fax_No { get; set; }


        /*Issuing Bank Branch List*/

        public string Bank_name { get; set; }
        public string bank_code { get; set; }
        public string zone_code { get; set; }

        /*Advise Bank Location*/
        public string BANK_NAME { get; set; }
        public string Bank_code { get; set; }
        public string Bank_Address { get; set; }
        public string COUNTRY { get; set; }

        /*IRC No*/
        public string irc_no { get; set; }


        /*Item Details*/
        public string slno { get; set; }
        public decimal quantity { get; set; }
        public string HS_code { get; set; }
        public string operation_type { get; set; }
        public string measuring_unit { get; set; }
        public decimal amount { get; set; }
        public string decription { get; set; }
        public decimal unit_price { get; set; }
        public string org_country { get; set; }

      /*******Relationship Manager******/

        public string rm_id { get; set; }
        public string rm_name { get; set; }
        public string present_adds { get; set; }
        public string present_dist { get; set; }
        public string father_name { get; set; }
        public string mother_name { get; set; }

      /*********************************************/
        public decimal bal_fc { set; get; }
      
    }
}
