using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using FBUtility;
using TFDataService.Common;
using TFEntity;
using TFEntity.Voucher;

namespace TFDataService.DatabaseService.Procedures.BG
{
    public class wsp_Save_BG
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
                spName = "wsp_Save_BG";
                pDic = new Dictionary<string, object>();
                pDic = param;

                //List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithoutFrontSPCheck(spName, pDic);
                List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithInternalTrn_WithoutFrontSPCheck(spName, pDic, dbTrn, "SeegmaHMS");


                //@NewBG_No VARCHAR(20) OUTPUT,  
                //@Vmsg_code varchar(100) output,  
                //@VMSG varchar(max) output   

                string NewBG_No = rvTempList.Single(c => c.rKey.toUpper() == "@NewBG_No".toUpper()).rValue.toString()
                    .ToUpper();
                string Vmsg_code = rvTempList.Single(c => c.rKey.toUpper() == "@Vmsg_code".toUpper()).rValue.toString()
                    .ToUpper();
                string VMSG = rvTempList.Single(c => c.rKey.toUpper() == "@VMSG".toUpper()).rValue.toString().ToUpper();

                #endregion Save BG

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

                //List<parameter_GL_integration_entity> voucherSettings = new List<parameter_GL_integration_entity>();
                //List<voucher_dt> voucher = new List<voucher_dt>();
                //voucher_dt vLeg = new voucher_dt();



                if (Vmsg_code == "1")
                {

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
                        pDic.Add("@bill_no", NewBG_No);
                        pDic.Add("@Branch_code", param["@Branch_code"].toString());
                        pDic.Add("@customer", param["@Customer"].toString());
                        pDic.Add("@user_code", param["@user_code"].toString());
                        pDic.Add("@Sub_Module_Code", param["@BG_Type"].toString());
                        pDic.Add("@Module_Type", "BG");
                        pDic.Add("@Operation_Type", "L");
                        pDic.Add("@gl_dr_accountno", dr_acc);
                        pDic.Add("@gl_cr_accountno", cr_acc);
                        pDic.Add("@Lc_No", NewBG_No);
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
                        try
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrnOpen = 0;
                                dbTrn.RollBack();
                            }
                        }
                        catch (Exception ex1)
                        {
                        }
                        rv = new rvDt();
                        rv.NewBG_No = "";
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

                        try
                        {
                            spName = "sp_auto_trn_insert_with_remark";

                            pDic = new Dictionary<string, object>();
                            pDic.Add("@Branch_Code", param["@Branch_code"].toString());
                            pDic.Add("@Server_Date", param["@mServerDate"].toDateTime().ToString("dd-MMM-yyyy"));
                            pDic.Add("@User_Code", param["@user_code"].toString());
                            pDic.Add("@LC_Reference_No", NewBG_No);
                            pDic.Add("@LC_Type_Code", param["@BG_Type"].toString());
                            pDic.Add("@module_type", "BG");
                            pDic.Add("@Bill_Ac_No", NewBG_No);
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
                                    pDic.Add("@LCReferenceNo", NewBG_No);
                                    pDic.Add("@BillAcNo", NewBG_No);
                                    pDic.Add("@Customer", param["@Customer"].toString());

                                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                                }
                                else
                                {
                                    try
                                    {
                                        if (dbTrnOpen > 0)
                                        {
                                            dbTrnOpen = 0;
                                            dbTrn.RollBack();
                                        }
                                    }
                                    catch (Exception ex1)
                                    {
                                    }
                                    rv = new rvDt();
                                    rv.NewBG_No = "";
                                    rv.Vmsg_code = "0";
                                    rv.VMSG = string.Format(@"Margin voucher generation failed ( {0} )", MarginMsg);
                                    rvList = new List<rvDt>();
                                    rvList.Add(rv);

                                    return rvList.ToDataTable();

                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                if (dbTrnOpen > 0)
                                {
                                    dbTrnOpen = 0;
                                    dbTrn.RollBack();
                                }
                            }
                            catch (Exception ex1)
                            {
                            }
                            rv = new rvDt();
                            rv.NewBG_No = "";
                            rv.Vmsg_code = "0";
                            rv.VMSG = string.Format(@"Margin voucher generation failed ( {0} )", ex.Message);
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
                            pDic.Add("@LC_Reference_No", NewBG_No);
                            pDic.Add("@LC_Type_Code", param["@BG_Type"].toString());
                            pDic.Add("@module_type", "BG");
                            pDic.Add("@Bill_Ac_No", NewBG_No);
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
                                    pDic.Add("@LCReferenceNo", NewBG_No);
                                    pDic.Add("@BillAcNo", NewBG_No);
                                    pDic.Add("@Customer", param["@Customer"].toString());

                                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                                }
                                else
                                {
                                    try
                                    {
                                        if (dbTrnOpen > 0)
                                        {
                                            dbTrnOpen = 0;
                                            dbTrn.RollBack();
                                        }
                                    }
                                    catch (Exception ex1)
                                    {
                                    }
                                    rv = new rvDt();
                                    rv.NewBG_No = "";
                                    rv.Vmsg_code = "0";
                                    rv.VMSG = string.Format(@"Charge voucher generation failed ( {0} )", ChargeMsg);
                                    rvList = new List<rvDt>();
                                    rvList.Add(rv);

                                    return rvList.ToDataTable();

                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                if (dbTrnOpen > 0)
                                {
                                    dbTrnOpen = 0;
                                    dbTrn.RollBack();
                                }
                            }
                            catch (Exception ex1)
                            {
                            }
                            rv = new rvDt();
                            rv.NewBG_No = "";
                            rv.Vmsg_code = "0";
                            rv.VMSG = string.Format(@"Charge voucher generation failed ( {0} )", ex.Message);
                            rvList = new List<rvDt>();
                            rvList.Add(rv);

                            return rvList.ToDataTable();

                        }

                    }



                    #endregion


                }
                else
                {
                    try
                    {
                        if (dbTrnOpen > 0)
                        {
                            dbTrnOpen = 0;
                            dbTrn.RollBack();
                        }
                    }
                    catch (Exception ex1)
                    {
                    }

                    rv = new rvDt();
                    rv.NewBG_No = "";
                    rv.Vmsg_code = "0";
                    rv.VMSG = VMSG;
                    rvList = new List<rvDt>();
                    rvList.Add(rv);

                    return rvList.ToDataTable();
                }

                if (dbTrnOpen > 0)
                {
                    dbTrnOpen = 0;
                    dbTrn.CommitTransaction();
                }

                rv = new rvDt();
                rv.NewBG_No = NewBG_No;
                rv.Vmsg_code = "1";
                rv.VMSG = "Operation Successfull";
                rvList = new List<rvDt>();
                rvList.Add(rv);
            }
            catch (Exception ex)
            {
                try
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrnOpen = 0;
                        dbTrn.RollBack();
                    }
                }
                catch (Exception ex1)
                {
                }

                rv = new rvDt();
                rv.NewBG_No = "";
                rv.Vmsg_code = "-1";
                rv.VMSG = ex.Message;
                rvList = new List<rvDt>();
                rvList.Add(rv);

            }





            return rvList.ToDataTable();
        }

        private class rvDt
        {
            //@NewBG_No VARCHAR(20) OUTPUT,  
            //@Vmsg_code varchar(100) output,  
            //@VMSG varchar(max) output   


            public string NewBG_No { get; set; }
            public string Vmsg_code { get; set; }
            public string VMSG { get; set; }


        }



        //private class voucher_dt
        //{
        //    public string AccountNo { get; set; }
        //    public string dr_cr { get; set; }
        //    public decimal amount { get; set; }
        //    public string branch_code { get; set; }
        //    public string voucher_type { get; set; }
        //    public string chargeCode { get; set; }
        //    public int RID { get; set; }
        //    public string amountFormule { get; set; }
        //}


    }
}
