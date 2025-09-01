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
    public class wsp_App_NonFunded_BG
    {
        //this is incomplete SP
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
            string PassYN = param["@PassYN"].toString();
            int Auth_User = param["@Auth_User"].toInt32();
            DateTime Auth_Date = param["@Auth_Date"].toDateTime();
            DateTime mServerDate = param["@mServerDate"].toDateTime();
            int florabankId = param["@florabankId"].toInt32();
            string Vmsg_code = param["@Vmsg_code"].toString();
            string VMSG = param["@VMSG"].toString();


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

                rv.VMSG = "Authorize Successfull";
                rv.Vmsg_code = "1";
                rvList.Add(rv);


                string LiabilityBatchNo = "";
                string LiabilityMsg = "";
                string LiabilityVcode = "";
                string MarginBatchNo = "";
                string MarginMsg = "";
                string MarginVcode = "";
                string ChargeBatchNo = "";
                string ChargeMsg = "";
                string ChargeVcode = "";


                string Branch_code = "";
                string customer = "";
                string Sub_Module_Code = "";
                DateTime Issue_date = DateTime.MinValue;
                decimal Amount_Tk = 0;
                string curr_code = "";
                decimal Amount_fc = 0;
                decimal Rate = 0;
                int user_code = 0;
                decimal MarginAmount = 0;
                string voucherInfo = "";
                decimal Total_Dr_amt = 0;
                decimal Total_Cr_amt = 0;
                

                List<parameter_GL_integration_entity> voucherSettings = new List<parameter_GL_integration_entity>();
                List<voucher_dt> voucher = new List<voucher_dt>();
                voucher_dt vLeg = new voucher_dt();



                sql = string.Format(@"SELECT * FROM FE_bank_guarantee_issue_reg WHERE BG_no = '{0}'", BG_no);
                DataTable BG_dt = db.GetDataTable(sql);

                Branch_code = BG_dt.Rows[0]["Branch_code"].toString().Trim();
                customer = BG_dt.Rows[0]["Customer"].toString().Trim();
                Issue_date = BG_dt.Rows[0]["Issue_date"].toDateTime();
                Sub_Module_Code = BG_dt.Rows[0]["BG_Type"].toString().Trim();
                Amount_fc = BG_dt.Rows[0]["Amount_fc"].toDecimal(4);
                Amount_Tk = BG_dt.Rows[0]["Amount_Tk"].toDecimal(2);
                Rate = BG_dt.Rows[0]["Rate"].toDecimal(2);
                curr_code = BG_dt.Rows[0]["curr_code"].toString().Trim();
                user_code = BG_dt.Rows[0]["user_code"].toInt32();
                MarginAmount = BG_dt.Rows[0]["amount_of_margin"].toDecimal(2);



                #region BG Account Authorization



                sql = string.Format(@"SELECT count(accountno) FROM Non_Fund_limit_acc_line WHERE accountno = '{0}'", BG_no);
                //dt = db.GetDataTable(sql);
                count = 0;
                count = db.ExecuteScalar(sql).toInt32();
                if (count <= 0)
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "0";
                    rv.VMSG = "Limit information not found. Operation Failed";
                    rvList.Add(rv);
                    return rvList.ToDataTable();

                }

                List<limittransferlogtable_Dt> limittransferlogtable = new List<limittransferlogtable_Dt>();
                Int64 RID = 0;
                string isTransferAuthOK = "";
                string Op_Type = "";


                string VLimitTrnId = "";
                DateTime VLimitTransferDate = DateTime.MinValue;
                string FromLimitID = "";
                string FromCustomer = "";
                string VFromProduct = "";
                string VToLimitID = "";
                string VToCustomer = "";
                string ToProduct = "";
                decimal VTransferAmount = 0;

                int VUserCode = 0;
                string VRemarks = "";
                string VApprovalLetterNo = "";
                DateTime VLetterDate = DateTime.MinValue;
                string VApprovalAuthrity = "";
                string VValidity = "";



                string vLimitTransferMSG = "";
                string vLimitTransferMsg_Code = "";
                string vLimitSWAP_Msg = "";
                string vLimitSWAP_Msg_Code = "";


                dbTrnOpen = 1;
                dbTrn.BeginTransaction();
                sql = string.Format(@"SELECT RID,Op_Type,0 isProcessed FROM FX_Limit_Transfer WHERE AccountNo = '{0}' AND PassYN = 'N'", BG_no);
                dt = db.GetDataTable(sql);

                #region If there are any Transfer
                if (dt.hasRow())
                {
                    limittransferlogtable = dt.ToConvetList<limittransferlogtable_Dt>();

                    foreach (limittransferlogtable_Dt l in limittransferlogtable)
                    {//60
                        RID = l.RID;
                        Op_Type = l.Op_Type;

                        sql = string.Format(
                            @"SELECT LimitTransferId,LimitTransferDate, FromLimitID, FromCustomer, FromProduct,
			                                 ToLimitID,ToCustomer, ToProduct, TransferAmount, UserCode,
			                                 Remarks, ApprovalLetterNo,  LetterDate, ApprovalAuthrity, Validity 
			                                FROM FX_Limit_Transfer WHERE RID = {0}", RID);
                        dt = db.GetDataTable(sql);

                        VLimitTrnId = dt.Rows[0]["LimitTransferId"].toString().Trim();
                        VLimitTransferDate = dt.Rows[0]["LimitTransferDate"].toDateTime();
                        FromLimitID = dt.Rows[0]["FromLimitID"].toString().Trim();
                        FromCustomer = dt.Rows[0]["FromCustomer"].toString().Trim();
                        VFromProduct = dt.Rows[0]["FromProduct"].toString().Trim();
                        VToLimitID = dt.Rows[0]["ToLimitID"].toString().Trim();
                        VToCustomer = dt.Rows[0]["ToCustomer"].toString().Trim();
                        ToProduct = dt.Rows[0]["ToProduct"].toString().Trim();
                        VTransferAmount = dt.Rows[0]["TransferAmount"].toDecimal(2);
                        VUserCode = dt.Rows[0]["UserCode"].toInt32();
                        VRemarks = dt.Rows[0]["Remarks"].toString().Trim();
                        VApprovalLetterNo = dt.Rows[0]["ApprovalLetterNo"].toString().Trim();
                        VLetterDate = dt.Rows[0]["LetterDate"].toDateTime();
                        VApprovalAuthrity = dt.Rows[0]["ApprovalAuthrity"].toString().Trim();
                        VValidity = dt.Rows[0]["VValidity"].toString().Trim();


                        sql = string.Format(@"UPDATE FX_Limit_Transfer SET PassYN = 'Y', PassUserCode = {0}, ApproveDate = '{1}' WHERE RID = {2}", Auth_User, Auth_Date, RID);

                        dbTrn.ExecuteNonQuery(sql);

                        if (Op_Type == "T")
                        {
                            #region commented
                            /* this code also working
                            sql = string.Format(@"INPUT INTO loan_dp_limit_cus_transfer(LimitTransferID,LimitTransferDate,FromLimitID,FromCusID,
                                                        FromAtypeCode,ToLimitID,ToCusID,ToAtypeCode,TransferAmount,PassYN,EntryDate,UserCode,
                                                        PassUserCode,ApproveDate,Remarks,ApprovalLetterNo, LetterDate, ApprovalAuthrity, Validity)
                                                    values 
                                                    ('{0}','{1}','{2}','{3}',
                                                    '{4}','{5}','{6}','{7}',{8},'{9}','{10}',{11},
                                                    {12},'{13}','{14}','{15}','{16}','{17}','{18}')",
                                VLimitTrnId, VLimitTransferDate.ToString("dd-MMM-yyyy"), FromLimitID, FromCustomer,
                                VFromProduct, VToLimitID, VToCustomer, ToProduct, VTransferAmount, 'Y', mServerDate.ToString("dd-MMM-yyyy"), VUserCode,
                                Auth_User, Auth_Date.ToString("dd-MMM-yyyy"), VRemarks, VApprovalLetterNo, VLetterDate, VApprovalAuthrity, VValidity);

                            int a = dbTrn.ExecuteNonQueryReturnNoOfRow(sql);
                            if (a > 0)
                            {
                                sql = string.Format(@"DEL INTO from loan_dp_limit_cus_transfer_log where LimitTransferID='{0}'", VLimitTrnId);
                                dbTrn.ExecuteNonQuery(sql);
                            }
                            else
                            {
                                if (dbTrnOpen > 0)
                                {
                                    dbTrn.RollBack();
                                    dbTrnOpen = 0;
                                }
                                rvList = new List<rvDt>();
                                rv.Vmsg_code = "0";
                                rv.VMSG = "Failed to insert limit transfer info into online database. Operation Failed.";
                                rvList.Add(rv);
                                return rvList.ToDataTable();

                            }
                             */
                            #endregion commented



                            spName = "Florabank_online.dbo.WSP_Cus_Limit_Transfer_Authorise";
                            pDic = new Dictionary<string, object>();

                            pDic.Add("@VLimitTransferID", VLimitTrnId);
                            pDic.Add("@VLimitTransferDate", VLimitTransferDate);
                            pDic.Add("@VFromLimitID", FromLimitID);
                            pDic.Add("@VFromCusID", FromCustomer);
                            pDic.Add("@VFromAtypeCode", VFromProduct);
                            pDic.Add("@VToLimitID", VToLimitID);
                            pDic.Add("@VToCusID", VToCustomer);
                            pDic.Add("@VToAtypeCode", ToProduct);
                            pDic.Add("@VTransferAmount", VTransferAmount);
                            pDic.Add("@VPassYN", "Y");
                            pDic.Add("@VEntryDate", mServerDate.ToString("dd-MMM-yyyy"));
                            pDic.Add("@VUserCode", VUserCode);
                            pDic.Add("@VPassUserCode", Auth_User);
                            pDic.Add("@VApproveDate", Auth_Date.ToString("dd-MMM-yyyy"));
                            pDic.Add("@VRemarks", VRemarks);
                            pDic.Add("@VApprovalLetterNo", VApprovalLetterNo);
                            pDic.Add("@VLetterDate", VLetterDate.ToString("dd-MMM-yyyy"));
                            pDic.Add("@VApprovalAuthrity", VApprovalAuthrity);
                            pDic.Add("@VValidity", VValidity);
                            pDic.Add("@VVMSG", vLimitTransferMSG);
                            pDic.Add("@VVmsg_code", vLimitTransferMsg_Code);


                            List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                            vLimitTransferMsg_Code = rvTempList.Single(c => c.rKey.toUpper() == "@VVmsg_code".toUpper()).rValue.toString().ToUpper();
                            vLimitTransferMSG = rvTempList.Single(c => c.rKey.toUpper() == "@VMSG".toUpper()).rValue.toString().ToUpper();

                            if (vLimitTransferMsg_Code != "OK")
                            {
                                isTransferAuthOK = "N";
                                break;
                            }



                        }

                        if (Op_Type == "S")
                        {
                            spName = "Florabank_online.dbo.wsp_authorize_swap_limit";
                            pDic = new Dictionary<string, object>();
                            pDic.Add("@Vswap_id", VLimitTrnId);
                            pDic.Add("@Vauthorize_user_code", Auth_User);
                            pDic.Add("@vdate", Auth_Date);
                            pDic.Add("@Vmsg_code", vLimitSWAP_Msg_Code);
                            pDic.Add("@Vmsg_text", vLimitSWAP_Msg);

                            List<ReturnValue> rvTempList = cd.ExecuteSP_ReturnOutput_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                            vLimitSWAP_Msg_Code = rvTempList.Single(c => c.rKey.toUpper() == "@VVmsg_code".toUpper()).rValue.toString().ToUpper();
                            vLimitSWAP_Msg = rvTempList.Single(c => c.rKey.toUpper() == "@VMSG".toUpper()).rValue.toString().ToUpper();

                            if (vLimitSWAP_Msg_Code != "OK")
                            {
                                isTransferAuthOK = "N";
                                break;
                            }

                        }



                    }//94 //End loop


                    if (isTransferAuthOK != "Y")
                    {
                        if (Op_Type == "S")
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrn.RollBack();
                                dbTrnOpen = 0;
                            }

                            rvList = new List<rvDt>();
                            rv.Vmsg_code = "0";
                            rv.VMSG = string.Format(@"Limit Transfer/SWAP Authorization Error({0}). Operation Failed !!", vLimitSWAP_Msg);
                            rvList.Add(rv);
                            return rvList.ToDataTable();

                        }
                        if (Op_Type == "T")
                        {
                            if (dbTrnOpen > 0)
                            {
                                dbTrn.RollBack();
                                dbTrnOpen = 0;
                            }

                            rvList = new List<rvDt>();
                            rv.Vmsg_code = "0";
                            rv.VMSG = string.Format(@"Limit Transfer/SWAP Authorization Error({0}). Operation Failed !!", vLimitTransferMSG);
                            rvList.Add(rv);
                            return rvList.ToDataTable();

                        }
                    }

                }//if there is any limit Transfer

#endregion 


                sql = string.Format(@"UPD INTO FE_bank_guarantee_issue_reg 
                                        set PassYN='{0}',Auth_User={1},Auth_Date='{2}' 
                                    where BG_no='{3}'", PassYN, Auth_User, Auth_Date.ToString("dd-MMM-yyyy"), BG_no);

                dbTrn.ExecuteNonQuery(sql);

                sql = string.Format(@"UPD INTO Non_Fund_limit_acc_line SET passYN = 'Y',
                            appr_user_code = {0}, autho_sys_date = '{1}' WHERE accountno = '{2}'", Auth_User, Auth_Date.ToString("dd-MMM-yyyy"), BG_no);
                dbTrn.ExecuteNonQuery(sql);


                string acnolimitid = "";

                sql = string.Format(@"SELECT acnolimitid FROM Non_Fund_limit_acc_line WHERE accountno = '{0}'",BG_no);

                acnolimitid = dbTrn.ExecuteScalar(sql).toString();

                sql = string.Format(@"SELECT count(acnolimitid) FROM loan_dp_limit_account_line WHERE acnolimitid = '{0}'", acnolimitid);
                int b = db.ExecuteScalar(sql).toInt32();
                if (b <= 0)
                {
                    sql = string.Format(@"INPUT INTO loan_dp_limit_account_line (Trn_branch_code,  accountno,  acnolimitid,  limit_id,  tdate,  Description,  Limit,  margin,  Stock_Value,  DP_Stock,
                                                Other_Value,  DP_other,  DP,  user_code,  appr_user_code,  edituser_code,  tsysdate,  autho_sys_date,  edit_date)  
                        SELECT Trn_branch_code,accountno,acnolimitid,limit_id,tdate,Description,Limit,margin,Stock_Value,DP_Stock,Other_Value,
                        DP_other,DP,user_code,appr_user_code,edituser_code,tsysdate,autho_sys_date,edit_date 
                        FROM  Non_Fund_limit_acc_line WHERE accountno = '{0}'", BG_no);
                    dbTrn.ExecuteNonQuery(sql);
                }
                else
                {
                    if (dbTrnOpen > 0)
                    {
                        dbTrn.RollBack();
                        dbTrnOpen = 0;
                    }

                    rvList = new List<rvDt>();
                    rv.Vmsg_code = "0";
                    rv.VMSG = string.Format(@"Failed to insert limit inforamtion in online");
                    rvList.Add(rv);
                    return rvList.ToDataTable();
                }



                #endregion 


                #region Voucher Authorization

                List<string> batchList = new List<string>();

                sql = string.Format(
                    @"SELECT DISTINCT batchno FROM fe_import_export_trn_daily WHERE Reference_No = '{0}' AND Tdate = '{1}'  AND pass_yn = 'N'",
                    BG_no, mServerDate.ToString("dd-MMM-yyyy"));

                dt = dbTrn.GetDataTable(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        batchList.Add(dr["batchno"].toString().Trim());
                    }
                }



                foreach (string ba in batchList)
                {
                    spName = string.Format(@"sp_upd_authorize_trn");

                    pDic = new Dictionary<string, object>();

                    pDic.Add("@batchno", ba);
                    pDic.Add("@entry_user", user_code);
                    pDic.Add("@lc_No", BG_no);
                    pDic.Add("@tdate", Auth_Date.ToString("dd-MMM-yyyy"));
                    pDic.Add("@pass_user_id", Auth_User);

                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn, "SeegmaHMS");

                    if (dt.hasRow())
                    {

                    }
                }


                #endregion












                #region Create Voucher commented
                /*

                #region Liability Voucher

                try
                {
                    sql = string.Format(@"wsp_getLiabilityGlAc '{0}','BG','{1}'", BG_dt.Rows[0]["BG_Type"].toString(), BG_dt.Rows[0]["curr_code"].toString());
                    DataTable tDt = db.GetDataTable(sql);

                    string cr_acc = tDt.Rows[0]["bankerLia_glacNo"].toString().Trim();
                    string dr_acc = tDt.Rows[0]["CustomerLia_glacNo"].toString().Trim();



                    spName = "sp_ins_vou_import_export_trn";

                    pDic.Add("@bill_no", BG_no);
                    pDic.Add("@Branch_code", Branch_code);
                    pDic.Add("@customer", customer);
                    pDic.Add("@user_code", user_code);
                    pDic.Add("@Sub_Module_Code", Sub_Module_Code);
                    pDic.Add("@Module_Type", "BG");
                    pDic.Add("@Operation_Type", "L");
                    pDic.Add("@gl_dr_accountno", dr_acc);
                    pDic.Add("@gl_cr_accountno", cr_acc);
                    pDic.Add("@Lc_No", BG_no);
                    pDic.Add("@Tdate", mServerDate.ToString("dd-MMM-yyyy"));
                    pDic.Add("@refdate", Issue_date.ToString("dd-MMM-yyyy"));//issueDate
                    pDic.Add("@trn_code", "03");
                    pDic.Add("@amount_tk", Amount_Tk);
                    pDic.Add("@curr_code", curr_code);
                    pDic.Add("@Amount_fc", Amount_fc);
                    pDic.Add("@fcrate", Rate);
                    pDic.Add("@Module", "GL");
                    pDic.Add("@textremarks", "");

                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn);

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




                #endregion


                #region Margin Voucher

                if (BG_dt.Rows[0]["amount_of_margin"].toDecimal(2) > 0)
                {
                    voucherSettings = new List<parameter_GL_integration_entity>();
                    voucher = new List<voucher_dt>();
                    vLeg = new voucher_dt();
                    Total_Dr_amt = 0;
                    Total_Cr_amt = 0;

                    sql = string.Format(
                        @"SELECT * FROM parameter_GL_integration WHERE lc_type_code = '{0}' AND module = 'BG' AND operation_Type = 'CH'", Sub_Module_Code);

                    dt = dbTrn.GetDataTable(sql);

                    voucherSettings = dt.ToConvetList<parameter_GL_integration_entity>();


                    foreach (parameter_GL_integration_entity v in voucherSettings)
                    {
                        vLeg = new voucher_dt();

                        if (v.Accountno.toString().Trim().isNullOrEmpty())
                        {
                            vLeg.AccountNo = BG_dt.Rows[0][v.Reg_Col_Name].toString();
                        }
                        else
                        {
                            vLeg.AccountNo = v.Accountno.toString().Trim();
                        }

                        vLeg.dr_cr = v.dr_cr.toString().Trim();
                        vLeg.chargeCode = v.charge_code.toString().Trim();
                        if (v.amount_local.toDecimal(2) > 0)
                        {
                            vLeg.amount = v.amount_local;
                        }
                        else
                        {
                            if (v.Reg_Col_Name_amt == "SUM_CR")
                            {
                                vLeg.amount = 0;
                            }
                            else
                            {
                                if (v.charge_code.In("046", "071", "098", "008", "054", "055", "069", "073", "075", "080", "063"))//for VAT
                                {
                                    decimal regValue = BG_dt.Rows[0][v.Reg_Col_Name_amt].toDecimal(2);
                                    decimal vatPercent = v.amt_formule.toDecimal(2);
                                    decimal vatValue = (regValue * (vatPercent / 100)).toDecimal(2);

                                    vLeg.amount = vatValue;
                                }
                                else
                                {
                                    vLeg.amount = BG_dt.Rows[0][v.Reg_Col_Name_amt].toDecimal(2);

                                }

                            }


                        }

                        if (v.BranchCode.toString().Trim().isNullOrEmpty())
                        {
                            vLeg.branch_code = Branch_code;

                        }
                        else
                        {
                            vLeg.branch_code = v.BranchCode.toString().Trim();
                        }

                        vLeg.RID = v.RID;
                        vLeg.amountFormule = v.Reg_Col_Name_amt;

                        if (v.dr_cr.toString().Trim().toUpper() == "DR")
                        {
                            Total_Dr_amt += vLeg.amount;
                        }
                        if (v.dr_cr.toString().Trim().toUpper() == "CR")
                        {
                            Total_Cr_amt += vLeg.amount;
                        }


                        voucher.Add(vLeg);
                    }


                    //@VoucherInfo=N' # 023 , 0024-0210570615 , 10,0024,1151 # 001 , 901084 , 10,0024,1085'

                    foreach (voucher_dt v in voucher)
                    {
                        if (v.amountFormule == "SUM_CR")
                        {
                            v.amount = Total_Cr_amt;
                        }

                        if (v.amountFormule == "SUM_DR")
                        {
                            v.amount = Total_Dr_amt;
                        }
                    }




                    voucherInfo = "";
                    foreach (voucher_dt v in voucher)
                    {
                        voucherInfo += string.Format(@" # {0} , {1} , {2},{3},{4}", v.chargeCode, v.AccountNo, v.amount, v.branch_code, v.RID);
                    }


                    spName = "sp_auto_trn_insert_with_remark";

                    pDic = new Dictionary<string, object>();
                    pDic.Add("@Branch_Code", Branch_code);
                    pDic.Add("@Server_Date", mServerDate.ToString("dd-MMM-yyyy"));
                    pDic.Add("@User_Code", user_code);
                    pDic.Add("@LC_Reference_No", BG_no);
                    pDic.Add("@LC_Type_Code", Sub_Module_Code);
                    pDic.Add("@module_type", "BG");
                    pDic.Add("@Bill_Ac_No", BG_no);
                    pDic.Add("@Amount_FC", Amount_fc);
                    pDic.Add("@Curr_Code", curr_code);
                    pDic.Add("@FC_Rate", Rate);
                    pDic.Add("@Operation_Type", "CH");
                    pDic.Add("@FCRate_Type", Sub_Module_Code);
                    pDic.Add("@Customer", customer);
                    pDic.Add("@Bank_Code", "");
                    pDic.Add("@VoucherInfo", voucherInfo);
                    pDic.Add("@CustomerRemark", "");
                    pDic.Add("@AddMoreRemarkYN", "Y");
                    pDic.Add("@Current_FCRate_AppliedYN", "N");
                    pDic.Add("@Account_Wise_CurrencyYN", "N");

                    dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn);

                    if (dt.hasRow())
                    {
                        MarginBatchNo = dt.Rows[0]["batchno"].toString();
                        MarginMsg = dt.Rows[0]["Transaction_Msg"].toString();
                        MarginVcode = dt.Rows[0]["Transaction_Status"].toString();
                    }

                }

                #endregion margin



                #region Charge Voucher

                voucherSettings = new List<parameter_GL_integration_entity>();
                voucher = new List<voucher_dt>();
                vLeg = new voucher_dt();
                Total_Dr_amt = 0;
                Total_Cr_amt = 0;

                sql = string.Format(
                    @"SELECT * FROM parameter_GL_integration WHERE lc_type_code = '{0}' AND module = 'BG' AND operation_Type = 'CH'", Sub_Module_Code);

                dt = dbTrn.GetDataTable(sql);

                voucherSettings = dt.ToConvetList<parameter_GL_integration_entity>();


                foreach (parameter_GL_integration_entity v in voucherSettings)
                {
                    vLeg = new voucher_dt();

                    if (v.Accountno.toString().Trim().isNullOrEmpty())
                    {
                        vLeg.AccountNo = BG_dt.Rows[0][v.Reg_Col_Name].toString();
                    }
                    else
                    {
                        vLeg.AccountNo = v.Accountno.toString().Trim();
                    }

                    vLeg.dr_cr = v.dr_cr.toString().Trim();
                    vLeg.chargeCode = v.charge_code.toString().Trim();
                    if (v.amount_local.toDecimal(2) > 0)
                    {
                        vLeg.amount = v.amount_local;
                    }
                    else
                    {
                        if (v.Reg_Col_Name_amt == "SUM_CR")
                        {
                            vLeg.amount = 0;
                        }
                        else
                        {
                            if (v.charge_code.In("046", "071", "098", "008", "054", "055", "069", "073", "075", "080", "063"))//for VAT
                            {
                                decimal regValue = BG_dt.Rows[0][v.Reg_Col_Name_amt].toDecimal(2);
                                decimal vatPercent = v.amt_formule.toDecimal(2);
                                decimal vatValue = (regValue * (vatPercent / 100)).toDecimal(2);

                                vLeg.amount = vatValue;
                            }
                            else
                            {
                                vLeg.amount = BG_dt.Rows[0][v.Reg_Col_Name_amt].toDecimal(2);

                            }

                        }


                    }

                    if (v.BranchCode.toString().Trim().isNullOrEmpty())
                    {
                        vLeg.branch_code = Branch_code;

                    }
                    else
                    {
                        vLeg.branch_code = v.BranchCode.toString().Trim();
                    }

                    vLeg.RID = v.RID;
                    vLeg.amountFormule = v.Reg_Col_Name_amt;

                    if (v.dr_cr.toString().Trim().toUpper() == "DR")
                    {
                        Total_Dr_amt += vLeg.amount;
                    }
                    if (v.dr_cr.toString().Trim().toUpper() == "CR")
                    {
                        Total_Cr_amt += vLeg.amount;
                    }


                    voucher.Add(vLeg);
                }


                //@VoucherInfo=N' # 023 , 0024-0210570615 , 10,0024,1151 # 001 , 901084 , 10,0024,1085'

                foreach (voucher_dt v in voucher)
                {
                    if (v.amountFormule == "SUM_CR")
                    {
                        v.amount = Total_Cr_amt;
                    }

                    if (v.amountFormule == "SUM_DR")
                    {
                        v.amount = Total_Dr_amt;
                    }
                }




                voucherInfo = "";
                foreach (voucher_dt v in voucher)
                {
                    voucherInfo += string.Format(@" # {0} , {1} , {2},{3},{4}", v.chargeCode, v.AccountNo, v.amount, v.branch_code, v.RID);
                }


                spName = "sp_auto_trn_insert_with_remark";

                pDic = new Dictionary<string, object>();
                pDic.Add("@Branch_Code", Branch_code);
                pDic.Add("@Server_Date", mServerDate.ToString("dd-MMM-yyyy"));
                pDic.Add("@User_Code", user_code);
                pDic.Add("@LC_Reference_No", BG_no);
                pDic.Add("@LC_Type_Code", Sub_Module_Code);
                pDic.Add("@module_type", "BG");
                pDic.Add("@Bill_Ac_No", BG_no);
                pDic.Add("@Amount_FC", Amount_fc);
                pDic.Add("@Curr_Code", curr_code);
                pDic.Add("@FC_Rate", Rate);
                pDic.Add("@Operation_Type", "CH");
                pDic.Add("@FCRate_Type", Sub_Module_Code);
                pDic.Add("@Customer", customer);
                pDic.Add("@Bank_Code", "");
                pDic.Add("@VoucherInfo", voucherInfo);
                pDic.Add("@CustomerRemark", "");
                pDic.Add("@AddMoreRemarkYN", "Y");
                pDic.Add("@Current_FCRate_AppliedYN", "N");
                pDic.Add("@Account_Wise_CurrencyYN", "N");

                dt = cd.GetDataTable_WithInternalTrn(spName, pDic, dbTrn);

                if (dt.hasRow())
                {
                    ChargeBatchNo = dt.Rows[0]["batchno"].toString();
                    ChargeMsg = dt.Rows[0]["Transaction_Msg"].toString();
                    ChargeVcode = dt.Rows[0]["Transaction_Status"].toString();
                }




                #endregion


*/

                #endregion
                /*






     
            
                  

                 
                 
                 
                 
                                */

                if (dbTrnOpen > 0)
                {
                    dbTrn.CommitTransaction();
                    dbTrnOpen = 0;
                }

            }

            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                rvList = new List<rvDt>();
                rv.Vmsg_code = "-1";
                rv.VMSG = string.Format(@"{0}", ex.Message);
                rvList.Add(rv);
                return rvList.ToDataTable();

            }

            param["@Vmsg_code"] = rv.Vmsg_code;
            param["@VMSG"] = rv.VMSG;

            return rvList.ToDataTable();
        }


        private class rvDt
        {
            public string Vmsg_code { get; set; }
            public string VMSG { get; set; }
        }

        private class limittransferlogtable_Dt
        {
            public Int64 RID { get; set; }
            public string Op_Type { get; set; }
            public int isProcessed { get; set; }
        }

        private class voucher_dt
        {
            public string AccountNo { get; set; }
            public string dr_cr { get; set; }
            public decimal amount { get; set; }
            public string branch_code { get; set; }
            public string voucher_type { get; set; }
            public string chargeCode { get; set; }
            public int RID { get; set; }
            public string amountFormule { get; set; }
        }




    }
}
