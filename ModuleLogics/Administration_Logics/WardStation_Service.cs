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
    public class WardStation_Service
    {

        // Grid Method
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
                string ward_station = fParameters.FirstOrDefault(r => r.RID == "ADMTOP021010").FieldValue;


                //Change
                if (p.RID == "ADMTOP021010")
                {

                    if (ward_station.isNullOrEmpty() || ward_station == "0")
                    {
                        var target2 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02102");
                        if (target2 != null)
                        {
                            target2.VisibleYN = "Y";
                        }

                        var target3 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02103");
                        if (target3 != null)
                        {
                            target3.VisibleYN = "Y";
                        }

                        var target4 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02104");
                        if (target4 != null)
                        {
                            target4.VisibleYN = "Y";
                        }

                        var target5 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02105");
                        if (target5 != null)
                        {
                            target5.VisibleYN = "Y";
                        }

                        var target6 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02106");
                        if (target6 != null)
                        {
                            target6.VisibleYN = "Y";
                        }

                        var target7 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP021011");
                        if (target7 != null)
                        {
                            target7.VisibleYN = "N";
                        }

                        sql = $"select dbo.FBSTRCONCAT('DOFIND>W',WardId) COMMAND,WardId as intWardId,WardShortName as chrShortName,WardName as chrWardName,WardIncharge as chrWardIncharge,BlockName as chrBlockname,FloorNo as chrFloorNo,0 as Ward_Station from WardMaster";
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
                    else
                    {

                        var target2 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02102");
                        if (target2 != null)
                        {
                            target2.VisibleYN = "N";
                        }

                        var target3 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02103");
                        if (target3 != null)
                        {
                            target3.VisibleYN = "N";
                        }

                        var target4 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02104");
                        if (target4 != null)
                        {
                            target4.VisibleYN = "N";
                        }

                        var target5 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02105");
                        if (target5 != null)
                        {
                            target5.VisibleYN = "N";
                        }

                        var target6 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP02106");
                        if (target6 != null)
                        {
                            target6.VisibleYN = "N";
                        }

                        var target7 = fParameters.FirstOrDefault(x => x.RID == "ADMTOP021011");
                        if (target7 != null)
                        {
                            target7.VisibleYN = "Y";
                        }


                        sql = $"select  dbo.FBSTRCONCAT('DOFIND>S',Id) COMMAND,Id as intWardStationId, StationName as chvStationName,1 as Ward_Station from WardStationMaster";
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

        #region Loss focus Event Method example

        //public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
        //   List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        //{
        //	DMC_All_Class rv = new DMC_All_Class();
        //	string sql = "";
        //	string apiUrl = "";
        //	SpExecute_Entity pObj = new SpExecute_Entity();
        //	DataTable dt = new DataTable();

        //	#region Customer Name

        //	if (p.FieldIndex == 23)
        //	{
        //		//Your logics
        //	}


        //	#endregion






        //	rv.Fields = p;
        //	rv.Fields_List = fList;
        //	rv.paramValuesList = ParamValuesList;
        //	rv.fMaster = fMaster;
        //	rv.vCode = vCode;
        //	rv.vMsg = vMsg;

        //	return rv;

        //}


        #endregion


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
                //string ward_station = fParameters.FirstOrDefault(r => r.RID == "ADMTOP021010").FieldValue;
                var ward_station = findText.Substring(0, 1).ToUpper(); //W or S
                var id_code = findText.Substring(1, findText.Length-1); //code
                //dt = getDataTable_Ext($"EXEC SP_SG_SearchWardStation_DY '{findText[0]}'");

                if (ward_station == "W")
                {
                    sql = $"select WardId as intWardId,WardShortName as chrShortName,WardName as chrWardName,WardIncharge as chrWardIncharge,BlockName as chrBlockname,FloorNo as chrFloorNo,0 as Ward_Station from WardMaster where WardId= '{id_code}'";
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
                }

                else if (ward_station == "S")
                {
                    sql = $"select Id as intWardStationId, StationName as chvStationName,1 as Ward_Station from WardStationMaster where id= '{id_code}'";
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

                }

                ValueChanged(fParameters.FirstOrDefault(r => r.RID == "ADMTOP021010"), fParameters, fMaster, ParamValuesList, "", "", mSession);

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
