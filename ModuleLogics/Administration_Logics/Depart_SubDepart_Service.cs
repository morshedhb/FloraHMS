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
using System.Collections;

namespace Administration_Logics
{
    public class Depart_SubDepart_Service
    {
        #region Grid Method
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
        #endregion

        #region SetFieldsVisibleYN
        private static void SetFieldsVisibleYN(List<FormFields> fields, IEnumerable<string> rids, string visibleYN)
        {
            var ridSet = new HashSet<string>(rids);
            foreach (var field in fields)
            {
                if (ridSet.Contains(field.RID))
                {
                    if (visibleYN == "N")
                    {
                        field.FieldValue = null;
                    }
                    field.VisibleYN = visibleYN;
                    

                }
                
            }
        }
        #endregion SetFieldsVisibleYN

        #region SetFieldsValue
        private static void SetFieldsValue(List<FormFields> fields, IEnumerable<string> rids, string FieldValue)
        {
            var ridSet = new HashSet<string>(rids);
            foreach (var field in fields)
            {
                if (ridSet.Contains(field.RID))
                {
                    field.FieldValue = FieldValue;

                }

            }
        }
        #endregion SetFieldsValue

        #region UpdateGridInfo
        private static void UpdateGridInfo(FormMaster fMaster, string tabName, DataTable dataSource)
        {
            // Remove all grids with the same tab name
            fMaster.ShowGridInfo.RemoveAll(g => g.TabName == tabName);

            // Add the new grid info
            fMaster.ShowGridInfo.Add(new InFormGrid
            {
                TabName = tabName,
                GridDataSource = dataSource
            });
        }
        #endregion UpdateGridInfo

        #region MapDataTableToFormFields
        private static void MapDataTableToFormFields(DataTable dt, List<FormFields> fParameters)
        {
            if (dt == null || dt.Rows.Count == 0 || fParameters == null) return;

            // Build a case-insensitive dictionary for quick lookup
            var fieldDict = fParameters
                .Where(f => !string.IsNullOrWhiteSpace(f.ColName))
                .ToDictionary(f => f.ColName, f => f, StringComparer.OrdinalIgnoreCase);

            var row = dt.Rows[0];
            foreach (DataColumn dc in dt.Columns)
            {
                if (fieldDict.TryGetValue(dc.ColumnName, out var field))
                {
                    field.FieldValue = row[dc] is DBNull ? null : row[dc]?.ToString();
                }
            }
        }
        #endregion MapDataTableToFormFields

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
                var x = fParameters.FirstOrDefault(r => r.RID == "INVSET460").FieldValue;
                int itemGroupTypeCode = Convert.ToInt32(x);

                var y = fParameters.FirstOrDefault(r => r.RID == "INVSET461").FieldValue;
                int dept_id = Convert.ToInt32(y);


                if (itemGroupTypeCode == 0)
                {
                    SetFieldsVisibleYN(fParameters, new[] { "INVSET462", "INVSET463", "INVSET464" }, "Y");

                    SetFieldsVisibleYN(fParameters, new[] { "INVSET461", "INVSET4612", "INVSET4613", "INVSET4614" }, "N");


                    sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>D', ItemCategoryId) COMMAND, ItemCategoryShortName AS 'Short Name', ItemCategoryName AS 'Item Group Name', (SELECT Status FROM StatusMaster where StatusId = PhrItemCategoryMaster.CategoryTypeId AND StatusMaster.StatusType = 'ItemNature') AS 'Item Nature' FROM PhrItemCategoryMaster ORDER BY ItemCategoryName";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        UpdateGridInfo(fMaster, "Step 1", dt);
                    }


                }
                else if (itemGroupTypeCode == 1)
                {

                    SetFieldsVisibleYN(fParameters, new[] { "INVSET462", "INVSET463", "INVSET464" }, "N");

                    SetFieldsVisibleYN(fParameters, new[] { "INVSET461", "INVSET4612", "INVSET4613" }, "Y");
                    
                    if (dept_id > 0)
                    {
                        
                        sql = $"select dbo.FBSTRCONCAT ('DOFIND>S', ItemSubCategoryId ) COMMAND, ItemSubCategoryName  AS 'Sub Item Group Name', ItemSubCategoryShortName AS 'Short Name', (CASE Active WHEN 1 THEN 'Active' ElSE 'In-Active' END) AS Status FROM PhrItemCategoryDetails  where ItemCategoryId = {dept_id}";
                        dt = sql.getDataTable();
                        if (dt.hasRow())
                        {
                            UpdateGridInfo(fMaster, "Step 1", dt);
                        }
                        else
                        {
                            sql = $"SELECT 'No Record' As 'Message' FROM Dual";
                            dt = sql.getDataTable();
                            UpdateGridInfo(fMaster, "Step 1", dt);

                        }
                    }
                    else
                    {

                        sql = $"select dbo.FBSTRCONCAT ('DOFIND>S', ItemSubCategoryId ) COMMAND, ItemSubCategoryName  AS 'Sub Item Group', ItemSubCategoryShortName AS 'Short Name', (CASE Active WHEN 1 THEN 'Active' ElSE 'In-Active' END) AS Status FROM PhrItemCategoryDetails";
                        dt = sql.getDataTable();
                        if (dt.hasRow())
                        {
                            UpdateGridInfo(fMaster, "Step 1", dt);
                        }
                    }

                }
                else
                {

                    SetFieldsVisibleYN(fParameters, new[] { "INVSET462", "INVSET463", "INVSET464", "INVSET461", "INVSET4612", "INVSET4613", "INVSET4614" }, "N");
                    UpdateGridInfo(fMaster, "Step 1", dt);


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


        //fromonload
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


            #region Grid Load
            try
            {

                var substr = findText.Substring(0, 1).ToUpper(); //D or S
                var id_code = findText.Substring(1, findText.Length - 1); //code


                if (substr == "D")
                {

                    sql = $"SELECT 0 AS itemGroupOrSubItemGroupType, ItemCategoryId AS intItemCategoryId, HospitalLocationId AS inyHospitalLocationId,ItemCategoryName AS chvItemCategoryName,  ItemCategoryShortName AS chvItemCategoryShortName,   CategoryTypeId AS intCategoryTypeId,    (CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS bitActive,EncodedBy AS intEncodedBy    FROM PhrItemCategoryMaster WHERE ItemCategoryId = '{id_code}'";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        MapDataTableToFormFields(dt, fParameters);
                    }
                }
                else if (substr == "S")
                {
                    var target7 = fParameters.FirstOrDefault(x => x.RID == "INVSET4614");
                    if (target7 != null)
                    {
                        target7.VisibleYN = "Y";
                    }

                    sql = $"SELECT 1 AS itemGroupOrSubItemGroupType, ItemSubCategoryId AS intItemSubCategoryId, ItemCategoryId AS intItemCategoryId,ItemSubCategoryName AS chvItemSubCategoryName,ItemSubCategoryShortName AS chvItemSubCategoryShortName, (CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END) AS bitactive, (CASE IsUnderSubCategory WHEN 'True' THEN '1'WHEN 'False' THEN '0' END) AS bitIsUnderSubCategory, MainParentId AS intMainParentId, ParentId AS intParentId FROM PhrItemCategoryDetails where ItemSubCategoryId = '{id_code}'";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        MapDataTableToFormFields(dt, fParameters);
                    }

                }
                else
                {
                    sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>D', ItemCategoryId) COMMAND, 'Item Group' AS 'Item Group/ Sub Item Group', ItemCategoryName AS 'Item Group/ Sub Group Name',ItemCategoryShortName AS 'Short Name',(CASE Active WHEN 1 THEN 'Active' ELSE 'In-Active' END) AS Status,(SELECT Status FROM StatusMaster WHERE     StatusId = PhrItemCategoryMaster.CategoryTypeId       AND StatusMaster.StatusType = 'ItemNature') AS 'Item Nature' FROM PhrItemCategoryMaster WHERE ItemCategoryId = {findText} UNION ALL SELECT dbo.FBSTRCONCAT ('DOFIND>S', ItemSubCategoryId) COMMAND, 'Sub Item Group' AS 'Item Group/ Sub Item Group', ItemSubCategoryName AS 'Item Group/ Sub Group Name',ItemSubCategoryShortName AS 'Short Name',(CASE Active WHEN 1 THEN 'Active' ELSE 'In-Active' END) AS Status,NULL AS 'Item Nature' FROM PhrItemCategoryDetails WHERE ItemSubCategoryId = {findText}";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        UpdateGridInfo(fMaster, "Step 1", dt);
                    }
                }



                ValueChanged(fParameters.FirstOrDefault(r => r.RID == "INVSET460" || r.RID == "INVSET461"), fParameters, fMaster, ParamValuesList, "", "", mSession);

                rvList[0] = findText;
            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }
            #endregion Grid Load

            return rvList;
        }

    }
}
