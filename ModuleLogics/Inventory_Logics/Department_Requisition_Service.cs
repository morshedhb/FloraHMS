using FB_DB_Query;
using FBUtility;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Inventory_Logics
{
    public class Department_Requisition_Service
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
                GridDataSource = dataSource,
                Grid_Div_Class = "dep_grid_style"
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
            string apiUrl = string.Empty;
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            string? fieldValue = string.Empty;
            string? Item_Id = fParameters.FirstOrDefault(r => r.RID == "INV060519")?.FieldValue;
            string? Item_Qty = fParameters.FirstOrDefault(r => r.RID == "INV060520")?.FieldValue;
            string? Item_Remark = fParameters.FirstOrDefault(r => r.RID == "INV060521")?.FieldValue;
            string? Item_Urgent = fParameters.FirstOrDefault(r => r.RID == "INV060522")?.FieldValue;

            string? intHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "INV06052")?.FieldValue;
            string? intFacilityFromId = fParameters.FirstOrDefault(r => r.RID == "INV06053")?.FieldValue;
            string? intDepartmentFromId = fParameters.FirstOrDefault(r => r.RID == "INV06054")?.FieldValue;
            string? intFacilityToId = fParameters.FirstOrDefault(r => r.RID == "INV06055")?.FieldValue;
            string? intDepartmentToId = fParameters.FirstOrDefault(r => r.RID == "INV06056")?.FieldValue;
            string? intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060510")?.FieldValue;
            string? intGenericId = fParameters.FirstOrDefault(r => r.RID == "INV060518")?.FieldValue;
            intGenericId = intGenericId == "-1" ? "0" : intGenericId;

            if (p.RID == "INV06054")
            {

                sql = $@"exec SP_SG_GetStoreToChangefromWard_DY {intHospitalLocationId}, {intFacilityFromId}, 'Department Issue', '0', {intDepartmentFromId}";
                
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please Select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV06056");

                    foreach (DataRow dr in dt.Rows)
                    {
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV06056";
                        fv.DataText = dr["DataText"].toString();
                        fv.DataValue = dr["DataValue"].toString();

                        ParamValuesList.Add(fv);
                    }
                }
            }

            if (p.RID == "INV06056" || p.RID == "INV060518")
            {
                sql = $@"exec SP_SG_GetPhrItemMasterList_DY_MB_1 '{intFacilityFromId}','{intDepartmentToId}','{intHospitalLocationId}','{intEncodedBy}','{intDepartmentFromId}','{intGenericId}'" ;
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please Select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV060519");

                    foreach (DataRow dr in dt.Rows)
                    {
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV060519";
                        fv.DataText = dr["DataText"].toString();
                        fv.DataValue = dr["DataValue"].toString();

                        ParamValuesList.Add(fv);
                    }
                }
            }


            if (p.RID == "INV060517")
            {
                if (!Item_Id.isNullOrEmpty() && !Item_Qty.isNullOrEmpty() && Item_Qty.toInt32() > 0 )
                {
                    AddOrUpdateGridRow(fMaster, Item_Id, Item_Qty, Item_Remark, Item_Urgent, null, fParameters, ParamValuesList, null, ref vCode, ref vMsg);

                }
                else
                {
                    vCode = "0";
                    if (Item_Id.isNullOrEmpty())
                    {
                        vMsg = "Item not selected!!!";
                    }
                    else
                    {
                        vMsg = "Quantity not Entered !!!";
                    }
                }
            }

            if (p.TabID == 1014 && p.RID == "INV060537")
            {
                var fFacility = fParameters.FirstOrDefault(r => r.RID == "INV060538")?.FieldValue;
                var StoreId = fParameters.FirstOrDefault(r => r.RID == "INV060539")?.FieldValue;
                if (StoreId.toInt32() <= 0)
                {
                    vCode = "-1";
                    vMsg = "Select Store ";

                }
                else
                {
                    DataTable dtSerach = new DataTable();
                    var InNo = fParameters.FirstOrDefault(r => r.RID == "INV060527")?.FieldValue;
                    InNo = InNo.isNullOrEmpty() ? InNo = "NULL" : InNo;
                    var fDateObj = fParameters.FirstOrDefault(r => r.RID == "INV060528")?.FieldDateValue;
                    var fDate = fDateObj != null ? ((DateTime)fDateObj).ToString("yyyy-MM-dd") : null;
                    var tDateObj = fParameters.FirstOrDefault(r => r.RID == "INV060529")?.FieldDateValue;
                    var tDate = tDateObj != null ? ((DateTime)tDateObj).ToString("yyyy-MM-dd") : null;
                    var indentStatus = fParameters.FirstOrDefault(r => r.RID == "INV060530")?.FieldValue;
                    indentStatus = indentStatus.toInt32() >= 0 ? indentStatus = "NULL" : indentStatus;
                    var indentType = fParameters.FirstOrDefault(r => r.RID == "INV060531")?.FieldValue;
                    indentType = indentType.toInt32() >= 0 ? indentType = "NULL" : indentType;
                    var appStatus = fParameters.FirstOrDefault(r => r.RID == "INV060532")?.FieldValue;
                    var urgentType = fParameters.FirstOrDefault(r => r.RID == "INV060533")?.FieldValue;
                    var toFacility = fParameters.FirstOrDefault(r => r.RID == "INV060534")?.FieldValue;
                    var toDepartment = fParameters.FirstOrDefault(r => r.RID == "INV060535")?.FieldValue;
                    var RequestedBy = fParameters.FirstOrDefault(r => r.RID == "INV060536")?.FieldValue; //fParameters.FirstOrDefault(r => r.RID == "INV060536")?.FieldValue;
                    RequestedBy = RequestedBy == "-1" ? RequestedBy = "0" : RequestedBy;

                    sql = $@"exec SP_SG_GetDEPIndentList_DY '{intHospitalLocationId}', {InNo}, '{fFacility}', '{StoreId}','{toFacility}','{toDepartment}', '{RequestedBy}',{indentStatus},{indentType},'{appStatus}','{fDate}','{tDate}','0','{intEncodedBy}',''";
                    dtSerach = sql.getDataTable();

                    if (dtSerach.hasRow())
                    {
                        UpdateGridInfo(fMaster, "Search", dtSerach);
                    }
                    else
                    {

                    }
                    
                }

            }

            rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }
        private void AddOrUpdateGridRow(FormMaster fMaster,string Item_Id,string Item_Qty,string Item_Remark,string Item_Urgent, string Item_Qty7, List<FormFields> fParameters,List<FieldValues> ParamValuesList,string fieldValue,ref string vCode,ref string vMsg
)
        {
            if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
            {
                InFormGrid? existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                var existingRow = GridDt.AsEnumerable()
                    .FirstOrDefault(r => r["Item_Id"]?.ToString() == Item_Id);

                if (existingRow == null)
                {
                    CreateGridRow(GridDt, Item_Id, Item_Qty, Item_Remark, Item_Urgent, Item_Qty7, fParameters, ParamValuesList, fieldValue, fMaster, existingGrid);
                }
                else
                {
                    vCode = "0";
                    vMsg = "Item already exists in the grid. Please remove the existing item before adding a new one.";
                }
            }
            else
            {

                DataTable GridDt = new DataTable();

                GridDt.Columns.Add("COMMAND");
                GridDt.Columns.Add("Sno");
                GridDt.Columns.Add("Item_Id");
                GridDt.Columns.Add("Item_Name");
                GridDt.Columns.Add("Unit_Id");
                GridDt.Columns.Add("Unit");
                GridDt.Columns.Add("Quantity");
                //GridDt.Columns.Add("INPUT>Quantity");
                GridDt.Columns.Add("Pending_Qty");
                GridDt.Columns.Add("Last_Price");
                GridDt.Columns.Add("Remarks");
                GridDt.Columns.Add("Urgent");
                GridDt.Columns.Add("Cons.Qty._(7_Days)");
                GridDt.Columns.Add("Cons.Qty._(30_Days)");
                //GridDt.Columns.Add("Generic_Stock_Login_Store");
                //GridDt.Columns.Add("Generic_Consumption_Login_Store");
                //GridDt.Columns.Add("Generic_Global_Stock");
                //GridDt.Columns.Add("ROL");
                //GridDt.Columns.Add("Generic_Stock_To_Store");
                //GridDt.Columns.Add("Stock_Qty_Login_Store");


                CreateGridRow(GridDt, Item_Id, Item_Qty, Item_Remark, Item_Urgent, Item_Qty7, fParameters, ParamValuesList, fieldValue, fMaster);
            }
        }
        private void CreateGridRow(DataTable gridDt, string itemId, string itemQty, string itemRemark, string itemUrgent, string itemCQty7, List<FormFields> fParameters, List<FieldValues> paramValuesList, string fieldValue, FormMaster fMaster, InFormGrid? existingGrid = null)
        {
            DataRow gdr = gridDt.NewRow();
            int slNo = gridDt.Rows.Count + 1;
            gdr["Sno"] = slNo;
            gdr["Item_Id"] = itemId;

            string sql;
            DataTable dt;

            var intIndentId = fParameters.FirstOrDefault(r => r.RID == "INV06050")?.FieldValue.toInt32();
            var intHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "INV06052")?.FieldValue;
            var intFacilityFromId = fParameters.FirstOrDefault(r => r.RID == "INV06053")?.FieldValue;
            var intDepartmentFromId = fParameters.FirstOrDefault(r => r.RID == "INV06054")?.FieldValue;
            var intFacilityToId = fParameters.FirstOrDefault(r => r.RID == "INV06055")?.FieldValue;
            var intDepartmentToId = fParameters.FirstOrDefault(r => r.RID == "INV06056")?.FieldValue;
            var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060510")?.FieldValue;
            

            sql = $@"SELECT ItemName FROM PhrItemMaster WHERE ItemId = '{itemId}'";
            dt = sql.getDataTable();
            var itemName = dt.hasRow() ? dt.Rows[0][0].toString() : null;

            sql = $@"exec SP_SG_GetItemSubCategoryShortName_DY '{itemId}',''";
            dt = sql.getDataTable();
            var fieldValue1 = dt.hasRow() ? dt.Rows[0][0].toString() : null;
            gdr["Item_Name"] = fieldValue1 + " - " + itemName;

            sql = $@"exec SP_SG_GetItemUnitName_DY '{itemId}'";
            dt = sql.getDataTable();

            gdr["Unit_Id"] = dt.hasRow() ? dt.Rows[0][2].toString() : null;
            gdr["Unit"] = dt.hasRow() ? dt.Rows[0][3].toString() : null;

            gdr["Quantity"] = itemQty;
            //gdr["INPUT>Quantity"] = itemQty;
            
                                   
            sql = $@"exec SP_SG_DepIndentItemPendingQty_DY {intDepartmentFromId},{intFacilityFromId},'{itemId}',{intFacilityFromId},{intIndentId}";
            dt = sql.getDataTable();
            gdr["Pending_Qty"] = dt.hasRow() ? dt.Rows[0][0].toString() : "0.00";

            sql = $@"exec SP_SG_GetLastGRNMRP_DY '{itemId}'";
            dt = sql.getDataTable();
            gdr["Last_Price"] = dt.hasRow() ? dt.Rows[0][1].toString() : "0.00";
                        
            gdr["Remarks"] = itemRemark;
            gdr["Urgent"] = itemUrgent == "1" ? "Y" : null;
            
            sql = $@"exec SP_SG_GetWeeklyMonthlyConsumption_DY {intHospitalLocationId},{intFacilityFromId},'{intDepartmentFromId}','{itemId}',{intDepartmentToId}";
            dt = sql.getDataTable();
            if (!itemCQty7.isNullOrEmpty())
            {
                gdr["Cons.Qty._(7_Days)"] = itemCQty7;
            }
            else
            {
                gdr["Cons.Qty._(7_Days)"] = dt.hasRow() && !dt.Rows[0][1].toString().isNullOrEmpty() ? dt.Rows[0][1].toString() : "0.00";
            }
            gdr["Cons.Qty._(30_Days)"] = dt.hasRow() && !dt.Rows[0][2].toString().isNullOrEmpty() ? dt.Rows[0][2].toString() : "0.00";
            gdr["COMMAND"] = $@"REMOVE>{slNo.ToString()}";


            gridDt.Rows.Add(gdr);

            InFormGrid gridInfo = new InFormGrid();

            List<InFormGridAttributes> attList = new List<InFormGridAttributes>();
            //attList.Add(new InFormGridAttributes("CELL_STYLE", "Cons.Qty._(7_Days)", $@"text-align:left; width:30px; white-space: nowrap; text-align:left;"));
            //attList.Add(new InFormGridAttributes("CELL_STYLE", "Cons.Qty._(30_Days)", $@"text-align:left; width:30px; white-space: nowrap; text-align:left;"));
            attList.Add(new InFormGridAttributes("CELL_STYLE", "Item_Id", "display:none;"));
            attList.Add(new InFormGridAttributes("CELL_STYLE", "Unit_Id", "display:none;"));
       

            gridInfo.gridAttributes = attList;
            gridInfo.Grid_Div_Class = "dep_grid_style";
            gridInfo.copy_colStyleToCell_YN = "Y";

            gridInfo.grid_id = 0;
            gridInfo.TabName = "Dept Requisition";
            gridInfo.GridDataSource = gridDt;

            if (existingGrid == null)
                existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);

            if (existingGrid != null)
            {
                fMaster.ShowGridInfo.Remove(existingGrid);
            }
            fMaster.ShowGridInfo?.Add(gridInfo);
        }

        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();



            var id = mSession.CurrentUser.user_code;
            sql = $@"SELECT ISNULL(FirstName, '') + ISNULL(' ' + MiddleName, '') + ISNULL(' ' + LastName, '') + ISNULL(' [' + EmployeeNo + ']', '') AS eName FROM Employee WHERE ID = (SELECT EmpID FROM USERS WHERE ID = {id} )";
            dt = sql.getDataTable();
            var empField = fParameters.FirstOrDefault(r => r.RID == "INV060523");
            if (dt.hasRow() && empField != null)
            {
                empField.FieldValue = dt.Rows[0][0].toString();
            }
                
            sql = $@"exec SP_SG_GetEmployeeList_DY";

            dt = sql.getDataTable();

            if (dt.hasRow())
            {
                DataRow nrow = dt.NewRow();
                nrow["DataText"] = "[ Select ]";
                nrow["DataValue"] = "-1";
                dt.Rows.InsertAt(nrow, 0);
                paramValuesList.RemoveAll(x => x.RID == "INV060536");

                foreach (DataRow dr in dt.Rows)
                {
                    FieldValues fv = new FieldValues();
                    fv.RID = "INV060536";
                    fv.DataText = dr["DataText"].toString();
                    fv.DataValue = dr["DataValue"].toString();

                    paramValuesList.Add(fv);
                }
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
            string vCode = ""; 
            string vMsg = "";
            DataTable dt = new DataTable();


            #region Grid Load
            try
            {
                sql = $@"exec SP_SG_GetDepIndent_DY '{findText}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    MapDataTableToFormFields(dt, fParameters);
                    SetFieldsVisibleYN(fParameters, new[] { "INV060526", "INV060525" }, "Y");
                }
                sql = $@"exec SP_SG_GetDepIndentItemList_DY '{findText}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var fieldValue = "";
                        var dItem_Id = dt.Rows[i][1].toString();
                        var dItem_Qty = dt.Rows[i][3].toString();
                        var dItem_Remark = dt.Rows[i][4].toString();
                        var dItem_Urgent = dt.Rows[i][5].toString();
                        var dItem_Qty7 = dt.Rows[i][6].toString();

                        AddOrUpdateGridRow(fMaster, dItem_Id, dItem_Qty, dItem_Remark, dItem_Urgent, dItem_Qty7, fParameters, ParamValuesList, null, ref vCode, ref vMsg);
                        
                        
                    }

                }
                
            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }
            

            return rvList;
            #endregion Grid Load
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

                DataTable? fullgridDt = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0)?.GridDataSource;
                
                if (fullgridDt.hasRow())
                {
                    string? xmlGridData = "";

                    for (int i = 0; i < fullgridDt.Columns.Count-1; i++)
                    {
                        fullgridDt.Columns[i+1].ColumnName = $@"c{i + 1}";
                    }
                    DataSet ds = new DataSet("DepIndentSet");
                    ds.Tables.Add(fullgridDt);
                    fullgridDt.TableName = "DepIndentData";
                    using (StringWriter sw = new StringWriter())
                    {
                        fullgridDt.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                        xmlGridData = sw.ToString().Replace(",", "^");
                    }

                    var intIndentId = fParameters.FirstOrDefault(r => r.RID == "INV06050")?.FieldValue.toInt32();
                    var intHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "INV06052")?.FieldValue;
                    var intFacilityFromId = fParameters.FirstOrDefault(r => r.RID == "INV06053")?.FieldValue;
                    var intDepartmentFromId = fParameters.FirstOrDefault(r => r.RID == "INV06054")?.FieldValue;
                    var intFacilityToId = fParameters.FirstOrDefault(r => r.RID == "INV06055")?.FieldValue;
                    var intDepartmentToId = fParameters.FirstOrDefault(r => r.RID == "INV06056")?.FieldValue;
                    var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060510")?.FieldValue;
                    var chrProcessStatus = fParameters.FirstOrDefault(r => r.RID == "INV06059")?.FieldValue;
                    chrProcessStatus = chrProcessStatus.isNullOrEmpty() ? "O" : chrProcessStatus;
                    string? chvIndentRemarks = fParameters.FirstOrDefault(r => r.RID == "INV06058")?.FieldValue;
                    chvIndentRemarks = chvIndentRemarks.isNullOrEmpty() ? null : chvIndentRemarks.Replace(",", "^");

                    sql = $@"exec SP_SG_SaveUpdateDEPIndent_DY '{intIndentId}','','{intHospitalLocationId}','{intFacilityFromId}','{intDepartmentFromId}','{intFacilityToId}','{intDepartmentToId}','{intEncodedBy}','{chvIndentRemarks}' ,'{chrProcessStatus}','{intEncodedBy}','0','{xmlGridData}','0','','0',''";

                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        vCode = dt.Rows[0][0].toString();
                        vMsg = dt.Rows[0][1].toString();
                    }
                    else
                    {
                        vCode = "0";
                        vMsg = "No Data Found!!!";
                    }

                }
                else
                {
                    vCode = "0";
                    vMsg = "No Items in the grid to save !!!";
                }


                #region comment
                //var aaa = fParameters.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.Where(x => x.isSelected == true).ToList();
                //var RowIds = fParameters.FirstOrDefault(r => r.RID == "STRSET019").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();


                //string allIds = "";

                //foreach (var a in aaa)
                //{
                //    string sId = a.value;
                //    if (allIds.isNullOrEmpty())
                //    {
                //        allIds = $@"{allIds}{sId}";
                //    }
                //    else
                //    {
                //        allIds = $@"{allIds}~{sId}";
                //    }
                //}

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

                #endregion


                rv = $@"{vCode}~" + vMsg;
                //loadgrid(fParameters, fMaster, ParamValuesList, mSession);
            }
            catch (Exception ex)
            {
                rv = ex.Message;
                rv = $@"0~ " + ex.Message;

            }

            return rv;
        }
        #region Morshed
        //public string RemoveCommand(string CommandName,FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, List<Form_Operation> fOperation,string refNo)
        //{
        //    if (CommandName != "REMOVE" || fMaster?.ShowGridInfo == null)
        //        return "";

        //    // Find the grid with grid_id == 0
        //    var grid = fMaster.ShowGridInfo.FirstOrDefault(x => x.grid_id == 0);
        //    if (grid?.GridDataSource == null)
        //        return "0~No grid found";

        //    // Remove the row by refNo
        //    bool rowRemoved = RemoveRowByCommand(grid.GridDataSource, refNo);

        //    if (rowRemoved)
        //    {
        //        // Update the grid info in fMaster
        //        string tabName = "Step 1";
        //        var oldGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == tabName);
        //        if (oldGrid != null)
        //            fMaster.ShowGridInfo.Remove(oldGrid);

        //        var newGrid = new InFormGrid
        //        {
        //            TabName = tabName,
        //            GridDataSource = grid.GridDataSource,
        //            grid_id = 0,
        //            ShowExportExcelButton = false,
        //            ShowClearDataButton = false
        //        };
        //        fMaster.ShowGridInfo.Add(newGrid);
        //        fMaster.resetGridUI();
        //        return "1~Remove successfully";
        //    }

        //    return "0~Row not found";
        //}

        //private static bool RemoveRowByCommand(DataTable table, string rowId)
        //{
        //    if (table == null || string.IsNullOrWhiteSpace(rowId))
        //        return false;

        //    string rvRow = "REMOVE>" + rowId.Trim();
        //    DataRow rowToDelete = null;
        //    foreach (DataRow row in table.Rows)
        //    {
        //        if (Convert.ToString(row["COMMAND"]) == rvRow)
        //        {
        //            rowToDelete = row;
        //            break;
        //        }
        //    }
        //    if (rowToDelete != null)
        //    {
        //        table.Rows.Remove(rowToDelete);
        //        ResequenceSerialNumbers(table);
        //        return true;
        //    }
        //    return false;
        //}
        #endregion Morshed

        #region Jaman vai
        
        public string RemoveCommand(string CommandName, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, List<Form_Operation> fOperation, string refNo)
        {
            string rv = "";


            if (CommandName == "REMOVE")
            {
                DataTable dt = new DataTable();
                if (fMaster.ShowGridInfo.Count > 0)
                {
                    dt = fMaster.ShowGridInfo.FirstOrDefault(x => x.grid_id == 0).GridDataSource;
                }
                string delete = DeleteRowById(dt, refNo);
                if (delete != "")
                {
                    string tabName = "Step 1";
                    var b = fMaster.ShowGridInfo.FirstOrDefault(r => r.TabName == tabName);
                    fMaster.ShowGridInfo.Remove(b);
                    InFormGrid gridInfo = new InFormGrid();
                    gridInfo.TabName = tabName;
                    gridInfo.GridDataSource = dt;
                    gridInfo.grid_id = 0;
                    gridInfo.ShowExportExcelButton = false;
                    gridInfo.ShowClearDataButton = false;
                    fMaster.ShowGridInfo.Add(gridInfo);
                    fMaster.resetGridUI();
                    rv = "1~Remove sucessfully";
                }

            }


            return rv;
        }

        static string DeleteRowById(DataTable table, string rowId)
        {
            string x = "SUCCESS";
            DataRow? rowToDelete = null;
            string rvRow = "REMOVE>" + rowId.toTrim();
            foreach (DataRow row in table.Rows)
            {
                if (Convert.ToString(row["COMMAND"]) == rvRow)
                {
                    rowToDelete = row;
                    break;
                }
            }
            if (rowToDelete != null)
            {
                table.Rows.Remove(rowToDelete);
                ResequenceSerialNumbers(table);
            }

            return x;
        }
        #endregion Jaman vai
        private static void ResequenceSerialNumbers(DataTable gridDt)
        {
            int serial = 1;
            foreach (DataRow row in gridDt.Rows)
            {
                row["Sno"] = serial++;
                // Optionally, update COMMAND if you use it for row identification
                row["COMMAND"] = $"REMOVE>{row["Sno"]}";
            }
        }


    }
}
