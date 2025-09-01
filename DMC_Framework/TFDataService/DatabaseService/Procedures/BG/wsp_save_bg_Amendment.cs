using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;
using TFDataService.Common;
using TFEntity;

namespace TFDataService.DatabaseService.Procedures.BG
{
    public class wsp_save_bg_Amendment
    {
        public List<ReturnValue> Execute_Output(Dictionary<string, object> param)
        {
            List<ReturnValue> rvList = new List<ReturnValue>();

            DataTable dt = Execute(param);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        ReturnValue rv = new ReturnValue();
                        string colName = "@" + dc.ColumnName;
                        rv.rKey = colName;
                        rv.rValue = dr[dc].toString();

                        rvList.Add(rv);

                    }
                }




            }


            return rvList;
        }

        public DataTable Execute(Dictionary<string, object> param)
        {

            CommonDataService cd = new CommonDataService();
            DataTable dt = new DataTable();



            List<rvDt> rvList = new List<rvDt>();
            rvDt rv = new rvDt();


            int dbTrnOpen = 0;
            var db = DBCon.GetCon("ConStr");
            var dbTrn = DBCon.GetCon("ConStr");
            try
            {
                var mth = new StackTrace().GetFrame(1).GetMethod();
                var cls = mth.ReflectedType.Name;

                if (cls.toString() == "ReportWebService")
                {
                    db = DBCon.GetReportCon("ConStr");
                    dbTrn = DBCon.GetReportCon("ConStr");
                }
                else
                {
                    db = DBCon.GetCon("ConStr");
                    dbTrn = DBCon.GetCon("ConStr");
                }


                string sql = "";
                int count = 0;
                string spName = "";
                Dictionary<string, object> pDic = new Dictionary<string, object>();

                dbTrnOpen = 1;
                dbTrn.BeginTransaction();


                #region Save BG
                spName = "wsp_save_bg_Amendment";
                pDic = new Dictionary<string, object>();
                pDic = param;

                //List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithoutFrontSPCheck(spName, pDic);
                List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithInternalTrn_WithoutFrontSPCheck(spName, pDic, dbTrn, "SeegmaHMS");


                //@vCode VARCHAR(10) OUTPUT,
                //@vMsg VARCHAR(300) OUTPUT,
                //@New_SL_No VARCHAR(20) OUTPUT

                string New_SL_No = rvTempList.Single(c => c.rKey.toUpper() == "@New_SL_No".toUpper()).rValue.toString()
                    .ToUpper();
                string vCode = rvTempList.Single(c => c.rKey.toUpper() == "@vCode".toUpper()).rValue.toString()
                    .ToUpper();
                string vMsg = rvTempList.Single(c => c.rKey.toUpper() == "@vMsg".toUpper()).rValue.toString().ToUpper();

                #endregion Save BG


                string BG_no = param["@BG_no"].toString();
                string branch_code = param["@branch_code"].toString();
                string customer = "";
                string user_code = param["@user_code"].toString();
                string BG_Type = "";
                string curr_code = "";
                DateTime tDate = param["@tDate"].toDateTime();
                decimal Rate = param["@Rate"].toDecimal(4);



                sql = string.Format(@"SELECT Customer,curr_code,BG_Type FROM FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", BG_no);

                DataTable BG_dt = db.GetDataTable(sql);
                if (BG_dt.hasRow())
                {
                    customer = BG_dt.Rows[0]["Customer"].toString().Trim();
                    BG_Type = BG_dt.Rows[0]["BG_Type"].toString().Trim();
                    curr_code = BG_dt.Rows[0]["curr_code"].toString().Trim();
                }
                else
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }
                    rv = new rvDt();
                    rv.New_SL_No = "";
                    rv.vCode = "0";
                    rv.vMsg = string.Format(@"BG ({0}) information not found. Operation failed !!", BG_no);
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();

                }

                string LiabilityBatchNo = "";
                string LiabilityMsg = "";
                string LiabilityVcode = "";
                string MarginBatchNo = "";
                string MarginMsg = "";
                string MarginVcode = "";
                string ChargeBatchNo = "";
                string ChargeMsg = "";
                string ChargeVcode = "";
                decimal Total_Dr_amt = 0;
                decimal Total_Cr_amt = 0;

                string ChargeOpType = "CH";
                string MarginOpType = "O";
                string LiabilityOpType = "L";
                decimal amt_fc = 0;
                decimal amt_tk = 0;
                //List<parameter_GL_integration_entity> voucherSettings = new List<parameter_GL_integration_entity>();
                //List<voucher_dt> voucher = new List<voucher_dt>();
                //voucher_dt vLeg = new voucher_dt();



                if (vCode == "1")
                {

                    //if (param["@otherBG_YN"].toString() == "Y")
                    //{
                    //    MarginOpType = "OOBR";
                    //    ChargeOpType = "CHOBR";
                    //}
                    //else
                    //{
                    //    MarginOpType = "O";
                    //    ChargeOpType = "CH";
                    //}





                    #region Liability Voucher

                    try
                    {
                        string cr_acc = "";
                        string dr_acc = "";
                        sql = string.Format(@"wsp_getLiabilityGlAc '{0}','BG','{1}'", BG_Type, curr_code);
                        DataTable tDt = db.GetDataTable(sql);

                        if (param["@OperationType"].toString().Trim().toUpper() == "I")
                        {
                            dr_acc = tDt.Rows[0]["CustomerLia_glacNo"].toString().Trim();
                            cr_acc = tDt.Rows[0]["bankerLia_glacNo"].toString().Trim();

                            LiabilityOpType = "IA";
                            amt_fc = param["@IncreaseAmountFC"].toString().toDecimal(4);
                            amt_tk = param["@IncreaseAmountTK"].toString().toDecimal(2);
                              
                        }
                        else
                        {
                            dr_acc = tDt.Rows[0]["bankerLia_glacNo"].toString().Trim();
                            cr_acc = tDt.Rows[0]["CustomerLia_glacNo"].toString().Trim();

                            LiabilityOpType = "DA";
                            amt_fc = param["@DecreaseAmountFC"].toString().toDecimal(4);
                            amt_tk = param["@DecreaseAmountTK"].toString().toDecimal(2);

                        }



                        spName = "sp_ins_vou_import_export_trn";
                        pDic = new Dictionary<string, object>();
                        pDic.Add("@bill_no", New_SL_No);
                        pDic.Add("@Branch_code", branch_code);
                        pDic.Add("@customer", customer);
                        pDic.Add("@user_code", user_code);
                        pDic.Add("@Sub_Module_Code", BG_Type);
                        pDic.Add("@Module_Type", "BG");
                        pDic.Add("@Operation_Type", LiabilityOpType);
                        pDic.Add("@gl_dr_accountno", dr_acc);
                        pDic.Add("@gl_cr_accountno", cr_acc);
                        pDic.Add("@Lc_No", BG_no);
                        pDic.Add("@Tdate", tDate.ToString("dd-MMM-yyyy"));
                        pDic.Add("@refdate", tDate.ToString("dd-MMM-yyyy")); //issueDate
                        pDic.Add("@trn_code", "03");
                        pDic.Add("@amount_tk", amt_tk);
                        pDic.Add("@curr_code", curr_code);
                        pDic.Add("@Amount_fc", amt_fc);
                        pDic.Add("@fcrate", Rate.toDecimal(4));
                        pDic.Add("@Module", "GL");
                        pDic.Add("@textremarks", "");

                        dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                        if (dt.hasRow())
                        {
                            LiabilityBatchNo = dt.Rows[0]["batchno"].toString();
                            LiabilityMsg = dt.Rows[0]["msg_des"].toString();
                        }
                        else
                        {
                            LiabilityBatchNo = "";
                            LiabilityMsg = "Voucher Generation Failure";
                            //this.Master.alert("Voucher Generation Failure");
                            //this.Master.ErrorMessage("Voucher Generation Failure");
                            //btnPreviewLiable.Enabled = true;
                        }

                    }
                    catch (Exception exLiabillity)
                    {
                        LiabilityBatchNo = "";
                        LiabilityMsg = exLiabillity.Message;
                    }

                    if (LiabilityBatchNo.isNullOrEmpty())
                    {
                        if (dbTrnOpen > 0)
                        {
                            dbTrn.RollBack();
                            dbTrnOpen = 0;
                        }
                        rv = new rvDt();
                        rv.New_SL_No = "";
                        rv.vCode = "0";
                        rv.vMsg = LiabilityMsg.isNullOrEmpty() ? "Failed to generate liability voucher. Operation failed !!" : LiabilityMsg;
                        rvList = new List<rvDt>();
                        rvList.Add(rv);

                        return rvList.ToDataTable();
                    }


                    #endregion



                    #region Margin Voucher


                    //@ChargeVoucherInfo varchar (250),
                    //@MarginVoucherInfo varchar (250),

                    if (param["@MarginVoucherInfo"].toString().Length > 10)
                    {


                        spName = "sp_auto_trn_insert_with_remark";

                        pDic = new Dictionary<string, object>();
                        pDic.Add("@Branch_Code", branch_code);
                        pDic.Add("@Server_Date", tDate.ToString("dd-MMM-yyyy"));
                        pDic.Add("@User_Code", user_code);
                        pDic.Add("@LC_Reference_No", BG_no);
                        pDic.Add("@LC_Type_Code", BG_Type);
                        pDic.Add("@module_type", "BG");
                        pDic.Add("@Bill_Ac_No", New_SL_No);
                        pDic.Add("@Amount_FC", amt_fc);
                        pDic.Add("@Curr_Code", curr_code);
                        pDic.Add("@FC_Rate", Rate);
                        pDic.Add("@Operation_Type", MarginOpType);
                        pDic.Add("@FCRate_Type", BG_Type);
                        pDic.Add("@Customer", customer);
                        pDic.Add("@Bank_Code", "");
                        pDic.Add("@VoucherInfo", param["@MarginVoucherInfo"].toString());
                        pDic.Add("@CustomerRemark", "");
                        pDic.Add("@AddMoreRemarkYN", "Y");
                        pDic.Add("@Current_FCRate_AppliedYN", "N");
                        pDic.Add("@Account_Wise_CurrencyYN", "N");

                        dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                        if (dt.hasRow())
                        {
                            MarginBatchNo = dt.Rows[0]["batchno"].toString();
                            MarginMsg = dt.Rows[0]["Transaction_Msg"].toString();
                            MarginVcode = dt.Rows[0]["Transaction_Status"].toString();


                            if (!MarginBatchNo.isNullOrEmpty())
                            {
                                //SELECT @ChargeBatch=batchno FROM @trn_charge
                                //EXEC dbo.wsp_TF_Transaction_Apply @branch_code ,@mServerDate,@ChargeBatch, @BG_Type, @OPTypeCharge, @NewBG_No, @NewBG_No, @Customer  
                                spName = "wsp_TF_Transaction_Apply";

                                pDic = new Dictionary<string, object>();
                                pDic.Add("@branch_code", branch_code);
                                pDic.Add("@Server_Date", tDate.ToString("dd-MMM-yyyy"));
                                pDic.Add("@batch_no", MarginBatchNo);
                                pDic.Add("@LCTypeCode", BG_Type);
                                pDic.Add("@OperationType", MarginOpType);
                                pDic.Add("@LCReferenceNo", BG_no);
                                pDic.Add("@BillAcNo", New_SL_No);
                                pDic.Add("@Customer", customer);

                                dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                            }

                        }

                    }

                    #endregion margin



                    #region Charge Voucher
                    //@ChargeVoucherInfo varchar (250),
                    //@MarginVoucherInfo varchar (250),

                    if (param["@ChargeVoucherInfo"].toString().Length > 10)
                    {


                        spName = "sp_auto_trn_insert_with_remark";

                        pDic = new Dictionary<string, object>();
                        pDic.Add("@Branch_Code", branch_code);
                        pDic.Add("@Server_Date", tDate.ToString("dd-MMM-yyyy"));
                        pDic.Add("@User_Code", user_code);
                        pDic.Add("@LC_Reference_No", BG_no);
                        pDic.Add("@LC_Type_Code", BG_Type);
                        pDic.Add("@module_type", "BG");
                        pDic.Add("@Bill_Ac_No", New_SL_No);
                        pDic.Add("@Amount_FC", amt_fc);
                        pDic.Add("@Curr_Code", curr_code);
                        pDic.Add("@FC_Rate", Rate);
                        pDic.Add("@Operation_Type", ChargeOpType);
                        pDic.Add("@FCRate_Type", BG_Type);
                        pDic.Add("@Customer", customer);
                        pDic.Add("@Bank_Code", "");
                        pDic.Add("@VoucherInfo", param["@ChargeVoucherInfo"].toString());
                        pDic.Add("@CustomerRemark", "");
                        pDic.Add("@AddMoreRemarkYN", "Y");
                        pDic.Add("@Current_FCRate_AppliedYN", "N");
                        pDic.Add("@Account_Wise_CurrencyYN", "N");

                        dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                        if (dt.hasRow())
                        {
                            ChargeBatchNo = dt.Rows[0]["batchno"].toString();
                            ChargeMsg = dt.Rows[0]["Transaction_Msg"].toString();
                            ChargeVcode = dt.Rows[0]["Transaction_Status"].toString();


                            if (!ChargeBatchNo.isNullOrEmpty())
                            {
                                //SELECT @ChargeBatch=batchno FROM @trn_charge
                                //EXEC dbo.wsp_TF_Transaction_Apply @branch_code ,@mServerDate,@ChargeBatch, @BG_Type, @OPTypeCharge, @NewBG_No, @NewBG_No, @Customer  
                                spName = "wsp_TF_Transaction_Apply";

                                pDic = new Dictionary<string, object>();
                                pDic.Add("@branch_code", branch_code);
                                pDic.Add("@Server_Date", tDate.ToString("dd-MMM-yyyy"));
                                pDic.Add("@batch_no", ChargeBatchNo);
                                pDic.Add("@LCTypeCode", BG_Type);
                                pDic.Add("@OperationType", ChargeOpType);
                                pDic.Add("@LCReferenceNo", BG_no);
                                pDic.Add("@BillAcNo", New_SL_No);
                                pDic.Add("@Customer", customer);

                                dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                            }


                        }

                    }


                    #endregion


                }
                else
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }
                    rv = new rvDt();
                    rv.New_SL_No = "";
                    rv.vCode = "0";
                    rv.vMsg = vMsg;
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();
                }

                if (dbTrnOpen > 0)
                {
                    dbTrn.CommitTransaction();
                    dbTrnOpen = 0;
                }

                rv = new rvDt();
                rv.New_SL_No = New_SL_No;
                rv.vCode = "1";
                rv.vMsg = "Operation Successfull";
                rvList = new List<rvDt>();
                rvList.Add(rv);
            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }
                rv = new rvDt();
                rv.New_SL_No = "";
                rv.vCode = "-1";
                rv.vMsg = ex.Message;
                rvList = new List<rvDt>();
                rvList.Add(rv);

            }





            return rvList.ToDataTable();
        }

        private class rvDt
        {
            //@vCode VARCHAR(10) OUTPUT,
            //@vMsg VARCHAR(300) OUTPUT,
            //@New_SL_No VARCHAR(20) OUTPUT


            public string vCode { get; set; }
            public string vMsg { get; set; }
            public string New_SL_No { get; set; }


        }
    }
}
