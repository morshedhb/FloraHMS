using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FB_DB_Query;
using FBUtility;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;
using Unity.Interception.Utilities;
using static System.Formats.Asn1.AsnWriter;

namespace Inventory_Logics
{
    class Dept_Requistion_Status_Service
    {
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
            DataTable dt = new DataTable();
            fMaster.ShowAddRowYN = "N";
            string sql = "";

            // to get all item list after select department
            if (p.RID == "INV06065")
            {
                var inyHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "INV06060")?.FieldValue;
                var chvIndentNo = fParameters.FirstOrDefault(r => r.RID == "INV06061")?.FieldValue;
                //var chvIndentNo = "";
                chvIndentNo = string.IsNullOrWhiteSpace(chvIndentNo) ? "NULL" : chvIndentNo;
                var intFacilityId = fParameters.FirstOrDefault(r => r.RID == "INV06062")?.FieldValue;
                var intStoreId = fParameters.FirstOrDefault(r => r.RID == "INV06065")?.FieldValue;
                var intFacilityToId = 0;
                var intDepartmentToId = 0;
                var intIndentBy = 0;
                var chrProcessStatus = fParameters.FirstOrDefault(r => r.RID == "INV06067")?.FieldValue;
                //var chrIndentType = "";
                var chrIndentType = "NULL";
                var intApprovalStatus = 0;
                var FromDate = fParameters.FirstOrDefault(r => r.RID == "INV060610")?.FieldDateValue;
                var dtFromDate = FromDate != null ? ((DateTime)FromDate).ToString("yyyy-MM-dd") : null;
                var ToDate = fParameters.FirstOrDefault(r => r.RID == "INV060611")?.FieldDateValue;
                var dtToDate = ToDate != null ? ((DateTime)ToDate).ToString("yyyy-MM-dd") : null;
                var bitActive = 0;
                var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060613")?.FieldValue;
                var chvErrorStatus = "";

                //sql = $@"EXEC [SP_SG_GetDEPIndentDropDownList_DY] {inyHospitalLocationId},'{chvIndentNo}',{intFacilityId},{intStoreId},{intFacilityToId},{intDepartmentToId},{intIndentBy},'{chrProcessStatus}','{chrIndentType}',{intApprovalStatus},'{dtFromDate}','{dtToDate}',{bitActive},{intEncodedBy},''";
                sql = $@"EXEC SP_SG_GetDEPIndentDropDownList_DY {inyHospitalLocationId},{chvIndentNo},{intFacilityId},{intStoreId},{intFacilityToId},{intDepartmentToId},{intIndentBy},'{chrProcessStatus}',{chrIndentType},{intApprovalStatus},'{dtFromDate}','{dtToDate}',{bitActive},{intEncodedBy},''";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV060633");
                    foreach (DataRow dr in dt.Rows)
                    {
                        fParameters.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].ToString();
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV060633"; // static affected filed
                        fv.DataText = dr["DataText"].ToString();
                        fv.DataValue = dr["DataValue"].toString();
                        ParamValuesList.Add(fv);
                    }
                }

            }
            // Dropdown for ItemName after select IndentName             
            if (p.RID == "INV060633")
            {
                // Set to Item Name
                var intStoreId = fParameters.FirstOrDefault(r => r.RID == "INV06065")?.FieldValue;
                var indentId = fParameters.FirstOrDefault(r => r.RID == "INV060633").FieldValue;
                var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060613")?.FieldValue;
                sql = $@"exec SP_SG_PhrGetDEPItemDropDown_DY {indentId}, {intStoreId}, {intEncodedBy}";
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV060615");
                    foreach (DataRow dr in dt.Rows)
                    {
                        fParameters.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].ToString();
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV060615"; // static affected filed
                        fv.DataText = dr["DataText"].ToString();
                        fv.DataValue = dr["DataValue"].toString();
                        ParamValuesList.Add(fv);
                    }



                }
            }

            // Set Data to Form
            if (p.RID == "INV060615")
            {
                var intIndentId = fParameters.FirstOrDefault(r => r.RID == "INV060633").FieldValue;
                var intItemId = fParameters.FirstOrDefault(r => r.RID == "INV060615").FieldValue;
                var chvIndentNo = "NULL";
                var inyHospitalLocationId = 1;
                var intFacilityId = fParameters.FirstOrDefault(r => r.RID == "INV06062")?.FieldValue;
                var intStoreId = fParameters.FirstOrDefault(r => r.RID == "INV06065")?.FieldValue;
                var bitClosingStockRequired = 1;
                var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV060613")?.FieldValue;
                sql = $@"exec SP_SG_PhrGetDEPItemDetail_DY {intIndentId},{intItemId},{chvIndentNo},{inyHospitalLocationId},{intFacilityId},{intStoreId},{bitClosingStockRequired},{intEncodedBy}";
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV060616").FieldValue = dt.Rows[0][3].ToString(); //Unit
                    fParameters.FirstOrDefault(r => r.RID == "INV060617").FieldValue = dt.Rows[0][5].ToString(); //Requested Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060618").FieldValue = dt.Rows[0][6].ToString(); //Approved Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060619").FieldValue = dt.Rows[0][9].ToString(); //Stock Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060620").FieldValue = dt.Rows[0][10].ToString(); //Hosp. Stock
                    fParameters.FirstOrDefault(r => r.RID == "INV060621").FieldValue = dt.Rows[0][11].ToString(); //ROL
                    fParameters.FirstOrDefault(r => r.RID == "INV060622").FieldValue = dt.Rows[0][13].ToString(); //Cons. Qty (7 Days)
                    fParameters.FirstOrDefault(r => r.RID == "INV060623").FieldValue = dt.Rows[0][15].ToString(); //Cons. Qty (30 Days)
                    fParameters.FirstOrDefault(r => r.RID == "INV060624").FieldValue = dt.Rows[0][25].ToString(); //Generic Stock Login Store
                    fParameters.FirstOrDefault(r => r.RID == "INV060625").FieldValue = dt.Rows[0][24].ToString(); //Generic Consumption
                    fParameters.FirstOrDefault(r => r.RID == "INV060626").FieldValue = dt.Rows[0][25].ToString(); //Generic Global Stock
                    fParameters.FirstOrDefault(r => r.RID == "INV060627").FieldValue = dt.Rows[0][26].ToString(); //Generic Stock To Store
                    fParameters.FirstOrDefault(r => r.RID == "INV060628").FieldValue = dt.Rows[0][12].ToString(); //Pending Qty
                }
                else
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV060616").FieldValue = ""; //Unit
                    fParameters.FirstOrDefault(r => r.RID == "INV060617").FieldValue = ""; //Requested Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060618").FieldValue = ""; //Approved Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060619").FieldValue = ""; //Stock Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV060620").FieldValue = ""; //Hosp. Stock
                    fParameters.FirstOrDefault(r => r.RID == "INV060621").FieldValue = ""; //ROL
                    fParameters.FirstOrDefault(r => r.RID == "INV060622").FieldValue = ""; //Cons. Qty (7 Days)
                    fParameters.FirstOrDefault(r => r.RID == "INV060623").FieldValue = ""; //Cons. Qty (30 Days)
                    fParameters.FirstOrDefault(r => r.RID == "INV060624").FieldValue = ""; //Generic Stock Login Store
                    fParameters.FirstOrDefault(r => r.RID == "INV060625").FieldValue = ""; //Generic Consumption
                    fParameters.FirstOrDefault(r => r.RID == "INV060626").FieldValue = ""; //Generic Global Stock
                    fParameters.FirstOrDefault(r => r.RID == "INV060627").FieldValue = ""; //Generic Stock To Store
                    fParameters.FirstOrDefault(r => r.RID == "INV060628").FieldValue = ""; //Pending Qty
                }

                // set IndentNo from another table
                sql = $@"select IndentNo from PhrDepIndentMain where IndentId = {intIndentId}";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV060635").FieldValue = dt.Rows[0][0].ToString();
                }
                else
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV060635").FieldValue = "";
                }

            }

            // Add Item to grid
            if (p.RID == "INV060632")
            {
                var intIndentId = fParameters.FirstOrDefault(r => r.RID == "INV060633").FieldValue;
                var itemId = fParameters.FirstOrDefault(r => r.RID == "INV060615").FieldValue;

                //var itemName = ParamValuesList.FirstOrDefault(r => r.RID == "INV060615" && r.RID == itemId).DataText; 
                var itemName = fParameters.FirstOrDefault(r => r.RID == "INV060615").FieldValue;
                var unit = fParameters.FirstOrDefault(r => r.RID == "INV060616").FieldValue;
                var requestedQuantity = fParameters.FirstOrDefault(r => r.RID == "INV060617").FieldValue;
                var approvedQuantity = fParameters.FirstOrDefault(r => r.RID == "INV060618").FieldValue;
                var ROL = fParameters.FirstOrDefault(r => r.RID == "INV060621").FieldValue;
                var consQty7Days = fParameters.FirstOrDefault(r => r.RID == "INV060622").FieldValue;

                AddOrUpdateGridRow(fMaster, fParameters, ParamValuesList, intIndentId, itemId, itemName, unit, requestedQuantity, approvedQuantity, ROL, consQty7Days, ref vCode, ref vMsg);
            }

            #region LoadGrid

            fMaster.ShowAddRowYN = "N";

            #endregion

            rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv; // Ensure a return statement is present in all code paths
        }

        private void AddOrUpdateGridRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string intIndentId, string itemId, string itemName, string unit, string requestedQuantity, string approvedQuantity, string ROL, string consQty7Days, ref string vCode, ref string vMsg)
        {
            if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
            {
                InFormGrid? existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                var existingRow = GridDt.AsEnumerable()
                    .FirstOrDefault(r => r["ItemId"]?.ToString() == itemId);

                if (existingRow == null)
                {

                    CreateGridRow(GridDt, fParameters, ParamValuesList, fMaster, intIndentId, itemId, itemName, unit, requestedQuantity, approvedQuantity, ROL, consQty7Days, existingGrid);
                }
                else
                {
                    vCode = "0";
                    vMsg = "Item already exists in the grid. Please remove the existing item before adding a new one.";
                }
            }
            else
            {
                // Create a new grid if it doesn't exist or is empty
                DataTable gridDt = new DataTable();
                gridDt.Columns.Add("Sno");
                gridDt.Columns.Add("IndentId");
                gridDt.Columns.Add("ItemId");
                gridDt.Columns.Add("ItemName");
                gridDt.Columns.Add("Unit");
                gridDt.Columns.Add("Requested_Quantity");
                gridDt.Columns.Add("Approved_Quantity");
                gridDt.Columns.Add("ROL");
                gridDt.Columns.Add("Cons_Qty_7Days");
                gridDt.Columns.Add("COMMAND");

                CreateGridRow(gridDt, fParameters, ParamValuesList, fMaster, intIndentId, itemId, itemName, unit, requestedQuantity, approvedQuantity, ROL, consQty7Days);
            }
        }

        private void CreateGridRow(DataTable gridDt, List<FormFields> fParameters, List<FieldValues> ParamValuesList, FormMaster fMaster,
            string intIndentId, string itemId, string itemName, string unit, string requestedQuantity, string approvedQuantity, string ROL, string consQty7Days, InFormGrid? existingGrid = null)
        {
            DataRow gdr = gridDt.NewRow();
            int slNo = gridDt.Rows.Count + 1;
            gdr["Sno"] = slNo;
            gdr["IndentId"] = intIndentId;
            gdr["ItemId"] = itemId;
            //gdr["ItemName"] = itemName is not null ? itemName : null;
            gdr["ItemName"] = ParamValuesList.FirstOrDefault(r => r.RID == "INV060615" && r.DataValue == itemId).DataText;
            gdr["Unit"] = unit is not null ? unit : null;
            gdr["Requested_Quantity"] = requestedQuantity is not null ? requestedQuantity : null;
            gdr["Approved_Quantity"] = approvedQuantity is not null ? approvedQuantity : null;
            gdr["ROL"] = ROL is not null ? ROL : null;
            gdr["Cons_Qty_7Days"] = string.IsNullOrEmpty(consQty7Days) ? "0" : consQty7Days;
            gdr["COMMAND"] = $@"REMOVE>{slNo.ToString()}";

            gridDt.Rows.Add(gdr);

            InFormGrid gridInfo = new InFormGrid();
            gridInfo.grid_id = 0;
            gridInfo.TabName = "Step 1";
            gridInfo.GridDataSource = gridDt;

            if (existingGrid == null)
                existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
            if (existingGrid != null)
            {
                fMaster.ShowGridInfo.Remove(existingGrid);
            }
            fMaster.ShowGridInfo?.Add(gridInfo);

        }

        //For Save Operation
        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
            string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            var intHospitalLocationId = mSession.CurrentUser.branch_code;
            try
            {
                DataTable? fullgridDt = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0)?.GridDataSource;

                if (fullgridDt != null && fullgridDt.hasRow())
                {
                    string? xmlGridData = "";

                    for (int i = 0; i < fullgridDt.Columns.Count - 1; i++)
                    {
                        fullgridDt.Columns[i].ColumnName = $@"c{i + 1}";
                    }
                    DataSet ds = new DataSet("DepIndSet");
                    ds.Tables.Add(fullgridDt);
                    fullgridDt.TableName = "DepIndData";
                    using (StringWriter sw = new StringWriter())
                    {
                        fullgridDt.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                        xmlGridData = sw.ToString().Replace(",", "*~*");
                    }

                    var intIndentId = fParameters.FirstOrDefault(r => r.RID == "INV060633").FieldValue;
                    var vPreDocNo = fParameters.FirstOrDefault(r => r.RID == "INV060635").FieldValue;
                    var intApprovalStatusId = fParameters.FirstOrDefault(r => r.RID == "INV060631").FieldValue;
                    var chvApprovalRemarks = fParameters.FirstOrDefault(r => r.RID == "INV060629").FieldValue;
                    var inyHospitalLocationId = 1;
                    var intApprovedBy = fParameters.FirstOrDefault(r => r.RID == "INV060634").FieldValue;
                    var chvErrorStatus = "";

                    sql = $@"exec SP_SG_PhrSaveDEPIndentApproval_DY '{intIndentId}',{inyHospitalLocationId},{intApprovalStatusId},{intApprovedBy},'{chvApprovalRemarks}','{vPreDocNo}','{xmlGridData}','{chvErrorStatus}'";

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

                rv = $@"{vCode}~" + vMsg;
            }
            catch (Exception ex)
            {
                rv = ex.Message;
            }

            return rv;
        }

        #region Jaman vai Remove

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
        #endregion Jaman vai remove

        private string SaveUniqueNo()
        {
            Random rand = new Random();
            string result = "";

            result += rand.Next(1, 10).ToString();

            for (int i = 0; i < 19; i++)
            {
                result += rand.Next(0, 10).ToString();
            }
            return result;
        }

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

        //fromonload
        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();


            //rv.Fields = p;
            rv.Fields_List = fParameters;
            rv.paramValuesList = paramValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;
        }



    }
}
