using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace DMC_API.DataSource
{
    public class wsp_getFormParameters
    {

        public DataTable Execute(Dictionary<string, object> param)
        {
            string FormID = param["@FormID"].toString().Trim();
            string userId = param["@userId"].toString().Trim();


            DataTable dt = new DataTable();

            DataTable rvDt = new DataTable();


            int dbTrnOpen = 0;
            //var db = DBCon.GetCon("ConStr");
            //var dbApp = DBCon.GetCon_App("ConStr");
            //var dbTrn = DBCon.GetCon("ConStr");

            var db = TFDataService.DBCon.GetCon_DMC("ConStr");
            var dbApp = TFDataService.DBCon.GetCon("ConStr");
            var dbTrn = TFDataService.DBCon.GetCon_DMC("ConStr");


            try
            {
                string sql = "";
                string databaseType = "DatabaseType".getSettingsValue();


                int LoopParameterIndex = 0;
                string LoopEnableYN = "";
                string LoopSessionToken = "";


                List<rvDt> rvList = new List<rvDt>();
                List<looptable_Dt> looptable = new List<looptable_Dt>();



                //           sql = string.Format(@"SELECT FormID,ParameterIndex,ParameterName,ParameterDataType,ParameterDataTypeLength,LengthAfterDecimal,enableYN,SessionValueToken,
                //CheckValueYN ,ColName,VisibleYN,DefaultValues,UniqueYN,NullYN,FindYN,
                //AutoCompleteTable,AutoCompleteColumn,AutoCompleteMultiSelectYN,AutoCompleteEnableFilterYN, EncryptYN,ShowReportYN,
                //Ref_Field_YN
                //            FROM FormFields WHERE FormID = '{0}' AND VisibleYN = 'Y' order by ParameterIndex", FormID);

                /* commented at 18-10-2021 >> because we will pickup all fields even VisibleYN = N
                sql = string.Format(@"SELECT a.RID ,
                a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
                a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
                a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
                a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
                a.btn_excelYN
                FROM wv_FormFields a,wv_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{0}' AND a.VisibleYN = 'Y' order by a.FieldIndex", FormID);
                */

                if (databaseType == "SQL")
                {
                    sql = string.Format(@"SELECT a.RID ,
                a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
                a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
                a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
                a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
                a.btn_excelYN,a.tbl_col_name,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_SCREENING' AND para_group = 'SCREENING' AND status = 1),'N') ScreeningYN,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_COPYCLEAR' AND para_group = 'COPYCLEAR' AND status = 1),'N') ClearValueWhileCopyYN,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_2NDCON' AND para_group = 'SECOND_CON' AND status = 1),'N') SecondConnectionYN,
'Y' CoreFieldYN,b.tab_col_no
                FROM wv_FormFields a,wv_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{0}' order by a.FieldIndex", FormID);
                }
                else // Oracle
                {
                    sql = string.Format(@"SELECT a.RID ,
                a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
                a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
                a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
                a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
                a.btn_excelYN,a.tbl_col_name,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_SCREENING' AND para_group = 'SCREENING' AND rownum <= 1 AND status = 1),'N') ScreeningYN,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_COPYCLEAR' AND para_group = 'COPYCLEAR' AND rownum <= 1 AND status = 1),'N') ClearValueWhileCopyYN,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_2NDCON' AND para_group = 'SECOND_CON' AND rownum <= 1 AND status = 1),'N') SecondConnectionYN,
'Y' CoreFieldYN,b.tab_col_no
                FROM wv_FormFields a,wv_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{0}' order by a.FieldIndex", FormID);

                }
                dt = db.GetDataTable(sql);

                if (databaseType == "SQL")
                {
                    sql = string.Format(@"SELECT a.RID ,
                a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
                a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
                a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
                a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
                a.btn_excelYN, a.tbl_col_name,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_SCREENING' AND para_group = 'SCREENING' AND status = 1),'N') ScreeningYN,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_COPYCLEAR' AND para_group = 'COPYCLEAR' AND status = 1),'N') ClearValueWhileCopyYN,
ISNULL((SELECT TOP 1 ISNULL(para_value,'N') FROM dbo.FX_Common_parameter WHERE para_id = a.RID+'_2NDCON' AND para_group = 'SECOND_CON' AND status = 1),'N') SecondConnectionYN,
'N' CoreFieldYN,b.tab_col_no
                FROM FX_FormFields a, FX_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{0}' order by a.FieldIndex", FormID);
                }
                else // Oracle
                {
                    sql = string.Format(@"SELECT a.RID ,
                a.FormID ,a.FieldIndex ,a.FieldCaption ,a.FieldDataType ,a.FieldDataTypeLength ,a.LengthAfterDecimal ,a.enableYN ,a.SessionValueToken ,
                a.CheckValueYN ,a.ColName ,a.VisibleYN ,a.DefaultValues ,a.UniqueYN ,a.NullYN ,a.FindYN ,a.AutoCompleteTable ,a.AutoCompleteColumn ,
                a.AutoCompleteMultiSelectYN ,a.AutoCompleteEnableFilterYN ,a.EncryptYN ,a.ShowReportYN ,a.Ref_Field_YN ,a.SortOrder ,a.TabID ,a.AutoCompleteQuery ,
                a.Change_Event_YN ,a.Update_Col_YN ,a.TBL_NAME ,a.FieldCaption_Islamic,b.TabName,a.Find_Query,a.DeveloperID,a.tSysDate,a.Left_Right,a.Control_Type,
                a.btn_excelYN, a.tbl_col_name,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_SCREENING' AND para_group = 'SCREENING' AND rownum <= 1 AND status = 1),'N') ScreeningYN,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_COPYCLEAR' AND para_group = 'COPYCLEAR' AND rownum <= 1 AND status = 1),'N') ClearValueWhileCopyYN,
NVL((SELECT NVL(para_value,'N') FROM FX_Common_parameter WHERE para_id = a.RID||'_2NDCON' AND para_group = 'SECOND_CON' AND rownum <= 1 AND status = 1),'N') SecondConnectionYN,
'N' CoreFieldYN,b.tab_col_no
                FROM FX_FormFields a, FX_FormTabs b WHERE a.TabID = b.TabID AND a.FormID = '{0}' order by a.FieldIndex", FormID);

                }

                DataTable dt_ext = dbApp.GetDataTable(sql);

                foreach(DataColumn dc in dt.Columns)
                {
                    dc.ReadOnly = false;
                }
                foreach(DataColumn dc in dt_ext.Columns)
                {
                    dc.ReadOnly = false;
                }




                if (dt.hasRow())
                {
                    if (dt_ext.hasRow())
                    {
                        foreach (DataRow dr in dt_ext.Rows)
                        {
                            string rid = dr["RID"].toString();
                            DataRow[] rowArray = dt.Select($@"RID = '{rid}'");

                            if (rowArray.Length > 0)
                            {
                                if (rowArray[0]["CheckValueYN"].toString() != "R")
                                {
                                    foreach (DataColumn dc in dt_ext.Columns)
                                    {
                                        //Modifying Core Fields
                                        rowArray[0][dc.ColumnName] = dr[dc.ColumnName];
                                    }
                                }
                                rowArray[0]["CoreFieldYN"] = "Y";
                            }
                            else
                            {
                                //Adding Local Field
                                DataRow r = dt.NewRow();

                                foreach (DataColumn dc in dt_ext.Columns)
                                {
                                    r[dc.ColumnName] = dr[dc.ColumnName];
                                }
                                r["CoreFieldYN"] = "N";
                                dt.Rows.Add(r);
                            }
                        }
                    }
                }
                else
                {
                    dt = dt_ext;
                }











                try
                {
                    rvList = dt.ToConvetList<rvDt>();

                    foreach (rvDt rv in rvList)
                    {
                        if (rv.Ref_Field_YN.isNullOrEmpty())
                        {
                            rv.Ref_Field_YN = "N";
                        }
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }


                if (rvList.Count > 0)
                {
                    foreach (rvDt rv in rvList)
                    {
                        rv.ReportHasParameterYN = "Y";
                    }
                }
                else
                {
                    rvDt rv = new rvDt();

                    rv.ReportHasParameterYN = "N";
                    rv.FormID = FormID;

                    rvList.Add(rv);
                }



                if (rvList.Count <= 0)
                {
                    rvDt rv = new rvDt();

                    rv.ReportHasParameterYN = "X";
                    rv.FormID = FormID;

                    rvList.Add(rv);
                }

                /*
                sql = string.Format(@"SELECT * FROM FormFieldAutoFill WHERE FormID = '{0}'", FormID);
                dt = db.GetDataTable(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        string AutoFillFormID = dr["FormID"].toString();
                        int AutoFillParameterIndex = dr["FieldIndex"].toInt32();

                        foreach (rvDt rv in rvList)
                        {
                            if (rv.FormID == AutoFillFormID && rv.FieldIndex == AutoFillParameterIndex)
                            {
                                rv.AutoFillTriggerYN = "Y";
                            }
                        }
                    }
                }
                */





                db = TFDataService.DBCon.GetCon_DMC("ConStr");
                sql = string.Format(@"SELECT * FROM wv_FormFieldValues WHERE FormID = '{0}' ", FormID);
                DataTable dd_dt = db.GetDataTable(sql);

                if (dd_dt.hasRow())
                {
                    foreach (DataRow dr in dd_dt.Rows)
                    {
                        string rid = dr["RID"].toString();

                        if (rvList.Any(r => r.RID == rid))
                        {
                            //rvList.FirstOrDefault(r => r.RID == rid).Control_Type = "DD";//commented at 07-01-2025
                            var a = rvList.FirstOrDefault(r => r.RID == rid);
							if (rvList.Any(r => r.RID == a.Control_Type))
							{
								rvList.FirstOrDefault(r => r.RID == rid).Control_Type = rvList.FirstOrDefault(r => r.RID == rid).Control_Type + ">>DD";
							}
							else
                            {
								rvList.FirstOrDefault(r => r.RID == rid).Control_Type = "DD";
							}
                        }
                    }
                }


                dbApp = TFDataService.DBCon.GetCon("ConStr");
                sql = string.Format(@"SELECT * FROM FX_FormFieldValues WHERE FormID = '{0}' ", FormID);
                DataTable dd_dt_ext = dbApp.GetDataTable(sql);

                if (dd_dt_ext.hasRow())
                {
                    foreach (DataRow dr in dd_dt_ext.Rows)
                    {
                        string rid = dr["RID"].toString();

                        if (rvList.Any(r => r.RID == rid))
                        {
                            rvList.FirstOrDefault(r => r.RID == rid).Control_Type = "DD";
                        }
                    }
                }








                rvDt = rvList.ToDataTable();








            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                throw ex;

            }

            if (dbTrnOpen > 0)
            {
                dbTrn.CommitTransaction();
                dbTrnOpen = 0;
            }

            return rvDt;
        }



        private class rvDt
        {
            public string RID { get; set; }
            public string ReportHasParameterYN { get; set; } = "N";
            public string FormID { get; set; }
            public string DeveloperID { get; set; }
            public int FieldIndex { get; set; }
            public string FieldCaption { get; set; }
            public string FieldDataType { get; set; }
            public int FieldDataTypeLength { get; set; }
            public int LengthAfterDecimal { get; set; }
            public string enableYN { get; set; }
            public string SessionValueToken { get; set; }
            public string CheckValueYN { get; set; }
            public string ColName { get; set; }
            public string VisibleYN { get; set; }
            public string DefaultValues { get; set; }
            public string UniqueYN { get; set; }
            public string NullYN { get; set; }
            public string FindYN { get; set; }
            public string AutoCompleteTable { get; set; }
            public string AutoCompleteColumn { get; set; }
            public string AutoCompleteMultiSelectYN { get; set; }
            public string AutoCompleteEnableFilterYN { get; set; }
            public string EncryptYN { get; set; }
            public string ShowReportYN { get; set; }
            public string AutoFillTriggerYN { get; set; }
            public string Ref_Field_YN { get; set; } = "N";
            public string SortOrder { get; set; }
            public string TabID { get; set; }
            public string AutoCompleteQuery { get; set; }
            public string Change_Event_YN { get; set; }
            public string Update_Col_YN { get; set; }
            public string TBL_NAME { get; set; }
            public string FieldCaption_Islamic { get; set; }
            public string TabName { get; set; }
            public string Find_Query { get; set; }
            public DateTime tSysDate { get; set; }
            public string Left_Right { get; set; }
            public string Control_Type { get; set; }
            public string btn_excelYN { get; set; }
            public string tbl_col_name { get; set; }
            public string ScreeningYN { get; set; }
            public string ClearValueWhileCopyYN { get; set; } = "N";
            public string SecondConnectionYN { get; set; } = "N";
            public string CoreFieldYN { get; set; } = "N";
            public string tab_col_no { get; set; }

        }

        private class looptable_Dt
        {
            public int FieldIndex { get; set; }
            public string SessionValueToken { get; set; }
            public int isProcessed { get; set; }

        }

    }
}
