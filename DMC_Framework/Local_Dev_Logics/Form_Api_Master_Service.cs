using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFDataService;
using TFEntity;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
    public class Form_Api_Master_Service
    {
        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
            string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string returnMsg = "";

            string sql = "";
            FX_Common_Service fxCom = new FX_Common_Service();
            FX_Data db = new FX_Data();

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            try
            {

                string APIKey = fParameters.FirstOrDefault(x => x.RID == "DMAAPIMSTR0").FieldValue;
                sql = $@"SELECT 1 FROM form_api_master WHERE api_id = '{APIKey}'";
                string exData = sql.getValue("SeegmaHMS");
                if (!string.IsNullOrEmpty(exData))
                {
                    rv = $@"0~'{APIKey}' Already Used.";
                    return rv;
                }


                sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, "form_api_master");
                dt = sql.ExecuteNonQuery("SeegmaHMS");
                if(dt.hasRow())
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

                sql = $@"SELECT * FROM form_api_master WHERE api_id ='{findText}'";
                dt = sql.getDataTable("SeegmaHMS");
                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        string colName = dc.ColumnName;
                        string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.tbl_col_name.toUpper() == dc.ColumnName.toUpper());
                        if (a != null)
                        {
                            if (a.FieldDataType == "DATE" || a.FieldDataType.ToUpper() == "DATETIME")
                            {
                                a.FieldDateValue = fieldValue.toDateTime();
                            }
                            else
                            {
                                a.FieldValue = fieldValue;
                            }

                        }
                    }

                    fParameters.FirstOrDefault(x => x.RID == "DMAAPIMSTR0").enableYN = "Y";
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

        public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
           string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {


            string rv = "";

            string sql = "";
            FX_Common_Service fxCom = new FX_Common_Service();
            FX_Data db = new FX_Data();

            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";


            try
            {
                string whereClause = $@"api_id='{Edit_RID}'";
                sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, "form_api_master", whereClause);
                if (string.IsNullOrEmpty(sql))
                {
                    rv = $@"0~No Update Found!";
                    return rv;
                }

                dt = sql.ExecuteNonQuery("SeegmaHMS");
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
                    rv = $@"0~Update operation does not return anything";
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
