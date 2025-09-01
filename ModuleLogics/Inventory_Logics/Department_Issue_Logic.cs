using FB_DB_Query;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DataService;
using TFEntity.DMC;
using TFEntity;
using FBUtility;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;
using System.Xml.Linq;
using System.Collections;

namespace Inventory_Logics
{
    public class Department_Issue_Logic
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
                GridDataSource = dataSource,
                Grid_Div_Class = "dep_grid_style"
            });
        }
        #endregion UpdateGridInfo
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
        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters,
            List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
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
            var empField = fParameters.FirstOrDefault(r => r.RID == "INV040135");
            if (dt.hasRow() && empField != null)
            {
                empField.FieldValue = dt.Rows[0][0].toString();
            }


            //rv.Fields = p;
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
            string sql = "";
            var unitId = string.Empty;

            if (p.RID == "INV040121")
            {
                var ItemId = fList.FirstOrDefault(r => r.RID == "INV040121").FieldValue;
                var StoreId =fList.FirstOrDefault(r => r.RID == "INV04015").FieldValue;

                sql = $@"EXEC SP_SG_GetPhrBatchDetails_DY '1','2','{ItemId}','{StoreId}','0','0','1','9519','0','0'";
                dt = sql.getDataTable(); 
               
                if (dt.hasRow())
                {
                    fList.FirstOrDefault(r => r.RID == "INV040125").FieldValue = "";
                    fList.FirstOrDefault(r => r.RID == "INV040132").FieldValue = dt.Rows[0][0].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040122").FieldValue = dt.Rows[0][1].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040133").FieldValue = dt.Rows[0][5].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040123").FieldValue = dt.Rows[0][6].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040124").FieldValue = dt.Rows[0][7].ToString();
                   

                    string sqll = $@"EXEC SP_SG_GetItemUnitIdAndName_DY '{ItemId}'";
                    DataTable dts = sqll.getDataTable();
                    if (dts.hasRow())
                    {
                        fList.FirstOrDefault(r => r.RID == "INV040134").FieldValue = dts.Rows[0][0].ToString();
                        fList.FirstOrDefault(r => r.RID == "INV040126").FieldValue = dts.Rows[0][1].ToString();
                    }

                   fList.FirstOrDefault(r => r.RID == "INV040127").FieldValue = dt.Rows[0][9].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040128").FieldValue = dt.Rows[0][8].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040129").FieldValue = dt.Rows[0][19].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040130").FieldValue = dt.Rows[0][22].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040136").FieldValue = dt.Rows[0][12].ToString();
                   fList.FirstOrDefault(r => r.RID == "INV040137").FieldValue = dt.Rows[0][8].ToString();

                }
                else
                {
                    fList.FirstOrDefault(r => r.RID == "INV040132").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040122").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040133").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040123").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040124").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040125").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040127").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040128").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040129").FieldValue ="";
                    fList.FirstOrDefault(r => r.RID == "INV040130").FieldValue = "";
                    fList.FirstOrDefault(r => r.RID == "INV040136").FieldValue = "";
                    fList.FirstOrDefault(r => r.RID == "INV040137").FieldValue = "";

                }

            }

            var inpQuantity = fList.FirstOrDefault(r => r.RID == "INV040125").FieldValue;
            if (p.RID == "INV040125")
            {
                if (inpQuantity is not null)
                {
                    if (int.Parse(inpQuantity) > int.Parse(fList.FirstOrDefault(r => r.RID == "INV040124").FieldValue))
                    {
                        vCode = "0";
                        vMsg = "Stock Not Available";
                        fList.FirstOrDefault(r => r.RID == "INV040130").FieldValue = "0";
                    }
                    else
                    {
                        double ss = double.Parse(fList.FirstOrDefault(r => r.RID == "INV040127").FieldValue);
                        fList.FirstOrDefault(r => r.RID == "INV040130").FieldValue = (ss * int.Parse(inpQuantity)).ToString();
                    }
                    

                }
            }

            if (p.RID == "INV04015")
            {
                var EncodedBy = fList.FirstOrDefault(r => r.RID == "INV040114").FieldValue;
                var issueStoreId = fList.FirstOrDefault(r => r.RID == "INV04015").FieldValue;

                sql = $@"EXEC SP_SG_GetBrandDropDownList_DY '{EncodedBy}','{issueStoreId}' ";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please Select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV040121");
                    foreach (DataRow dr in dt.Rows)
                    {
                        fList.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].toString();
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV040121"; // static affected filed
                        fv.DataText = dr["DataText"].toString();
                        fv.DataValue = dr["DataValue"].toString();
                        ParamValuesList.Add(fv);
                    }
                }

                var ss = ParamValuesList.OrderBy(x => x.DataText).ToList();

            }

            //addedd item 
            if (p.RID == "INV040131")
            {

                if (!string.IsNullOrEmpty(inpQuantity))
                {
                    var batchId = fList.FirstOrDefault(r => r.RID == "INV040132").FieldValue;
                    var batchNo = fList.FirstOrDefault(r => r.RID == "INV040122").FieldValue;
                    var ItemId = fList.FirstOrDefault(r => r.RID == "INV040121").FieldValue;
                    var itemName = fList.FirstOrDefault(r => r.RID == "INV040133").FieldValue;
                   
                    var expDate = fList.FirstOrDefault(r => r.RID == "INV040123").FieldValue;
                    var quantity = fList.FirstOrDefault(r => r.RID == "INV040125").FieldValue;
                    var unitIds = fList.FirstOrDefault(r => r.RID == "INV040134").FieldValue; 
                    var unitName = fList.FirstOrDefault(r => r.RID == "INV040126").FieldValue;
                    var costPrice = fList.FirstOrDefault(r => r.RID == "INV040127").FieldValue;
                    var salePrice = fList.FirstOrDefault(r => r.RID == "INV040128").FieldValue;
                    var netAmount = fList.FirstOrDefault(r => r.RID == "INV040130").FieldValue;
                    var TaxAmt = fList.FirstOrDefault(r => r.RID == "INV040136").FieldValue;
                    var MrpAmt = fList.FirstOrDefault(r => r.RID == "INV040137").FieldValue;
                    


                    AddOrUpdateGridRow(fMaster, fList, ParamValuesList, batchId, batchNo, ItemId, itemName, expDate, quantity, unitIds, unitName, costPrice, salePrice, netAmount , TaxAmt, MrpAmt, ref vCode, ref vMsg);

                }
                else
                {
                    vCode = "0";
                    vMsg = "Quantity not Entered !!!";
                }
            }


            if (p.RID == "INV040145")
            {
                var issueFacility = fList.FirstOrDefault(r => r.RID == "INV040141")?.FieldValue;
                var LogInStoreId = fList.FirstOrDefault(r => r.RID == "INV040142")?.FieldValue;
                if (LogInStoreId.toInt32() <= 0)
                {
                    vCode = "-1";
                    vMsg = "Select Store ";

                }
                else
                {
                    DataTable dtSerach = new DataTable();
                    var DocNo = fList.FirstOrDefault(r => r.RID == "INV040138").FieldValue; 
                    var IssueReturn = "I";
                    var IssueType = "D";
                    var FacilityId = fList.FirstOrDefault(r => r.RID == "INV04012").FieldValue;
                    var HospitalId = fList.FirstOrDefault(r => r.RID == "INV04011").FieldValue;
                    var IssueDepartId = fList.FirstOrDefault(r => r.RID == "INV040143").FieldValue;
                    var FromDate = fList.FirstOrDefault(r => r.RID == "INV040139")?.FieldDateValue;
                    var fDate = FromDate != null ? ((DateTime)FromDate).ToString("yyyy-MM-dd") : null;
                    var toDate = fList.FirstOrDefault(r => r.RID == "INV040140")?.FieldDateValue;
                    var tDate = toDate != null ? ((DateTime)toDate).ToString("yyyy-MM-dd") : null;
                    var ProcessStatus = fList.FirstOrDefault(r => r.RID == "INV040144")?.FieldValue.Replace("ZZ","");
                    var EncodedBy = fList.FirstOrDefault(r => r.RID == "INV040114").FieldValue;


                    sql = $@"exec SP_SG_GetDepartmentIssue_DY '{IssueReturn}', '{IssueType}', {HospitalId}, {FacilityId},{LogInStoreId},{issueFacility}, {IssueDepartId},'{DocNo}','{fDate}','{tDate}','{ProcessStatus}',{EncodedBy},''";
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

        private void AddOrUpdateGridRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string batchId, string batchNo, string ItemId, string itemName, string expDate, string quantity, 
            string unitIds, string unitName, string costPrice, string salePrice, string netAmount,string TaxAmt,string MrpAmt, ref string vCode, ref string vMsg
)
        {
            if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
            {
                InFormGrid? existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                var existingRow = GridDt.AsEnumerable()
                    .FirstOrDefault(r => r["Item_Id"]?.ToString() == ItemId);

                if (existingRow == null)
                {
                    
                    CreateGridRow(GridDt,  fParameters, ParamValuesList, fMaster, batchId, batchNo, ItemId, itemName, expDate, quantity, unitIds, unitName, costPrice, salePrice, netAmount, TaxAmt, MrpAmt, existingGrid);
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
                GridDt.Columns.Add("Sno");
                GridDt.Columns.Add("Item_Id");
                GridDt.Columns.Add("Item_Name");
                GridDt.Columns.Add("Batch_Id");
                GridDt.Columns.Add("Batch_No");
                GridDt.Columns.Add("Expiry_Date");
                GridDt.Columns.Add("Pack_Size");
                GridDt.Columns.Add("Qty");
                GridDt.Columns.Add("Unit_Id");
                GridDt.Columns.Add("Unit");
                GridDt.Columns.Add("ConversionFactor");
                GridDt.Columns.Add("MRP");
                GridDt.Columns.Add("Cost_Price");
                GridDt.Columns.Add("Sale_Price");
                GridDt.Columns.Add("Tax_Amt");
                GridDt.Columns.Add("Net_Amt");
           
 
                GridDt.Columns.Add("COMMAND");
               

                CreateGridRow(GridDt, fParameters, ParamValuesList, fMaster, batchId, batchNo, ItemId, itemName, expDate, quantity, unitIds, unitName, costPrice, salePrice, netAmount,TaxAmt, MrpAmt);

            }
        }
        private void CreateGridRow(DataTable gridDt, List<FormFields> fParameters, List<FieldValues> paramValuesList, FormMaster fMaster, string batchId,
            string batchNo, string ItemId, string itemName, string expDate, string quantity,string unitIds, string unitName, 
            string costPrice,string salePrice, string netAmount,string TaxAmt,string MrpAmt,InFormGrid? existingGrid = null)
        {
            DataRow gdr = gridDt.NewRow();
            int slNo = gridDt.Rows.Count + 1;
            gdr["Sno"] = slNo;
            gdr["Item_Id"] = ItemId;

            string sql;
            DataTable dt;

            gdr["Item_Name"] = itemName is not null ? itemName : null;
            gdr["Batch_Id"] = batchId is not null ? batchId : null;
            gdr["Batch_No"] = batchNo is not null ? batchNo : null;
            gdr["Expiry_Date"] = expDate is not null ? expDate : null;
            gdr["Pack_Size"] =  null;
            gdr["Qty"] = quantity is not null ? quantity : null;
            gdr["Unit_Id"] = unitIds is not null ? unitIds : null;
            gdr["Unit"] = unitName is not null ? unitName : null;
            gdr["ConversionFactor"] =  null;
            gdr["MRP"] = MrpAmt is not null ? MrpAmt : null;
            gdr["Cost_Price"] = costPrice is not null ? costPrice : null;
            gdr["Sale_Price"] = salePrice is not null ? salePrice : null;
            gdr["Tax_Amt"] = TaxAmt is not null ? TaxAmt : null;
            gdr["Net_Amt"] = netAmount is not null ? netAmount : null;
            

            gdr["COMMAND"] = $@"REMOVE>{slNo.ToString()}";


            gridDt.Rows.Add(gdr);

            InFormGrid gridInfo = new InFormGrid();
            gridInfo.grid_id = 0;
            gridInfo.TabName = "Step 1";
            gridInfo.GridDataSource = gridDt;

            List<InFormGridAttributes> attList = new List<InFormGridAttributes>();
            attList.Add(new InFormGridAttributes("CELL_STYLE", "Item Id", $@"display: none!important; "));
            attList.Add(new InFormGridAttributes("CELL_STYLE", "Batch Id",$@"display: none!important;"));
            attList.Add(new InFormGridAttributes("CELL_STYLE", "Unit Id", $@"display: none!important; "));

            gridInfo.gridAttributes = attList;
            gridInfo.Grid_Div_Class = "dep_grid_style dep_grid_hide";
            gridInfo.copy_colStyleToCell_YN = "Y";

            if (existingGrid == null)
                existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);

            if (existingGrid != null)
            {
                fMaster.ShowGridInfo.Remove(existingGrid);
            }
            fMaster.ShowGridInfo?.Add(gridInfo);
        }

        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
        string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            var hospitalid = mSession.CurrentUser.branch_code;
            try
            {

                DataTable? fullgridDt = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0)?.GridDataSource;

                if (fullgridDt.hasRow())
                {
                    string? xmlGridData = "";

                    for (int i = 0; i < fullgridDt.Columns.Count - 1; i++)
                    {
                        fullgridDt.Columns[i].ColumnName = $@"c{i + 1}";
                    }
                    DataSet ds = new DataSet("DepIndentSet");
                    ds.Tables.Add(fullgridDt);
                    fullgridDt.TableName = "DepIndentData";
                    using (StringWriter sw = new StringWriter())
                    {
                        fullgridDt.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                        xmlGridData = sw.ToString();
                    }
                    var val = fParameters.FirstOrDefault(r => r.RID == "INV04010").FieldValue;
                    var intIssueId = val == "" ?  "0" : val;
                    var intFacilityId = fParameters.FirstOrDefault(r => r.RID == "INV04012").FieldValue;
                    var dtIssueDate = fParameters.FirstOrDefault(r => r.RID == "INV04013").FieldValue;
                    var LoginStoreId = fParameters.FirstOrDefault(r => r.RID == "INV04015").FieldValue;
                    var IssueStoreId = fParameters.FirstOrDefault(r => r.RID == "INV04014").FieldValue;
                    var IssueFacilityId = fParameters.FirstOrDefault(r => r.RID == "INV04016").FieldValue;
                    var IssueEmpId = fParameters.FirstOrDefault(r => r.RID == "INV040114").FieldValue;
                    var IssueReturn = 'I';
                    var ProcessStatus = 'O';
                    var RequestId = "";
                    var Remarks = fParameters.FirstOrDefault(r => r.RID == "INV040111").FieldValue;
                    var xmlData = xmlGridData;
                    var Status = fParameters.FirstOrDefault(r => r.RID == "INV04013").FieldValue;
                    var EncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV040114").FieldValue;
                    var UniqueNo = SaveUniqNo();
                    var PostUniqueNo = "default";

                    sql = $@"EXEC SP_SG_uspPhrSaveDepartmentIssue_DY '{intIssueId}','{hospitalid}','{intFacilityId}','{dtIssueDate}','{LoginStoreId}','{IssueStoreId}','{IssueFacilityId}','{IssueEmpId}','{IssueReturn}','O',0,'{Remarks.Replace(",","^")}','{xmlData}',1,'{EncodedBy}','{UniqueNo}','{PostUniqueNo}',null,null,null ";
                    dt = sql.getDataTable();

                   // dt = sql.getDataTable();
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
                rv = $@"0~ " + ex.Message;

            }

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
                sql = $@"exec SP_SG_GetDEPIssue_DY '{findText}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    MapDataTableToFormFields(dt, fParameters);
                    SetFieldsVisibleYN(fParameters, new[] { "INV040113"}, "N");
                    SetFieldsVisibleYN(fParameters, new[] { "INV04019"}, "Y");
                }
                sql = $@"exec SP_SG_GetDepDetails_DY '{findText}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                 

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        var fieldValue = "";
                        var ItemId = dt.Rows[i][2].toString();
                        var itemName = dt.Rows[i][3].toString();
                        var batchId = dt.Rows[i][4].toString();
                        var batchNo = dt.Rows[i][5].toString();
                        var quantity = dt.Rows[i][6].toString();
                        var costPrice = dt.Rows[i][7].toString();
                        var salePrice = dt.Rows[i][8].toString();
                        var MrpAmt = dt.Rows[i][9].toString();
                        var expDate = dt.Rows[i][10].toString();
                        var TaxAmt = dt.Rows[i][11].toString();
                        var netAmount = (int.Parse(quantity) * int.Parse(costPrice)).toString();
                        string sqll = $@"EXEC SP_SG_GetItemUnitIdAndName_DY '{ItemId}'";
                        var unitIds = "";
                        var unitName = "";
                        DataTable dts = sqll.getDataTable();
                        if (dts.hasRow())
                        {
                           unitIds = dts.Rows[0][0].ToString();
                           unitName = dts.Rows[0][1].ToString();
                        }

                         AddOrUpdateGridRow(fMaster, fParameters, ParamValuesList, batchId, batchNo, ItemId, itemName,
                         expDate, quantity, unitIds, unitName, costPrice, salePrice, netAmount , TaxAmt, MrpAmt, ref vCode, ref vMsg);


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

        private string SaveUniqNo()
        {
            Random rand = new Random();
            string result = "";

            // Generate the first digit (non-zero)
            result += rand.Next(1, 10).ToString();

            // Generate the remaining 14 digits (can be zero)
            for (int i = 1; i < 20; i++)
            {
                result += rand.Next(0, 10).ToString();
            }
            return result;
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
