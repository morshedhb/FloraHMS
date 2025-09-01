using BR.Common.DataService;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFDataService;
using TFEntity.Common;
using TFEntity.DMC;

namespace DB_Objects.SP
{
    public class dwsp_RemoveExistingVoucher
    {
        public string GetAppSetttingsValueByKey(string KeyName)
        {
            return FLUtil.getSettingsValue(KeyName);
        }
        public DataTable GetDt(DbAgent dbTrnCon, FormMaster fMaster, string RefNo, DateTime tdate, string Bill_no, int userCode)
        {
            fMaster.AddConsoleLog($@"Starting Execute the Method '{"GetDt".DoEncrypt_Log()}' "); 

            DataTable dt = new DataTable();
            List<batchNo> batchNoList = new List<batchNo>();


            string tdate_str = tdate.ToString("dd-MMM-yyyy");

            string sql = "";
            string vCode = "";
            string vMsg = "";
            string paraValue = "N";

            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            FX_Data db = new FX_Data(fMaster.formSettings);
            try
            {
                sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id='dwsp_RemoveExistingVoucher' and status = 1";
                fMaster.AddConsoleLog($@"Starting Execute Check Parameter For Remove Voucher");
                fMaster.AddConsoleLog($@"Query Executing as: ");
                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                dt = db.getDt(sql);
                fMaster.AddConsoleLog($@"Successfully Execute Check Parameter For Remove Voucher");
                if (dt.hasRow())
                {
                    paraValue = dt.Rows[0]["para_value"].ToString();
                }

                /*Added by hira date:22-sep-2022*/

                sql = $@"SELECT user_code FROM fe_import_export_trn_daily WHERE Reference_No = '{RefNo}' AND Tdate = '{tdate_str}'  AND pass_yn = 'N' AND bill_no='{Bill_no}'";
                fMaster.AddConsoleLog($@"Starting Execute Check Parameter For Remove Voucher");
                fMaster.AddConsoleLog($@"Query Executing as: ");
                fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                dt = db.getDt(sql);
                fMaster.AddConsoleLog($@"Successfully Execute Check Parameter For Remove Voucher");
                if (dt.hasRow())
                {
                    userCode = dt.Rows[0]["user_code"].toInt32();
                }



                if (paraValue == "DB")
                {
                    sql = $@"EXEC dwsp_RemoveExistingVoucher '{RefNo}', '{tdate_str}', '{Bill_no}', {userCode}, '', '' ";
                    fMaster.AddConsoleLog($@"Starting Execute Remove Voucher");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    dt = new DataTable();
                    dt = db.getDt(dbTrnCon,sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Remove Voucher");
                }
                else
                {

                    if (DatabaseType == "ORACLE")
                    {
                        sql = $@"SELECT batchno,MAX(traceno) traceno FROM fe_import_export_trn_daily WHERE Reference_No = '{RefNo}' AND Tdate = '{tdate_str}'  AND pass_yn = 'N' AND bill_no='{Bill_no}' GROUP BY batchno";
                    }
                    else
                    {
                        sql = $@"SELECT batchno,MAX(traceno) traceno FROM fe_import_export_trn_daily WITH(NOLOCK) WHERE Reference_No = '{RefNo}' AND Tdate = '{tdate_str}'  AND pass_yn = 'N' AND bill_no='{Bill_no}' GROUP BY batchno";
                    }
                    fMaster.AddConsoleLog($@"Starting Execute Check Existing Transaction");
                    fMaster.AddConsoleLog($@"Query Executing as: ");
                    fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                    dt = new DataTable();
                    dt = db.getDt(sql);
                    fMaster.AddConsoleLog($@"Successfully Execute Check Existing Transaction");
                    if (dt.hasRow())
                    {
                        batchNoList = dt.ToConvetList<batchNo>();
                    }

                    foreach (var batNo in batchNoList.OrderBy(x => x.traceno))
                    {
                        sql = $@"EXEC dwsp_upd_authorize_trn_del '{batNo.batchno}',{userCode}, '{RefNo}', '{tdate_str}','',''";
                        fMaster.AddConsoleLog($@"Starting Execute Remove Transaction for Batch No: {batNo.batchno.DoEncrypt_Log()}");
                        fMaster.AddConsoleLog($@"Query Executing as: ");
                        fMaster.AddConsoleLog($@"'{sql.DoEncrypt_Log()}'");
                        dt = new DataTable();
                        dt = db.getDt(dbTrnCon, sql);
                        fMaster.AddConsoleLog($@"Successfully Execute Remove Transaction for Batch No: {batNo.batchno.DoEncrypt_Log()}");
                        if (dt.hasRow())
                        {
                            vCode = dt.Rows[0]["vCode"].ToString();
                            vMsg = dt.Rows[0]["vMsg"].ToString();
                        }

                        if (vCode != "1")
                        {
                            string revMsg = $@"Failed to remove existing unauthorize Voucher batch ('{batNo.batchno}') '{vMsg}'";
                            dt = getRvDT("0", revMsg);
                            return dt;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                dt = new DataTable();
                dt = getRvDT("0", ex.Message);
            }

            fMaster.AddConsoleLog($@"Successfully Execute Into The Method Remove Voucher");
            return dt;
        }

        public DataTable getRvDT(string vCode, string vMsg)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("vCode");
            dt.Columns.Add("vMsg");

            DataRow dr = dt.NewRow();
            dr[0] = vCode;
            dr[1] = vMsg;
            dt.Rows.Add(dr);

            return dt;
        }

        private class batchNo
        {
            public string batchno { get; set; }
            public string traceno { get; set; }
        }

    }
}
