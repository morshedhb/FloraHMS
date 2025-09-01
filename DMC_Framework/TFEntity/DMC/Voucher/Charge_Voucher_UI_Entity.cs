using System;
using System.Collections.Generic;
using System.Text;

namespace TFEntity.DMC.Voucher
{
    public class Charge_Voucher_UI_Entity
    {
        public bool isSelected { get; set; } = false;
        public string Account_Name { get; set; } = "";
        public string dr_cr { get; set; } = "";

        //public string FCYN { get; set; } = "N";
        public string amount_local_string
        {
            get
            {
                return Convert.ToString(this.amount_local);
            }
            set
            {
                try
                {
                    this.amount_local = Convert.ToDecimal(value);

                    try
                    {
                        if (fcyn == "Y")
                        {
                            if (this.rate > 0)
                            {
                                amount_fc = decimal.Round(amount_local / rate, 4, MidpointRounding.AwayFromZero);
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                }
                catch (Exception ex)
                {
                    this.amount_local = 0;
                }
            }
        }
        public decimal amount_local { get; set; } = 0;

        public decimal amount_fc { get; set; }
        public string amount_fc_string
        {
            get
            {
                return Convert.ToString(this.amount_fc);
            }
            set
            {
                try
                {
                    this.amount_fc = Convert.ToDecimal(value);
                    try
                    {
                        if (this.rate > 0)
                        {
                            amount_local = decimal.Round(amount_fc * rate, 2, MidpointRounding.AwayFromZero);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
                catch (Exception ex)
                {
                    this.amount_fc = 0;
                }
            }
        }

        public decimal rate { get; set; }
        public string rate_string
        {
            get
            {
                return Convert.ToString(this.rate);
            }
            set
            {
                try
                {
                    if (value == null)
                    {
                        rate = 0;
                    }
                    else
                    {
                        this.rate = Convert.ToDecimal(value);

                        if (rate > 0)
                        {
                            if (fcyn == "Y")
                            {
                                //amount_local = decimal.Round(amount_fc * rate, 2, MidpointRounding.AwayFromZero);

                                
                                if (amount_local > 0)
                                {
                                    amount_fc = decimal.Round(amount_local / rate, 4, MidpointRounding.AwayFromZero);
                                }
                                else
                                {
                                    amount_local = 0;
                                    if (amount_fc > 0)
                                    {
                                        amount_local = decimal.Round(amount_fc * rate, 2, MidpointRounding.AwayFromZero);
                                    }
                                    else
                                    {
                                        amount_fc = 0;
                                    }
                                }
                                
                            }
                        }
                        else
                        {
                            amount_fc = 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    this.rate = 0;
                }
            }
        }

        public string Accountno { get; set; } = "";
        public string charge_Name { get; set; } = "";
        public string charge_code { get; set; } = "";
        public string glcode { get; set; } = "";
        public string Module { get; set; } = "";
        public string fcyn { get; set; } = "";
        public string RID { get; set; } = "";
        public string AccountChangeYN { get; set; } = "";
        public string BranchChangeYN { get; set; } = "";
        public string amt_formule { get; set; } = "";
        public string Amount_ChangeYN { get; set; } = "";


        public string lc_type_code { get; set; }
        public string operation_Type { get; set; }
        public string module { get; set; }
        public string trn_code { get; set; }
        public string BranchCode { get; set; }



        public string Remarks { get; set; } = "";
        public string AdditionalRemarks { get; set; } = "";
        public decimal Total_Dr { get; set; } = 0;
        public decimal Total_Cr { get; set; } = 0;

        public List<Voucher_UI_Account_DD> accountDDList { get; set; } = new List<Voucher_UI_Account_DD>();

        public string input_rate_yn { get; set; } = "N";

        public string adj_ref_no { get; set; }

    }
}
