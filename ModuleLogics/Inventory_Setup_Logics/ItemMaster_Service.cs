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

namespace Inventory_Setup_Logics
{
    class ItemMaster_Service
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

            sql = $"select dbo.FBSTRCONCAT('DOFIND>', um1.Unitid) COMMAND,iu.ItemUnitName AS 'Item Units',um1.UnitName AS 'Pur Unit 1',um2.UnitName AS 'Pur Unit 2',um3.UnitName AS 'IssueUnit'," +
                $"(CASE um1.Active WHEN '1' THEN 'Active' WHEN '0' THEN 'In-Active' END) as 'Default'" +
            $" FROM PhrItemUnitMaster iu LEFT JOIN PhrUnitMaster um1 ON iu.PurchaseUnitId1 = um1.UnitId LEFT JOIN PhrUnitMaster um2 ON iu.PurchaseUnitId2 = um2.UnitId LEFT JOIN PhrUnitMaster um3 ON iu.IssueUnitId = um3.UnitId";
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
                sql = $"select dbo.FBSTRCONCAT('DOFIND>', um1.Unitid) COMMAND,iu.ItemUnitName AS 'Item Units',um1.UnitName AS 'Pur Unit 1',um2.UnitName AS 'Pur Unit 2',um3.UnitName AS 'IssueUnit'," +
                        $"(CASE um1.Active WHEN '1' THEN 'Active' WHEN '0' THEN 'In-Active' END) as 'Default'" +
                        $" FROM PhrItemUnitMaster iu WHERE um1.Unitid = '{id_code}' order by iu.ItemUnitName";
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
