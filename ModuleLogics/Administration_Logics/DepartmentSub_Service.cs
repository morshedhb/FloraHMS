using FB_DB_Query;
using FBUtility;
using System;
using System.Collections;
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
    public class DepartmentSub_Service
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
                string result  = fParameters.FirstOrDefault(r => r.RID == "ADMTOP02184").FieldValue;
                int dept_id = Convert.ToInt32(result);

                //Change
                if (p.RID == "ADMTOP02184")
                {

                    if (dept_id > 0)
                    {
                        sql = $"select dbo.FBSTRCONCAT ('DOFIND>', SubDeptId) COMMAND, SubName  AS 'Sub Departments' FROM DepartmentSub where DepartmentID = {dept_id}";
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
                            sql = $"SELECT 'There is no Sub Departments' As 'Message' FROM Dual";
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
                    else
                    {
                        sql = $"SELECT 'At First Select a Department' As 'Message' FROM Dual";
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
                //string ward_station = fParameters.FirstOrDefault(r => r.RID == "ADMTOP02184").FieldValue;
                //var ward_station = findText.Substring(0, 1).ToUpper(); //W or S
                var id_code = findText;//.Substring(1, findText.Length - 1); //code
                //dt = getDataTable_Ext($"EXEC SP_SG_SearchWardStation_DY '{findText[0]}'");
                

                sql = $"SELECT SubDeptId, DepartmentID, SubName,  DepartmentTypeId, (CASE Active WHEN 'True' THEN '1' WHEN 'False' THEN '0' END)    AS Active, FAAccountId, (CASE EmergencyChargesForOPD     WHEN 'True' THEN '1'     WHEN 'False' THEN '0'  END)    AS EmergencyChargesForOPD, (CASE EmergencyChargesForIPD     WHEN 'True' THEN '1'     WHEN 'False' THEN '0'  END)    AS EmergencyChargesForIPD, (SELECT TimeID FROM SVG_TimePicker WHERE DataValue = CAST(EmergencyChargesFromTime AS TIME)) AS EmergencyChargesFromTime, (SELECT TimeID FROM SVG_TimePicker WHERE DataValue = CAST(EmergencyChargesToTime AS TIME)) AS EmergencyChargesToTime FROM DepartmentSub Where SubDeptId = '{id_code}'";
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

                var target1 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02181");
                if (target1 != null)
                {
                    target1.VisibleYN = "N";
                }
                var target2 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP021833");
                if (target2 != null)
                {         
                    target2.VisibleYN = "Y";
                }

                string? selectedValue = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02181")?.FieldValue;

                string? lvlatype = ParamValuesList.FirstOrDefault(x => x.RID == "ADMTOP02181" && x.DataValue == selectedValue)?.DataText;
                fParameters.FirstOrDefault(r => r.RID == "ADMTOP021833").FieldValue = lvlatype;


                ValueChanged(fParameters.FirstOrDefault(r => r.RID == "ADMTOP02184"), fParameters, fMaster, ParamValuesList, "", "", mSession);
                    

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
