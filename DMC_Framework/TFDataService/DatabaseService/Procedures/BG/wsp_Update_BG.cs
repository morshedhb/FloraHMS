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
    public class wsp_Update_BG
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
            string BG_no = param["@BG_no"].toString();
            DateTime tdate = param["@mServerDate"].toDateTime();
            string tdate_Str = tdate.ToString("dd-MMM-yyyy");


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





                sql = string.Format(@"SELECT PassYN FROM FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", BG_no);

                string PassYN = dbTrn.ExecuteScalar(sql).toString();
                if (!PassYN.isNullOrEmpty() && PassYN.toUpper() == "Y")
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }
                    rv = new rvDt();
                    rv.Vmsg_code = "0";
                    rv.VMSG = "You can not update authorized record. Operation Failed !!";
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();
                }

                sql = string.Format(@"SELECT COUNT(Reference_No) FROM fe_lc_import_export_trn WHERE Reference_No = '{0}' AND pass_yn = 'Y'", BG_no);

                int a = dbTrn.ExecuteScalar(sql).toInt32();
                if (a > 0)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }
                    rv = new rvDt();
                    rv.Vmsg_code = "0";
                    rv.VMSG = "Voucher already authorized. You can not update authorized record. Operation Failed !!";
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();
                }




                #region Voucher Un-Authorization

                List<string> batchList = new List<string>();

                sql = string.Format(
                    @"SELECT DISTINCT batchno FROM fe_import_export_trn_daily WHERE Reference_No = '{0}' AND Tdate = '{1}'  AND pass_yn = 'N'",
                    BG_no, tdate_Str);

                dt = dbTrn.GetDataTable(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        batchList.Add(dr["batchno"].toString().Trim());
                    }
                }


                int isUnauthorizeError = 0;
                string Transaction_Status = "";
                string Transaction_Msg = "";


                foreach (string ba in batchList)
                {
                    spName = string.Format(@"sp_upd_authorize_trn_del");

                    pDic = new Dictionary<string, object>();

                    pDic.Add("@batchno", ba);
                    pDic.Add("@entry_user", param["@user_code"].toString());
                    pDic.Add("@lc_No", BG_no);
                    pDic.Add("@tdate", tdate_Str);

                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                    if (dt.hasRow())
                    {
                        Transaction_Status = dt.Rows[0]["Transaction_Status"].toString();
                        Transaction_Msg = dt.Rows[0]["Transaction_Msg"].toString();

                        if (Transaction_Status != "1")
                        {
                            isUnauthorizeError = 1;
                            break;
                        }
                    }
                }

                if (isUnauthorizeError > 0)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rv = new rvDt();
                    rv.Vmsg_code = "0";
                    rv.VMSG = string.Format(@"Unable to unauthorized existing voucher({0}). Operation Failed !!", Transaction_Msg);
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();

                }

                #endregion Voucher Un-Authorization


                #region variable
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

                #endregion variable


                #region BG Update

                spName = "wsp_Update_BG";
                pDic = new Dictionary<string, object>();
                pDic = param;

                //List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithoutFrontSPCheck(spName, pDic);
                List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithInternalTrn_WithoutFrontSPCheck(spName, pDic, dbTrn, "SeegmaHMS");


                //@Vmsg_code varchar(100) output,  
                //@VMSG varchar(max) output   

                string Vmsg_code = rvTempList.Single(c => c.rKey.toUpper() == "@Vmsg_code".toUpper()).rValue.toString().ToUpper();
                string VMSG = rvTempList.Single(c => c.rKey.toUpper() == "@VMSG".toUpper()).rValue.toString().ToUpper();

                #endregion BG Update



                if (Vmsg_code == "OK")
                {
                    #region voucher

                    if (param["@otherBG_YN"].toString() == "Y")
                    {
                        MarginOpType = "OOBR";
                        ChargeOpType = "CHOBR";
                    }
                    else
                    {
                        MarginOpType = "O";
                        ChargeOpType = "CH";
                    }





                    #region Liability Voucher

                    try
                    {
                        sql = string.Format(@"wsp_getLiabilityGlAc '{0}','BG','{1}'", param["@BG_Type"].toString(),
                            param["@curr_code"].toString());
                        DataTable tDt = db.GetDataTable(sql);

                        string cr_acc = tDt.Rows[0]["bankerLia_glacNo"].toString().Trim();
                        string dr_acc = tDt.Rows[0]["CustomerLia_glacNo"].toString().Trim();



                        spName = "sp_ins_vou_import_export_trn";
                        pDic = new Dictionary<string, object>();
                        pDic.Add("@bill_no", BG_no);
                        pDic.Add("@Branch_code", param["@Branch_code"].toString());
                        pDic.Add("@customer", param["@Customer"].toString());
                        pDic.Add("@user_code", param["@user_code"].toString());
                        pDic.Add("@Sub_Module_Code", param["@BG_Type"].toString());
                        pDic.Add("@Module_Type", "BG");
                        pDic.Add("@Operation_Type", "L");
                        pDic.Add("@gl_dr_accountno", dr_acc);
                        pDic.Add("@gl_cr_accountno", cr_acc);
                        pDic.Add("@Lc_No", BG_no);
                        pDic.Add("@Tdate", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                        pDic.Add("@refdate", param["@Issue_date"].toDateTime().ToString("dd-MMM-yyyy")); //issueDate
                        pDic.Add("@trn_code", "03");
                        pDic.Add("@amount_tk", param["@Amount_Tk"].toDecimal(2));
                        pDic.Add("@curr_code", param["@curr_code"].toString());
                        pDic.Add("@Amount_fc", param["@Amount_fc"].toDecimal(4));
                        pDic.Add("@fcrate", param["@Rate"].toDecimal(4));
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
                        rv.Vmsg_code = "0";
                        rv.VMSG = "Failed to generate liability voucher. Operation failed !!";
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

                        //@ChargeVoucherInfo varchar (250),
                        //@MarginVoucherInfo varchar (250),

                        try
                        {

                            spName = "sp_auto_trn_insert_with_remark";

                            pDic = new Dictionary<string, object>();
                            pDic.Add("@Branch_Code", param["@Branch_code"].toString());
                            pDic.Add("@Server_Date", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                            pDic.Add("@User_Code", param["@user_code"].toString());
                            pDic.Add("@LC_Reference_No", BG_no);
                            pDic.Add("@LC_Type_Code", param["@BG_Type"].toString());
                            pDic.Add("@module_type", "BG");
                            pDic.Add("@Bill_Ac_No", BG_no);
                            pDic.Add("@Amount_FC", param["@Amount_fc"].toDecimal(4));
                            pDic.Add("@Curr_Code", param["@curr_code"].toString());
                            pDic.Add("@FC_Rate", param["@Rate"].toDecimal(4));
                            pDic.Add("@Operation_Type", MarginOpType);
                            pDic.Add("@FCRate_Type", param["@BG_Type"].toString());
                            pDic.Add("@Customer", param["@Customer"].toString());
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
                                    pDic.Add("@branch_code", param["@Branch_code"].toString());
                                    pDic.Add("@Server_Date", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                                    pDic.Add("@batch_no", MarginBatchNo);
                                    pDic.Add("@LCTypeCode", param["@BG_Type"].toString());
                                    pDic.Add("@OperationType", MarginOpType);
                                    pDic.Add("@LCReferenceNo", BG_no);
                                    pDic.Add("@BillAcNo", BG_no);
                                    pDic.Add("@Customer", param["@Customer"].toString());

                                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                                }

                            }

                        }
                        catch (Exception ex)
                        {
                            MarginBatchNo = "";
                            MarginMsg = ex.Message;
                            MarginVcode = "-1";

                        }

                        if (MarginBatchNo.isNullOrEmpty())
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrn.RollBack();
                                dbTrnOpen = 0;
                            }
                            rv = new rvDt();
                            rv.Vmsg_code = "0";
                            rv.VMSG = "Failed to generate margin voucher. Operation failed !!";
                            rvList = new List<rvDt>();
                            rvList.Add(rv);

                            return rvList.ToDataTable();
                        }

                    }


                    #endregion margin



                    #region Charge Voucher
                    //@ChargeVoucherInfo varchar (250),
                    //@MarginVoucherInfo varchar (250),

                    if (param["@ChargeVoucherInfo"].toString().Length > 10)
                    {
                        try
                        {

                            spName = "sp_auto_trn_insert_with_remark";

                            pDic = new Dictionary<string, object>();
                            pDic.Add("@Branch_Code", param["@Branch_code"].toString());
                            pDic.Add("@Server_Date", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                            pDic.Add("@User_Code", param["@user_code"].toString());
                            pDic.Add("@LC_Reference_No", BG_no);
                            pDic.Add("@LC_Type_Code", param["@BG_Type"].toString());
                            pDic.Add("@module_type", "BG");
                            pDic.Add("@Bill_Ac_No", BG_no);
                            pDic.Add("@Amount_FC", param["@Amount_fc"].toDecimal(4));
                            pDic.Add("@Curr_Code", param["@curr_code"].toString());
                            pDic.Add("@FC_Rate", param["@Rate"].toDecimal(4));
                            pDic.Add("@Operation_Type", ChargeOpType);
                            pDic.Add("@FCRate_Type", param["@BG_Type"].toString());
                            pDic.Add("@Customer", param["@Customer"].toString());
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
                                    pDic.Add("@branch_code", param["@Branch_code"].toString());
                                    pDic.Add("@Server_Date", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                                    pDic.Add("@batch_no", ChargeBatchNo);
                                    pDic.Add("@LCTypeCode", param["@BG_Type"].toString());
                                    pDic.Add("@OperationType", ChargeOpType);
                                    pDic.Add("@LCReferenceNo", BG_no);
                                    pDic.Add("@BillAcNo", BG_no);
                                    pDic.Add("@Customer", param["@Customer"].toString());

                                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                                }


                            }
                        }
                        catch (Exception ex)
                        {
                            ChargeBatchNo = "";
                            ChargeMsg = ex.Message;
                            ChargeVcode = "0";

                        }


                        if (ChargeBatchNo.isNullOrEmpty())
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrn.RollBack();
                                dbTrnOpen = 0;
                            }
                            rv = new rvDt();
                            rv.Vmsg_code = "0";
                            rv.VMSG = "Failed to generate charge voucher. Operation failed !!";
                            rvList = new List<rvDt>();
                            rvList.Add(rv);

                            return rvList.ToDataTable();
                        }


                    }


                    #endregion Charge Voucher

                    #endregion voucher
                }
                else//if BG update is not OK
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }
                    rv = new rvDt();
                    rv.Vmsg_code = "0";
                    rv.VMSG = VMSG;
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
                rv.Vmsg_code = "OK";
                rv.VMSG = "Operation Successfull";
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
                rv.Vmsg_code = "error";
                rv.VMSG = ex.Message;
                rvList = new List<rvDt>();
                rvList.Add(rv);

            }





            return rvList.ToDataTable();
        }

        private class rvDt
        {
            //@Vmsg_code varchar(100) output,  
            //@VMSG varchar(max) output   


            public string Vmsg_code { get; set; }
            public string VMSG { get; set; }


        }

    }
}
