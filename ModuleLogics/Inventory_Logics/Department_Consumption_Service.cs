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
using FB_DB_Query;
using System.Drawing.Text;
using System.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics;

namespace Inventory_Logics
{
    class Department_Consumption_Service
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
            DataTable dt = new DataTable();
            //p.ShowAddRowYN = "N";
            fMaster.ShowAddRowYN = "N";
            string sql = "";
            var unitId = string.Empty;

            //Get Brand Name
            if (p.RID == "INV040519")
            {
                var itemId = fParameters.FirstOrDefault(r => r.RID == "INV040519").FieldValue;
                var departmentId = fParameters.FirstOrDefault(r => r.RID == "INV04052").FieldValue;
                sql = $@"EXEC SP_SG_GetPhrBatchDetails_DY '1','2','{itemId}','{departmentId}','0','0','1','9519','0','0'";
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV040522").FieldValue = ""; //Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV040530").FieldValue = dt.Rows[0][0].ToString(); //batch Id
                    fParameters.FirstOrDefault(r => r.RID == "INV040520").FieldValue = dt.Rows[0][1].ToString(); //batch no
                    fParameters.FirstOrDefault(r => r.RID == "INV040531").FieldValue = dt.Rows[0][5].ToString(); //Item Name
                    fParameters.FirstOrDefault(r => r.RID == "INV040521").FieldValue = dt.Rows[0][6].ToString(); //expiry date
                    fParameters.FirstOrDefault(r => r.RID == "INV040529").FieldValue = dt.Rows[0][7].ToString(); //Stock Quantity
                    fParameters.FirstOrDefault(r => r.RID == "INV040523").FieldValue = dt.Rows[0][10].ToString(); //Cost Price
                    // strip price
                    fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue = dt.Rows[0][22].ToString(); //Net Amt
                    fParameters.FirstOrDefault(r => r.RID == "INV040527").FieldValue = dt.Rows[0][12].ToString(); //Tax
                    fParameters.FirstOrDefault(r => r.RID == "INV040525").FieldValue = dt.Rows[0][8].ToString(); //MRP
                    fParameters.FirstOrDefault(r => r.RID == "INV040524").FieldValue = dt.Rows[0][9].ToString(); //SalePrice
                }
                else
                {
                    fParameters.FirstOrDefault(r => r.RID == "INV040522").FieldValue = ""; //Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV040530").FieldValue = "";//batch Id
                    fParameters.FirstOrDefault(r => r.RID == "INV040520").FieldValue = "";//batch no
                    fParameters.FirstOrDefault(r => r.RID == "INV040531").FieldValue = "";//Item Name
                    fParameters.FirstOrDefault(r => r.RID == "INV040521").FieldValue = "";//expiry date
                    fParameters.FirstOrDefault(r => r.RID == "INV040529").FieldValue = "";//Stock Quantity
                    fParameters.FirstOrDefault(r => r.RID == "INV040523").FieldValue = ""; //Cost Price
                                                                                           // strip price
                    fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue = ""; //Net Amt
                    fParameters.FirstOrDefault(r => r.RID == "INV040527").FieldValue = ""; //Tax
                    fParameters.FirstOrDefault(r => r.RID == "INV040525").FieldValue = "";//MRP
                    fParameters.FirstOrDefault(r => r.RID == "INV040524").FieldValue = "";//SalePrice
                }

                /*string sqll = $@"EXEC SP_SG_GetItemUnitIdAndName_DY '{itemId}'";
                DataTable dts = sqll.getDataTable();
                if (dts.hasRow())
                {

                }*/
            }            

            //Handle input quantity and cost price
            var inputQuantity = fParameters.FirstOrDefault(r => r.RID == "INV040522").FieldValue;
            if (p.RID == "INV040522")
            {
                if (inputQuantity is not null)
                {
                    if (int.Parse(inputQuantity) > int.Parse(fParameters.FirstOrDefault(r => r.RID == "INV040529").FieldValue))
                    {
                        vCode = "0";
                        vMsg = "Stock Not Available";
                        fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue = "0";
                    }
                    else
                    {
                        double costPrice = double.Parse(fParameters.FirstOrDefault(r => r.RID == "INV040523").FieldValue);
                        fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue = (costPrice * int.Parse(inputQuantity)).ToString();
                    }
                }
            }

            //Set Values from Deaprtment to BrandName Item
            if (p.RID == "INV04052")
            {
                var encodedBy = fParameters.FirstOrDefault(r => r.RID == "INV04059").FieldValue;
                var department = fParameters.FirstOrDefault(r => r.RID == "INV04052").FieldValue;

                sql = $@"EXEC SP_SG_GetBrandDropDownList_DY '{encodedBy}','{department}' ";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV040519");
                    foreach (DataRow dr in dt.Rows)
                    {
                        fParameters.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].ToString();
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV040519"; // static affected filed
                        fv.DataText = dr["DataText"].ToString();
                        fv.DataValue = dr["DataValue"].toString();
                        ParamValuesList.Add(fv);
                    }
                }

                var ss = ParamValuesList.OrderBy(x => x.DataText).toString();
            }
            

            // Add all items to grid

            if (p.RID == "INV040518")
            {
                if (!string.IsNullOrEmpty(inputQuantity))
                {
                    var batchId = fParameters.FirstOrDefault(r => r.RID == "INV040530").FieldValue;
                    var batchNo = fParameters.FirstOrDefault(r => r.RID == "INV040520").FieldValue;
                    var itemId = fParameters.FirstOrDefault(r => r.RID == "INV040519").FieldValue;
                    var itemName = fParameters.FirstOrDefault(r => r.RID == "INV040531").FieldValue;
                    var expireDate = fParameters.FirstOrDefault(r => r.RID == "INV040521").FieldValue;
                    var quantity = fParameters.FirstOrDefault(r => r.RID == "INV040522").FieldValue;
                    var costPrice = fParameters.FirstOrDefault(r => r.RID == "INV040523").FieldValue;
                    var salePrice = fParameters.FirstOrDefault(r => r.RID == "INV040524").FieldValue;
                    var netAmount = fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue;
                    var TaxAmt = fParameters.FirstOrDefault(r => r.RID == "INV040527").FieldValue;
                    var MrpAmt = fParameters.FirstOrDefault(r => r.RID == "INV040525").FieldValue;
                    var bitActive = "1";
                    var consumptionId = "0";

                    AddOrUpdateGridRow(fMaster, fParameters, ParamValuesList, batchId, batchNo, itemId, itemName, 
                        expireDate, quantity, costPrice, salePrice, netAmount, TaxAmt, MrpAmt, bitActive, consumptionId, ref vCode, ref vMsg);
                }
                else
                {
                    vCode = "0";
                    vMsg = "Quantity not Entered !!!";
                }
            }

            //For Advance Filter Search
            if (p.RID == "INV040540")
            {
                var departmentId = fParameters.FirstOrDefault(r => r.RID == "INV040536")?.FieldValue;
                if(departmentId.toInt32() < 0)
                {
                    vCode = "-1";
                    vMsg = "Select Store";
                }
                else
                {
                    DataTable dtSearch = new DataTable();


                    var inyHospitalLocationId = mSession.CurrentUser.branch_code;
                    int intStoreId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV040536")?.FieldValue);
                    int intFacilityId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV040539")?.FieldValue);
                    var fromDate = fParameters.FirstOrDefault(r => r.RID == "INV040534")?.FieldDateValue;
                    var dtFromDate = fromDate != null ? ((DateTime)fromDate).ToString("yyyy-MM-dd") : null;
                    var toDate = fParameters.FirstOrDefault(r => r.RID == "INV040535")?.FieldDateValue;
                    var dtToDate = toDate != null ? ((DateTime)toDate).ToString("yyyy-MM-dd") : null;
                    var chrStatus = fParameters.FirstOrDefault(r => r.RID == "INV040533")?.FieldValue.Replace("ZZ","");
                    var chvDocumentNo = "";
                    int bitCancelled = 0;

                    sql = $@"exec SP_SG_uspGetPhrDepartmentConsumptionList_DY {inyHospitalLocationId},{intStoreId},{intFacilityId},'{dtFromDate}','{dtToDate}','{chrStatus}'";

                    dtSearch = sql.getDataTable();

                    if (dtSearch.hasRow())
                    {
                        UpdateGridInfo(fMaster, "Search", dtSearch);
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
            rv.Fields_List = fParameters;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;
        }

        private void AddOrUpdateGridRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList, string batchId, string batchNo,
            string itemId, string itemName, string expireDate, string quantity,
            string costPrice, string salePrice, string netAmount, string TaxAmt, string MrpAmt, string bitActive, string consumptionId, ref string vCode, ref string vMsg)
        {
            if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
            {
                InFormGrid? existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                var existingRow = GridDt.AsEnumerable()
                    .FirstOrDefault(r => r["item_Id"]?.ToString() == itemId);

                if (existingRow == null)
                {
                    CreateGridRow(GridDt, fParameters, ParamValuesList, fMaster, batchId, batchNo, itemId, itemName, expireDate, quantity, costPrice, salePrice, netAmount, TaxAmt, MrpAmt, bitActive, consumptionId,
                existingGrid);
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
                gridDt.Columns.Add("item_Id");
                gridDt.Columns.Add("item_Name");
                gridDt.Columns.Add("batch_Id");
                gridDt.Columns.Add("batch_No");
                gridDt.Columns.Add("expire_Date");
                gridDt.Columns.Add("quantity");
                gridDt.Columns.Add("cost_Price");
                gridDt.Columns.Add("sale_Price");
                gridDt.Columns.Add("net_Amount");
                gridDt.Columns.Add("Tax_Amt");
                gridDt.Columns.Add("Mrp_Amt");
                gridDt.Columns.Add("Active");
                gridDt.Columns.Add("ConsumptionId");

                gridDt.Columns.Add("COMMAND");

                CreateGridRow(gridDt, fParameters, ParamValuesList, fMaster, batchId, batchNo, itemId, itemName, 
                    expireDate, quantity, costPrice, salePrice, netAmount, TaxAmt, MrpAmt, bitActive, consumptionId);
            }
        }

        private void CreateGridRow(DataTable gridDt, List<FormFields> fParameters, List<FieldValues> ParamValuesList, FormMaster fMaster, string batchId, string batchNo, string itemId, string itemName, 
            string expireDate, string quantity, string costPrice, string salePrice, string netAmount, string TaxAmt, string MrpAmt, string bitActive, string consumptionId, InFormGrid? existingGrid = null)
        {
            DataRow gdr = gridDt.NewRow();
            int slNo = gridDt.Rows.Count + 1;
            gdr["Sno"] = slNo;

            gdr["item_Id"] = itemId;
            gdr["item_Name"] = itemName is not null? itemName: null;
            gdr["batch_Id"] = batchId is not null? batchId: null;
            gdr["batch_No"] = batchNo is not null ? batchNo : null;
            gdr["expire_Date"] = expireDate is not null? expireDate: null;
            gdr["quantity"] = quantity is not null ? quantity : null;
            gdr["cost_Price"] = costPrice is not null? costPrice: null;
            gdr["sale_Price"] = salePrice is not null ? salePrice : null;
            gdr["net_Amount"] = netAmount is not null? netAmount : null;
            gdr["Tax_Amt"] = TaxAmt is not null ? TaxAmt : null;
            gdr["Mrp_Amt"] = MrpAmt is not null? MrpAmt: null;
            gdr["Active"] = bitActive is not null? bitActive: null;
            gdr["ConsumptionId"] = consumptionId is not null? consumptionId : null;

            gdr["COMMAND"] = $@"REMOVE>{slNo.ToString()}";

            gridDt.Rows.Add(gdr);

            InFormGrid gridInfo = new InFormGrid();
            gridInfo.grid_id = 0;
            gridInfo.TabName = "Step 1";
            gridInfo.GridDataSource = gridDt;

            if(existingGrid == null)
                existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
            if(existingGrid != null)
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
                    DataSet ds = new DataSet("DepConSet");
                    ds.Tables.Add(fullgridDt);
                    fullgridDt.TableName = "DepConData";
                    using (StringWriter sw = new StringWriter())
                    {
                        fullgridDt.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                        xmlGridData = sw.ToString().Replace(",", "*~*");
                    }

                    //int intHospitalLocationId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV04051")?.FieldValue);
                    //var intHospitalLocationId = 1;
                    //var chvIndentNo = "";
                    var intFacilityId = 2;
                    var intStoreId = fParameters.FirstOrDefault(r => r.RID == "INV04052")?.FieldValue;
                    var intConsumptionId = fParameters.FirstOrDefault(r => r.RID == "INV04053")?.FieldValue ?? "0";
                    var dtConsumptionDate = fParameters.FirstOrDefault(r => r.RID == "INV04054")?.FieldValue ?? "0";
                    var chrProcessStatus = fParameters.FirstOrDefault(r => r.RID == "INV04055")?.FieldValue ?? "O";
                    var xmlItemDetails = xmlGridData;
                    var chvRemarks = fParameters.FirstOrDefault(r => r.RID == "INV04057")?.FieldValue;
                    var bitActive = 1;
                    var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV04059")?.FieldValue;
                    var chvErrorStatus = "";
                    var chvDocumentNo = "";
                    var intDocId = fParameters.FirstOrDefault(r => r.RID == "INV040512")?.FieldValue;
                    var intRegistrationId = 0;
                    //var intRegistrationId = fParameters.FirstOrDefault(r => r.RID == "INV040513")?.FieldValue;
                    //var intEncounterId = 0;
                    int intEncounterId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV040514")?.FieldValue);
                    var intInvoiceId = 0;
                    //var intInvoiceId = fParameters.FirstOrDefault(r => r.RID == "INV040515")?.FieldValue;
                    /*                    var dtPostingDateRaw = fParameters.FirstOrDefault(r => r.RID == "INV040516").FieldValue;
                                        string dtPostingDate = "";
                                        if (!string.IsNullOrWhiteSpace(dtPostingDateRaw))
                                        {
                                            if (DateTime.TryParse(dtPostingDateRaw, out var parsedDate))
                                            {
                                                dtPostingDate = parsedDate.ToString("yyyy-MM-dd HH:mm:ss");
                                            }
                                            else
                                            {
                                                dtPostingDate = ""; // or handle error
                                            }
                                        }*/
                    var dtPostingDate = fParameters.FirstOrDefault(r => r.RID == "INV040516")?.FieldValue ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    //var saveUniqueId = fParameters.FirstOrDefault(r => r.RID == "INV040517")?.FieldValue;
                    var saveUniqueId = SaveUniqueNo().ToString();

                    sql = $@"exec SP_SG_SavePhrDepartmentConsumption_DY '{intHospitalLocationId}','{intFacilityId}','{intStoreId}','{intConsumptionId}','','{chrProcessStatus}','{xmlGridData}','{chvRemarks}','{bitActive}','{intEncodedBy}','{chvErrorStatus}','{chvDocumentNo}','{intDocId}','{intRegistrationId}','{intEncounterId}','{intInvoiceId}','{dtPostingDate}','{saveUniqueId}'";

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

        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession msession, List<FieldValues> ParamValuesList)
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
                sql = $@"exec SP_SG_GetDEPConsumption_DY '{findText}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    MapDataTableToFormFields(dt, fParameters);
                    //SetFieldsVisibleYN(fParameters, new[] { "INV04055" }, "N");
                    //SetFieldsVisibleYN(fParameters, new[] { "INV04055" }, "Y");
                }
                
                    var encodedBy = fParameters.FirstOrDefault(r => r.RID == "INV04059").FieldValue;
                    var department = fParameters.FirstOrDefault(r => r.RID == "INV04052").FieldValue;

                    sql = $@"EXEC SP_SG_GetBrandDropDownList_DY '{encodedBy}','{department}' ";
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        DataRow nrow = dt.NewRow();
                        nrow["DataText"] = "Please select";
                        nrow["DataValue"] = "-1";
                        dt.Rows.InsertAt(nrow, 0);
                        ParamValuesList.RemoveAll(x => x.RID == "INV040519");
                        foreach (DataRow dr in dt.Rows)
                        {
                            fParameters.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].ToString();
                            FieldValues fv = new FieldValues();
                            fv.RID = "INV040519"; // static affected filed
                            fv.DataText = dr["DataText"].ToString();
                            fv.DataValue = dr["DataValue"].toString();
                            ParamValuesList.Add(fv);
                        }
                    }

                var inyHospitalLocationId = msession.CurrentUser.branch_code;
                                
                int intStoreId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV040536")?.FieldValue);
                int intFacilityId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV040539")?.FieldValue);
                var chrProcessStatus = fParameters.FirstOrDefault(r => r.RID == "INV040533")?.FieldValue.Replace("ZZ", "");
                var chvDocumentNo = findText;

                sql = $@"EXEC SP_SG_GetPhrDepartmentConsumptionDetails_DY '{findText}'";
                //sql = $@"EXEC SP_SG_GetPhrDepartmentConsumptionDetails_DY '{inyHospitalLocationId}', '{intStoreId}','{intFacilityId}','{chvDocumentNo}','{chrProcessStatus}'";
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    for (int i=0; i<dt.Rows.Count; i++)
                    {
                        var fieldValue = "";
                        var ItemId = dt.Rows[i][15].toString();
                        var itemName = dt.Rows[i][16].toString();
                        var batchId = dt.Rows[i][9].toString();
                        var batchNo = dt.Rows[i][10].toString();
                        var quantity = dt.Rows[i][13].toString();
                        var costPrice = dt.Rows[i][11].toString();
                        var salePrice = dt.Rows[i][12].toString();
                        var MrpAmt = dt.Rows[i][14].toString();
                        var expDate = dt.Rows[i][27].toString();
                        var TaxAmt = dt.Rows[i][17].toString();
                        var netAmount = (decimal.Parse(quantity) * decimal.Parse(costPrice)).toString();
                        var bitActive = "1";
                        var consumptionId = "0";                    

                        //add to grid
                        AddOrUpdateGridRow(fMaster, fParameters, ParamValuesList, batchId, batchNo, ItemId, itemName,
                        expDate, quantity,costPrice,salePrice, netAmount,TaxAmt, MrpAmt, bitActive, consumptionId, ref vCode, ref vMsg);
                    }
                    //Set to Forms

                    var location = 2;

                    var myDepartment = dt.Rows[0][3].ToString();
                    var myDocumentNo = dt.Rows[0][1].ToString();
/*
                    fParameters.FirstOrDefault(r => r.RID == "INV04052").FieldValue = dt.Rows[0][3].ToString(); //Department
                    fParameters.FirstOrDefault(r => r.RID == "INV040511").FieldValue = dt.Rows[0][1].ToString(); //Document No
                    fParameters.FirstOrDefault(r => r.RID == "INV04057").FieldValue = dt.Rows[0][4].ToString(); //Remarks
                    fParameters.FirstOrDefault(r => r.RID == "INV04051").FieldValue = location.ToString(); //Location*/
/*
                    fParameters.FirstOrDefault(r => r.RID == "INV040531").FieldValue = dt.Rows[0][16].ToString(); //Item Name
                    fParameters.FirstOrDefault(r => r.RID == "INV040520").FieldValue = dt.Rows[0][10].ToString(); //batch no
                    fParameters.FirstOrDefault(r => r.RID == "INV040521").FieldValue = dt.Rows[0][27].ToString(); //expiry date
                    fParameters.FirstOrDefault(r => r.RID == "INV040529").FieldValue = dt.Rows[0][19].ToString(); //Stock Quantity
                    fParameters.FirstOrDefault(r => r.RID == "INV040522").FieldValue = dt.Rows[0][13].ToString(); //Qty
                    fParameters.FirstOrDefault(r => r.RID == "INV040523").FieldValue = dt.Rows[0][11].ToString(); //Cost Price
                    fParameters.FirstOrDefault(r => r.RID == "INV040524").FieldValue = dt.Rows[0][12].ToString(); //SalePrice
                    fParameters.FirstOrDefault(r => r.RID == "INV040525").FieldValue = dt.Rows[0][14].ToString(); //MRP
                    fParameters.FirstOrDefault(r => r.RID == "INV040526").FieldValue = dt.Rows[0][8].ToString(); //Net Amt
                    fParameters.FirstOrDefault(r => r.RID == "INV040527").FieldValue = dt.Rows[0][17].ToString(); //Tax      */              
                    
                }


            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }
            #endregion Grid Load

            return rvList;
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

            for (int i=0; i < 19; i++)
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
