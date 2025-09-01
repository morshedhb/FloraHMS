using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFDataService;
using TFEntity.DMC.Voucher;

namespace TF_Common_Logics
{
    public class InPage_TRN_Service
    {
        //public async Task<DataTable> DoChargeVoucher(Voucher_Common_Entity vCom)
        //{
        //    var dbCon = DBCon.GetCon("ConStr");
        //    FX_Data db = new FX_Data(fMaster.formSettings);

        //    DataTable rvDt = new DataTable();
        //    try
        //    {
        //        if (vCom.CustomerRemark.isNullOrEmpty())
        //        {
        //            vCom.CustomerRemark = "";
        //        }

        //        //dwsp is not used due to  begin trsansaction and rollback is not used in dwsp

        //        string sql = $@"EXEC dwsp_auto_trn_insert_with_remark '{vCom.Branch_Code}','{vCom.Server_Date.ToString("dd-MMM-yyyy")}',{vCom.User_Code},
        //                                '{vCom.LC_Reference_No.Replace(',', '^')}','{vCom.LC_Type_Code}','{vCom.module_type}','{vCom.Bill_Ac_No.Replace(',', '^')}',
        //                                {vCom.Amount_FC},'{vCom.Curr_Code}',{vCom.FC_Rate},'{vCom.Operation_Type}','{vCom.FCRate_Type}','{vCom.Customer}',
        //                                '{vCom.Bank_Code}','{vCom.VoucherInfo}','{vCom.CustomerRemark.Replace(',', '^')}',
        //                                '{vCom.AddMoreRemarkYN}','{vCom.Current_FCRate_AppliedYN}','{vCom.Account_Wise_CurrencyYN}'";


        //        rvDt = getDataTable_Ext(sql, "");

        //    }
        //    catch (Exception ex)
        //    {
        //        //select -99 as Transaction_Status, ERROR_MESSAGE() as Transaction_Msg, '' as batchno
        //        DataRow dr = rvDt.NewRow();
        //        dr["Transaction_Status"] = -1;
        //        dr["Transaction_Msg"] = ex.Message;
        //        dr["batchno"] = "";

        //        rvDt.Rows.Add(dr);
        //    }

        //    return rvDt;
        //}


    }
}
