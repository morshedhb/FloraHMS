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
    public class PurchaseOrderNotes_Service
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

                var itemGroupTypeCode = fParameters.FirstOrDefault(r => r.RID == "INVSET02219").FieldValue;
                var dept_id = fParameters.FirstOrDefault(r => r.RID == "INVSET02214").FieldValue;


                //Change
                if (p.RID == "INVSET02219" || p.RID == "INVSET02214")
                {

                    if (itemGroupTypeCode != null && dept_id != null)
                    {

                        sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>', NotesId) COMMAND, Notes AS Notes, (CASE WHEN DefaultApplicable = 'True' THEN 'Yes' ELSE 'No' END) AS 'Default Applicable', (CASE WHEN Active = 'True' THEN 'Active' ELSE 'In-Active' END) AS Active FROM dbo.PhrPONotes WHERE FormFlag = '{itemGroupTypeCode}' AND Flag = '{dept_id}'";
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

            //var po = fParameters.FirstOrDefault(r => r.RID == "INVSET02219").FieldValue;
            //if (po == null) 
            //{
            //    po = "PO";
            //}
            //var flag = fParameters.FirstOrDefault(r => r.RID == "INVSET02214").FieldValue;
            //if (flag == null)
            //{
            //    flag = "D";
            //}

            sql = $"SELECT dbo.FBSTRCONCAT ('DOFIND>', NotesId) COMMAND, Notes AS Notes, (CASE WHEN DefaultApplicable = 'True' THEN 'Yes' ELSE 'No' END) AS 'Default Applicable', (CASE WHEN Active = 'True' THEN 'Active' ELSE 'In-Active' END) AS Active FROM dbo.PhrPONotes WHERE FormFlag ='PO' AND Flag = 'D'";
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


                sql = $"SELECT NotesId AS intNotesId, HospitalLocationId AS inyHospitalLocationId, StoreTypeId AS intStoreTypeId, Notes AS chvNotes, Flag AS Chvflag, (CASE WHEN DefaultApplicable = 'True' THEN 1 ELSE 0 END) AS bitDefault, (CASE WHEN t1.Active = 'True' THEN 1 ELSE 0 END) AS bitActive, facilityid AS intFacilityId, FormFlag AS chvfFlag FROM dbo.PhrPONotes t1   LEFT JOIN StatusMaster t2 ON t1.StoreTypeId = t2.StatusId WHERE t1.Active = CASE WHEN t1.Active = 0 THEN t1.Active ELSE 1 END    AND t1.NotesId =        CASE WHEN '{id_code}' > 0 THEN '{id_code}' ELSE t1.NotesId END";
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


                ValueChanged(fParameters.FirstOrDefault(r => r.RID == "INVSET02214"), fParameters, fMaster, ParamValuesList, "", "", mSession);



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
