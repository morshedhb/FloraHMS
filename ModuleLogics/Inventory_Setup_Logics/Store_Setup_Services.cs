using FB_DB_Query;
using FBUtility;
using OfficeOpenXml.Style;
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

namespace Inventory_Setup_Logics
{
    class Store_Setup_Services
    {
        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();
            int UserLevel = mSession.CurrentUser.user_level;

            loadgrid(fParameters, fMaster, paramValuesList, mSession);
            fMaster.ShowAddRowYN = "N";

            rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = paramValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;
        }

        public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
             List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            DataTable dt = new DataTable();
            //p.ShowAddRowYN = "N";
            fMaster.ShowAddRowYN = "N";


            if (p.RID == "STRSET012")
            {
                string StoreList = fList.FirstOrDefault(r => r.RID == "STRSET012").FieldValue;
                string year = fList.FirstOrDefault(r => r.RID == "STRSET011").FieldValue;
                string FacilityId = fList.FirstOrDefault(r => r.RID == "STRSET013").FieldValue;

                if (year == "-1")
                {
                    vCode = "0";
                    vMsg = $@"Please enter year";
                    rv.vCode = vCode;
                    rv.vMsg = vMsg;
                    return rv;
                }
                if (FacilityId == "-1")
                {
                    vCode = "0";
                    vMsg = $@"Please enter Facility Id";
                    rv.vCode = vCode;
                    rv.vMsg = vMsg;
                    return rv;
                }

                if (!string.IsNullOrEmpty(StoreList))
                {

                    loadgrid(fList, fMaster, ParamValuesList, mSession);
                    fMaster.ShowAddRowYN = "N";
                }

                else
                {
                    vCode = "0";
                    vMsg = $@"Please enter StoreList";
                    rv.vCode = vCode;
                    rv.vMsg = vMsg;
                    return rv;

                }



            }

            #region LoadGrid

            fMaster.ShowAddRowYN = "N";

            #endregion

            rv.Fields = p;
            rv.Fields_List = fList;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }
        
        private void loadgrid(List<FormFields> fList, FormMaster fMaster, List<FieldValues> ParamValuesList, MySession mSession)

        {
            DMC_All_Class rv = new DMC_All_Class();
            FormFields p = new FormFields();
            string sql = "";
            DataTable dt = new DataTable();

            string year = fList.FirstOrDefault(r => r.RID == "STRSET011").FieldValue;
            string fid = fList.FirstOrDefault(r => r.RID == "STRSET013").FieldValue;
            string list = fList.FirstOrDefault(r => r.RID == "STRSET012").FieldValue;


            //string Role1= "";
            //if (Role1 == "select")
            //    Role1 = "0";
            sql = $@"SELECT sm.StatusId, sm.Status, sm.Code, CASE WHEN dn.Active = 1 THEN 1 ELSE 0 END AS Active 
            FROM StatusMaster sm 
            LEFT JOIN (SELECT DISTINCT dn.DocumentTypeId, dn.Active 
            FROM FyDocumentNo dn WITH (NOLOCK) 
            INNER JOIN DepartmentMain dm WITH (NOLOCK) 
            ON dn.StoreId = dm.DepartmentID 
            WHERE dn.StoreId = '" + list + "' AND dn.YearId = '" + year + "' AND dn.FacilityId = '" + fid + "' AND dn.HospitalLocationID = 1 ) dn ON sm.StatusId = dn.DocumentTypeId WHERE sm.StatusType IN('SaleSetupType', 'ReturnSetupType', 'InventoryTrans', 'LinenTrans') ORDER BY sm.Status, sm.SequenceNo;";


            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                fList.FirstOrDefault(r => r.RID == "STRSET019").gridFieldSource.Rows.Clear();

                for (int x = 0; x < dt.Rows.Count; x++)
                {

                    DataRow dr = fList.FirstOrDefault(r => r.RID == "STRSET019").gridFieldSource.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dr[i] = dt.Rows[x][i];

                    }
                    fList.FirstOrDefault(r => r.RID == "STRSET019").gridFieldSource.Rows.Add(dr);
                }
                fList.FirstOrDefault(r => r.RID == "STRSET019").resetGridUI();
                fList.FirstOrDefault(r => r.RID == "STRSET019").VisibleYN = "Y";
                fList.FirstOrDefault(r => r.RID == "STRSET019").ShowAddRowYN = "N";

                var RowIds = fList.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
                foreach (int rowId in RowIds)
                {
                    string enable = fList.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Active".toUpper()).value;

                    //string enable = fList.FirstOrDefault(r => r.RID == "GADMRR012").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName == "enable").value;
                    if (enable != "0" && !string.IsNullOrWhiteSpace(enable))
                    {
                        fList.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected = true;

                    }
                }


            }

        }
        
        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
         string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            try
            {
                var aaa = fParameters.FirstOrDefault(r => r.RID == "STRSET019" ).gridValueList.Where(x => x.isSelected == true).ToList();
                var RowIds = fParameters.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();


                string allIds = "";

                foreach(var a in aaa)
                {
                    string sId = a.value;
                    if(allIds.isNullOrEmpty())
                    {
                        allIds = $@"{allIds}{sId}";
                    }
                    else
                    {
                        allIds = $@"{allIds}~{sId}";
                    }
                }

                var storeId = int.Parse(fParameters.FirstOrDefault(x => x.RID == "STRSET012").FieldValue);
                var facilityId = int.Parse(fParameters.FirstOrDefault(x => x.RID == "STRSET013").FieldValue);
                var yearId = int.Parse(fParameters.FirstOrDefault(x => x.RID == "STRSET011").FieldValue);

                var hospitalLocationId = int.Parse(mSession.CurrentUser.branch_code);
                var active = 1;                
                var usercode = mSession.CurrentUser.user_code;
                var employeeId = mSession.CurrentUser.user_code;
                var chvErrorStatus = "";
                sql = $@"EXEC SP_SG_SaveUpdatePhrStoreMaster_DY '{hospitalLocationId}','{yearId}','{storeId}','{facilityId}','{active}','{usercode}','{employeeId}','{allIds}','{chvErrorStatus}'";
                dt = sql.getDataTable("SeegmaHMS");




                //string aasdf = "testValue";

                //foreach (int rowId in RowIds)
                //{
                //    int check = 0;
                //    string usercode = fParameters.FirstOrDefault(r => r.RID == "GADMRR011").FieldValue;
                //    int entry_user_code = mSession.CurrentUser.user_code;
                //    DateTime entry_date = mSession.ServerDate;
                //    //string role_id = fParameters.FirstOrDefault(r => r.RID == "GADMRR012").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName == "Role ID".toUpper()).value;
                //    string role_id = fParameters.FirstOrDefault(r => r.RID == "GADMRR012").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Role Id".toUpper()).value;
                //    bool isSelected = fParameters.FirstOrDefault(r => r.RID == "GADMRR012").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected;

                //    if (isSelected)
                //    {
                //        check = 1;
                //    }
                //    else
                //    {
                //        check = 0;
                //    }

                //    sql = $@"EXEC wsp_Report_user_role_assignInsertUp_dy '{usercode}','{role_id}','{check}','{entry_user_code}','{entry_date}','',''";
                //    dt = sql.getDataTable("SeegmaHMS");
                //    if (dt.hasRow())
                //    {
                //        vCode = dt.Rows[0]["vCode"].toString();
                //        vMsg = dt.Rows[0]["vMsg"].toString();

                //        if (vCode != "OK")
                //        {
                //            rv = $@"0~" + vMsg;
                //            return rv;
                //        }
                //    }
                //    else
                //    {
                //        //dbCon_Trn.RollBack();
                //        rv = $@"0~Operation Failed !!!";
                //        return rv;
                //    }
                //}


                rv = $@"1~" + "Recored Saved Successfully.";
                //loadgrid(fParameters, fMaster, ParamValuesList, mSession);
            }
            catch (Exception ex)
            {
                rv = ex.Message;
                rv = $@"0~" + "Recored Save Failed!";
            }

            return rv;
        }

    }
}

