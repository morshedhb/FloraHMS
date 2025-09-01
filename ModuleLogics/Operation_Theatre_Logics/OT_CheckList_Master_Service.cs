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

namespace Operation_Theatre_Logics
{
    class OT_CheckList_Master_Service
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

            sql = @"
                    select 
                        dbo.FBSTRCONCAT('DOFIND>', Id) as COMMAND,
                        description,
                        ValueType,
                        (case Status when 1 then 'Active' when 0 then 'InActive' end) as Status
                    from OTChecklistMaster
                    order by description";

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
                sql = $@"
                        select 
                            dbo.FBSTRCONCAT('DOFIND>', Id) as COMMAND,
                            description as chvDescription,
                            ValueType as chvValueType,
                            (case Status when 1 then 'Active' when 0 then 'InActive' end) as bitStatus
                        from OTChecklistMaster
                        where Id = {id_code}
                        order by description";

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
