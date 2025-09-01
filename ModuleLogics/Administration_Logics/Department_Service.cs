using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Administration_Logics
{
    public class Department_Service
    {
        private DataTable getDataTable_Ext(string sql)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            //dt = apiUrl.PostAsync<DataTable>(pObj);
            dt = sql.getDataTable();
            return dt;
        }

        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();



            sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>', DepartmentId) COMMAND, DepartmentName AS Departments FROM DepartmentMain ORDER BY DepartmentName";
            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                string gvname = "Step 1";
                var a = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == gvname);
                fMaster.ShowGridInfo.Remove(a);
                InFormGrid gridInfo = new InFormGrid();
                gridInfo.TabName = gvname;
                gridInfo.GridDataSource = dt;
                fMaster.ShowGridInfo.Add(gridInfo);
            }



            rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = paramValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;
            rv.mSession = mSession;
            return rv;
        }

        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
        {
            List<string> rvList = new List<string>();
            rvList.Add("");
            string sql = "";
            DataTable dt = new DataTable();

            try
            {
                //string ward_station = fParameters.FirstOrDefault(r => r.RID == "ADMTOP021010").FieldValue;
                //var ward_station = findText.Substring(0, 1).ToUpper(); //W or S
                var id_code = findText;//.Substring(1, findText.Length - 1); //code
                //dt = getDataTable_Ext($"EXEC SP_SG_SearchWardStation_DY '{findText[0]}'");


                    sql = $"SELECT DepartmentID, DepartmentName, FacilityId,(CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS Active, FARevenueAccountId, FAConsumptionAccountId, OracleSubInventoryName, DepartmentSpecification, DepartmentContactNo, DepartmentEmailId, (CASE IsEncounterWithoutConsultation WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS IsEncounterWithoutConsultation, (CASE IsIntimationRequired WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS IsIntimationRequired, DepartmentLocation FROM DepartmentMain Where DepartmentId = '{id_code}'";
                    dt = getDataTable_Ext(sql);
                    if (dt.hasRow())
                    {
                        foreach (DataColumn dc in dt.Columns)
                        {
                            string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.ColName.ToUpper() == dc.ColumnName.ToUpper());
                            if (a != null)
                            {
                                a.FieldValue = fieldValue;
                          
                        }
                            else
                            {

                            }
                        }
                    }




            

                rvList[0] = findText;
            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }

            return rvList;
        }
    }
}
