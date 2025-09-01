using FB_DB_Query;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFEntity.DMC;
using TFEntity;
using FBUtility;

namespace Local_Dev_Logics
{
    public class FX_FormTrigger
    {
        public string GetDMC_DB()
        {
            return FLUtil.getSettingsValue("DMC_DB");
        }
        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
            string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
            string rv = "";
            string returnMsg = "";

            string sql = "";
            FX_Common_Service fxCom = new FX_Common_Service();

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";

            try
            {
                string Trigger_ID = fParameters.FirstOrDefault(x => x.RID == "14DMA_FRM13").FieldValue;

                sql = $@"SELECT Trigger_ID FROM FX_FormTrigger WHERE Trigger_ID='{Trigger_ID}'";
                string chktriggerId = sql.getValue();
                if (!string.IsNullOrEmpty(chktriggerId))
                {
                    rv = $@"0~Trigger Id Already Exist.";
                    return rv;
                }

                sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
                dt = sql.ExecuteNonQuery(GetDMC_DB());

                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();

                    if (vCode == "1")
                    {
                        rv = $@"1~{vMsg}";
                    }
                    else
                    {
                        rv = $@"0~{vMsg}";
                    }
                }
                else
                {
                    rv = $@"0~Save operation does not return anything";
                }

                fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");
            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }

        public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
            string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
            string rv = "";

            string sql = "";
            FX_Common_Service fxCom = new FX_Common_Service();

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";

            try
            {
                string Trigger_ID = fParameters.FirstOrDefault(x => x.RID == "14DMA_FRM13").FieldValue;

                sql = $@"SELECT Trigger_ID FROM FX_FormTrigger WHERE Trigger_ID='{Trigger_ID}'";
                string chktrigger = sql.getValue();
                if (chktrigger.isNullOrEmpty())
                {
                    sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
                }
                else
                {
                    string whereClause = $@"Trigger_ID = '{Edit_RID}'";
                    sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, whereClause);
                    if (string.IsNullOrEmpty(sql))
                    {
                        rv = $@"0~nothing found for update";
                        return rv;
                    }
                }


                dt = sql.ExecuteNonQuery(GetDMC_DB());
                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();

                    if (vCode == "1")
                    {
                        if (chktrigger.isNullOrEmpty())
                        {
                            sql = $@"SELECT * FROM Form_AutoFill_Parameters WHERE RID='{Trigger_ID}'";
                            dt = sql.getDataTable();
                            if (dt.hasRow())
                            {
                                sql = $@"INPUT INTO FX_Form_AutoFill_Parameters
								SELECT * FROM Form_AutoFill_Parameters WHERE RID='{Trigger_ID}'";
                                dt = sql.ExecuteNonQuery(GetDMC_DB());
                                if (dt.Rows[0]["vCode"].toString() != "1")
                                {
                                    rv = $@"0~ Insert failed to fx form auto fill parameter.";
                                    return rv;
                                }
                            }
                        }


                        rv = $@"1~{vMsg}";

                    }
                    else
                    {
                        rv = $@"0~{vMsg}";
                    }
                }
                else
                {
                    rv = $@"0~nothing found for update";
                }
                fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }

        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
        {
            List<string> rvList = new List<string>();
            rvList.Add("");

            try
            {
                string sql = "";
                DataTable dt = new DataTable();

                sql = $@"SELECT * FROM FX_FormTrigger WHERE Trigger_ID='{findText}'";
                dt = sql.getDataTable(GetDMC_DB());
                if (!dt.hasRow())
                {
                    sql = $@"SELECT * FROM FormTrigger WHERE Trigger_ID='{findText}'";
                    dt = sql.getDataTable(GetDMC_DB());
                }

                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        string colName = dc.ColumnName;
                        string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper());
                        if (a != null)
                        {
                            a.FieldValue = fieldValue;
                        }
                    }

                    rvList[0] = findText;
                }
                else
                {
                    rvList.Add("No record found. !!");
                }



            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }



            return rvList;
        }

        public string DoDelete(FormMaster fMaster, List<FormFields> fParameters, string Ref_RID, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            try
            {

                sql = $@"DEL INTO FX_FormTrigger where Trigger_ID = '{Ref_RID}'";
                dt = sql.ExecuteNonQuery(GetDMC_DB());
                if (dt.hasRow())
                {
                    vCode = dt.Rows[0]["vCode"].toString();
                    vMsg = dt.Rows[0]["vMsg"].toString();

                    if (vCode == "1")
                    {
                        rv = $@"1~{vMsg}";
                    }
                    else
                    {
                        rv = $@"0~{vMsg}";
                    }
                }
                else
                {
                    rv = $@"0~nothing found for Delete";
                }

            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }
    }
}
