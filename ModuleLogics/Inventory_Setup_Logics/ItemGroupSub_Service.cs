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

namespace Inventory_Setup_Logics
{
    public class ItemGroupSub_Service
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


        public dynamic ValueChanged(FormFields p, List<FormFields> fParameters, FormMaster fMaster,
            List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();



            #region Field Show/Hide
            try
            {
                string result  = fParameters.FirstOrDefault(r => r.RID == "INVSET443").FieldValue;
                int dept_id = Convert.ToInt32(result);

                //Change
                if (p.RID == "INVSET443")
                {

                    if (dept_id > 0)
                    {


                        sql = $"select dbo.FBSTRCONCAT ('DOFIND>', ItemSubCategoryId ) COMMAND, ItemSubCategoryName  AS 'Item Group Sub', ItemSubCategoryShortName AS 'Short Name', (CASE Active WHEN 1 THEN 'Active' ElSE 'In-Active' END) AS Status FROM PhrItemCategoryDetails where ItemCategoryId = {dept_id}";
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
                        else
                        {
                            sql = $"SELECT 'No Record' As 'Message' FROM Dual";
                            dt = sql.getDataTable();

                            string gvname = "Step 1";
                            var a = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == gvname);
                            fMaster.ShowGridInfo.Remove(a);
                            InFormGrid gridInfo = new InFormGrid();
                            gridInfo.TabName = gvname;
                            gridInfo.GridDataSource = dt;
                            fMaster.ShowGridInfo.Add(gridInfo);
                        }
                    }
                    else
                    {
                        sql = $"SELECT 'No Record' As 'Message' FROM Dual";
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
                    }
                }


            }


            catch (Exception ex)
            {
                vCode = "0";
                vMsg = ex.Message;
            }
            #endregion Field Show/Hide



            rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }

        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();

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
                var target2 = fParameters.FirstOrDefault(x => x.RID == "INVSET444");
                if (target2 != null)
                {
                    target2.VisibleYN = "Y";
                }
                //string ward_station = fParameters.FirstOrDefault(r => r.RID == "INVSET443").FieldValue;
                //var ward_station = findText.Substring(0, 1).ToUpper(); //W or S
                var id_code = findText;//.Substring(1, findText.Length - 1); //code
                //dt = getDataTable_Ext($"EXEC SP_SG_SearchWardStation_DY '{findText[0]}'");


                    sql = $"SELECT ItemSubCategoryId AS intItemSubCategoryId, ItemCategoryId AS intItemCategoryId,ItemSubCategoryName AS chvItemSubCategoryName, ItemSubCategoryShortName AS chvItemSubCategoryShortName, (CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS bitactive, (CASE IsUnderSubCategory WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS  bitIsUnderSubCategory,MainParentId AS intMainParentId,ParentId AS intParentId FROM PhrItemCategoryDetails where ItemSubCategoryId = '{id_code}'";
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

                    
                ValueChanged(fParameters.FirstOrDefault(r => r.RID == "INVSET443"), fParameters, fMaster, ParamValuesList, "", "", mSession);
                    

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
