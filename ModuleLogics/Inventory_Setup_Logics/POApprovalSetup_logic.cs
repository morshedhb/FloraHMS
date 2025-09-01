using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DataService;
using TFEntity.DMC;
using TFEntity;
using static System.Formats.Asn1.AsnWriter;

namespace Inventory_Setup_Logics
{
    public class POApprovalSetup_logic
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


            sql = $"select dbo.FBSTRCONCAT('DOFIND>', poas.Id) COMMAND, fm.Name AS FacilityName, dmt.DepartmentName AS StoreName," +
                $"(emp.FirstName + ISNULL(' ' + emp.MiddleName,'') + ISNULL(' ' + emp.LastName,'')) AS EmployeeName, " +
                $"poas.MinAmount , poas.MaxAmount ," +
                $"convert(int,poas.TAT) as TAT,(CASE when poas.Active = 1 then 'Active' Else 'In-Active' end) as Active" +
                $" FROM PhrPOApprovalSetup poas " +
                $" INNER JOIN DepartmentMain dmt ON poas.StoreId = dmt.DepartmentID" +
                $" INNER JOIN FacilityMaster fm ON poas.FacilityId = fm.FacilityID" +
                $" INNER JOIN Employee emp ON poas.EmployeeId = emp.ID" +
                $" WHERE poas.Active = 1";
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
                var id_code = findText;
                sql = $"SELECT Id as intId , FacilityId as intFacilityId, StoreId as intStoreId," +
                    $"EmployeeId as intEmployeeId,MinAmount as mnMinAmount,MaxAmount as mnMaxAmount," +
                    $"convert(int,TAT) as mnTAT,(CASE WHEN Active = 'TRUE' THEN 1 ELSE 0 END) as bitActive " +
                    $"FROM PhrPOApprovalSetup WHERE Active = 1 and Id = '{id_code}' ";
                dt = getDataTable_Ext(sql);
                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper());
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
