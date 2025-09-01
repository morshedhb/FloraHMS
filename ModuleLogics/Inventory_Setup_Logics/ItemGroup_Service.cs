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
    public class ItemGroup_Service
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



            sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>', ItemCategoryId) COMMAND, ItemCategoryShortName AS 'Short Name', ItemCategoryName AS 'Item Group Name', (SELECT Status FROM StatusMaster where StatusId = PhrItemCategoryMaster.CategoryTypeId AND dbo.StatusMaster.StatusType = 'ItemNature') AS 'Item Nature' FROM PhrItemCategoryMaster ORDER BY ItemCategoryName";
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


                sql = $"SELECT ItemCategoryId AS intItemCategoryId, HospitalLocationId AS inyHospitalLocationId,  ItemCategoryName AS chvItemCategoryName,   ItemCategoryShortName AS chvItemCategoryShortName,   CategoryTypeId AS intCategoryTypeId,     (CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS bitActive,  EncodedBy AS intEncodedBy    FROM PhrItemCategoryMaster WHERE  ItemCategoryId = '{id_code}'";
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
