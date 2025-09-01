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

namespace Inventory_Logics
{
    class Opening_Bal_Adj_Service
    {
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
                string Adjustment_OpeningBalance = fParameters.FirstOrDefault(r => r.RID == "INV021011").FieldValue;


                //Change
                if (p.RID == "INV021011")
                {

                    if (Adjustment_OpeningBalance == "0")
                    {
                        SetFieldsVisibleYN(fParameters, new[] { "INV021025", "INV02104", "INV021028", "INV02105", "INV021013", "INV021027", "INV021015", "INV021017", "INV021019", "INV02109", "INV021018", "INV021020", "INV021016" }, "Y");

                        SetFieldsVisibleYN(fParameters, new[] { "INV021029" }, "N");

                    }
                    else if (Adjustment_OpeningBalance == "1")
                    {
                        SetFieldsVisibleYN(fParameters, new[] { "INV021025", "INV02104", "INV021013", "INV02105", "INV021029", "INV021027", "INV021015", "INV021017", "INV021019", "INV02109", "INV021018", "INV021020", "INV021016" }, "Y");

                        SetFieldsVisibleYN(fParameters, new[] { "INV021028", "INV021013" }, "N");
                        //SetFieldsVisibleYN(fParameters, new[] { "INV021025", "INV02104", "INV02105", "INV02109", "INV021016", "INV021017", "INV021020", "INV021018", "INV021026", "INV02127", "INV02128" }, "Y");

                        //SetFieldsVisibleYN(fParameters, new[] { "INV021025", "INV02104", "INV02105"}, "N");

                    }
                    else
                    {
                        vCode = "0";
                        vMsg = "Please Select Document Type";
                    }
                }


            }


            catch (Exception ex)
            {
                vCode = "0";
                vMsg = ex.Message;
            }
            #endregion Field Show/Hide

            if (p.RID == "INV02101")
            {
                //@intFacilityId=2,@intEncodedBy=9519,@chvItemSearch=' ',@intStoreId=0,@inyHospitalLocationId=1,@bitActive=1

/*                @intItemId INT = 0,    
                @chvItemSearch VARCHAR(50) = '',    
                @intFacilityId INT = 0,
                @intStoreId INT = 0,    
                @intSupplierId INT = 0,
                @inyHospitalLocationId TINYINT,    
                @bitActive BIT = 0,
                @bitWithStockOnly BIT = 0,    
                @intEncodedBy INT,
                @intLoginStoreId INT = 0,    
                @chvErrorStatus VARCHAR(200) = '' OUTPUT*/

                var intEncodedBy = fParameters.FirstOrDefault(r => r.RID == "INV021010").FieldValue;
                var StoreId = fParameters.FirstOrDefault(r => r.RID == "INV02101")?.FieldValue;
                string chvItemSearch = " ";

                //sql = $@"EXEC SP_SG_uspGetPhrItemMasterList1_DY '0','','2','0','0','1','1','0','{intEncodedBy}','0',''";
                sql = $@"EXEC SP_SG_GetBrandDropDownList_DY '{intEncodedBy}','{StoreId}' ";

                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    DataRow nrow = dt.NewRow();
                    nrow["DataText"] = "Please Select";
                    nrow["DataValue"] = "-1";
                    dt.Rows.InsertAt(nrow, 0);
                    ParamValuesList.RemoveAll(x => x.RID == "INV021027");
                    foreach (DataRow dr in dt.Rows)
                    {
                        fParameters.Where(r => r.FieldIndex == 0).FirstOrDefault().FieldValue = dt.Rows[0]["DataValue"].toString();
                        FieldValues fv = new FieldValues();
                        fv.RID = "INV021027"; // static affected filed
                        fv.DataText = dr["DataText"].toString();
                        fv.DataValue = dr["DataValue"].toString();
                        ParamValuesList.Add(fv);
                    }
                }

                var ss = ParamValuesList.OrderBy(x => x.DataText).ToList();

            }

            if (p.RID == "INV021026")
            {

                if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
                {
                    InFormGrid existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                    DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                    DataRow gdr = GridDt.NewRow();
                    int slNo = GridDt.Rows.Count + 1;
                    gdr["Sno"] = slNo;
                    string to_ItemId = fParameters.FirstOrDefault(r => r.RID == "INV021027").FieldValue;
                    string to_ItemName = ParamValuesList.FirstOrDefault(r => r.RID == "INV021027" && r.DataValue == to_ItemId).DataText;
                    int intItemID = Convert.ToInt32(to_ItemId);
                    gdr["ItemId"] = to_ItemId;
                    gdr["Item_Name"] = to_ItemName;
                    string N_BatchNo = fParameters.FirstOrDefault(r => r.RID == "INV021015").FieldValue;
                    gdr["BatchNO"] = N_BatchNo;
                    DateTime expiryDate = fParameters.FirstOrDefault(r => r.RID == "INV021016").FieldDateValue;
                    //string N_Expiry_Date = expiryDate != DateTime.MinValue ? expiryDate.ToString("yyyy-MM-dd") : string.Empty;
                    //gdr["Expiry_Date"] = N_Expiry_Date;
                    if (expiryDate != DateTime.MinValue)
                        gdr["Expiry_Date"] = expiryDate.ToString("yyyy-MM-dd");
                    else
                        gdr["Expiry_Date"] = DBNull.Value;  // Use null, not empty string

                    int N_Rate = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021017").FieldValue);
                    gdr["Rate"] = N_Rate;
                    string N_Quantity = fParameters.FirstOrDefault(r => r.RID == "INV021018").FieldValue;
                    gdr["Qty"] = N_Quantity;
                    int N_MRP = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021019").FieldValue);
                    gdr["MRP"] = N_MRP;
                    int N_Tax = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021020").FieldValue);
                    gdr["Tax"] = N_Tax;
                    int N_Active = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV02109").FieldValue);
                    gdr["Active"] = N_Active;
                    int N_DetailsId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021022").FieldValue);
                    gdr["DetailsId"] = N_DetailsId;
                    int N_BatchId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021023").FieldValue);
                    gdr["BatchId"] = N_BatchId;
                    int nQty = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021018").FieldValue);
                    int nRate = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021017").FieldValue);
                    int totalPrice = nQty * nRate;
                    gdr["Total_Cost"] = totalPrice;

                    gdr["COMMAND"] = $@"REMOVE>{slNo.toString()}";

                    GridDt.Rows.Add(gdr);
                    InFormGrid gridInfo = new InFormGrid();
                    gridInfo.grid_id = 0;
                    gridInfo.TabName = "Step 1";
                    gridInfo.GridDataSource = GridDt;

                    fMaster.ShowGridInfo.Remove(existingGrid);
                    fMaster.ShowGridInfo.Add(gridInfo);
                }
                else
                {
                    DataTable GridDt = new DataTable();
                    GridDt.Columns.Add("Sno");
                    GridDt.Columns.Add("ItemId");
                    GridDt.Columns.Add("Item_Name");
                    GridDt.Columns.Add("BatchNo");
                    GridDt.Columns.Add("Expiry_Date");
                    GridDt.Columns.Add("Rate");
                    GridDt.Columns.Add("Qty");
                    GridDt.Columns.Add("MRP");
                    GridDt.Columns.Add("Tax");
                    GridDt.Columns.Add("Active");
                    GridDt.Columns.Add("DetailsId");
                    GridDt.Columns.Add("BatchId");
                    GridDt.Columns.Add("Total_Cost");
                    GridDt.Columns.Add("COMMAND");

                    DataRow gdr = GridDt.NewRow();
                    int slNo = GridDt.Rows.Count + 1;
                    gdr["Sno"] = slNo;
                    string to_ItemId = fParameters.FirstOrDefault(r => r.RID == "INV021027").FieldValue;
                    string to_ItemName = ParamValuesList.FirstOrDefault(r => r.RID == "INV021027" && r.DataValue == to_ItemId).DataText;
                    int intItemID = Convert.ToInt32(to_ItemId);
                    gdr["ItemId"] = to_ItemId;
                    gdr["Item_Name"] = to_ItemName;
                    string N_BatchNo = fParameters.FirstOrDefault(r => r.RID == "INV021015").FieldValue;
                    gdr["BatchNO"] = N_BatchNo;
                    DateTime expiryDate = fParameters.FirstOrDefault(r => r.RID == "INV021016").FieldDateValue;
                    //string N_Expiry_Date = expiryDate != DateTime.MinValue ? expiryDate.ToString("yyyy-MM-dd") : string.Empty;
                    //gdr["Expiry_Date"] = N_Expiry_Date;
                    if (expiryDate != DateTime.MinValue)
                        gdr["Expiry_Date"] = expiryDate.ToString("yyyy-MM-dd");
                    else
                        gdr["Expiry_Date"] = DBNull.Value;  // Use null, not empty string
                    int N_Rate = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021017").FieldValue);
                    gdr["Rate"] = N_Rate;
                    string N_Quantity = fParameters.FirstOrDefault(r => r.RID == "INV021018").FieldValue;
                    gdr["Qty"] = N_Quantity;
                    int N_MRP = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021019").FieldValue);
                    gdr["MRP"] = N_MRP;
                    int N_Tax = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021020").FieldValue);
                    gdr["Tax"] = N_Tax;
                    int N_Active = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV02109").FieldValue);
                    gdr["Active"] = N_Active;
                    int N_DetailsId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021022").FieldValue);
                    gdr["DetailsId"] = N_DetailsId;
                    int N_BatchId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021023").FieldValue);
                    gdr["BatchId"] = N_BatchId;
                    int nQty = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021018").FieldValue);
                    int nRate = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021017").FieldValue);
                    int totalPrice = nQty * nRate;
                    gdr["Total_Cost"] = totalPrice;

                    gdr["COMMAND"] = $@"REMOVE>{slNo.toString()}";

                    GridDt.Rows.Add(gdr);
                    InFormGrid gridInfo = new InFormGrid();
                    gridInfo.grid_id = 0;
                    gridInfo.TabName = "Step 1";
                    gridInfo.GridDataSource = GridDt;
                    fMaster.ShowGridInfo.Add(gridInfo);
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
        public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
         string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string sql = "";
            DataTable dt = new DataTable();
            string vCode = "";
            string vMsg = "";
            var inyHospitalLocationId = mSession.CurrentUser.branch_code;
            try
            {

                DataTable fullgridDt = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0).GridDataSource;

                string xmlGridData = "";
                if (fullgridDt != null && fullgridDt.Rows.Count > 0)
                {

                    for (int i = 0; i < fullgridDt.Columns.Count - 1; i++)
                    {
                        fullgridDt.Columns[i].ColumnName = $@"c{i + 1}";
                    }
                    DataSet ds = new DataSet("AdjSet");
                    ds.Tables.Add(fullgridDt);
                    fullgridDt.TableName = "AdjData"; // Set this to avoid serialization error
                    using (StringWriter sw = new StringWriter())
                    {
                        fullgridDt.WriteXml(sw, XmlWriteMode.IgnoreSchema);
                        xmlGridData = sw.ToString().Replace(",", "*~*");
                    }
                }
                int DocType = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021011").FieldValue);
                string toDocType;
                if (DocType == 0)
                {
                    toDocType = "A";
                }
                else if (DocType == 1)
                {
                    toDocType = "O";
                }
                else
                {
                    toDocType = "";
                }
                
                int intOAId = 0;
                //int intOAId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV02100").FieldValue);
                //string intOAId = fParameters.FirstOrDefault(r => r.RID == "INV02100")?.FieldValue;
                string chrProcessStatus = toDocType;
                string Chrusefor = toDocType;
                var StoreId = fParameters.FirstOrDefault(r => r.RID == "INV02101")?.FieldValue;
                int intApprovedById = int.Parse(fParameters.FirstOrDefault(r => r.RID == "INV02104").FieldValue);
                //int inyHospitalLocationId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV02106").FieldValue);
                int intFacilityId = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV02107").FieldValue);
                //var XMLOpeningAdjusment = fParameters.FirstOrDefault(r => r.RID == "INV02108").FieldValue;
                var XMLOpeningAdjusment = xmlGridData;
                int bitActive = 1;
                int intEncodedBy = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021010").FieldValue);
                //string SaveUniqueId = fParameters.FirstOrDefault(r => r.RID == "INV021012").FieldValue;
                string SaveUniqueId = SaveUniqNo();
                var chvErrorStatus = "";
                
                string chvDocumentNo = fParameters.FirstOrDefault(r => r.RID == "INV021025")?.FieldValue.toString();
                int intAdjustementtype = Convert.ToInt32(fParameters.FirstOrDefault(r => r.RID == "INV021013").FieldValue);
                string? Remarks = fParameters.FirstOrDefault(r => r.RID == "INV02105")?.FieldValue;
                Remarks = Remarks.isNullOrEmpty() ? null : Remarks.Replace(",", "*~*");

                sql = $@"exec SP_SG_PhrSaveOpeningAdjustment_DY '{intOAId}','{StoreId}','{chrProcessStatus}','{Chrusefor}','{intApprovedById}','{Remarks}','{inyHospitalLocationId}','{intFacilityId}','{XMLOpeningAdjusment}','{bitActive}','{intEncodedBy}','{DocType}','{SaveUniqueId}','{intAdjustementtype}','{chvErrorStatus}','{chvDocumentNo}'";

                if (fullgridDt.hasRow())
                {
                    dt = sql.getDataTable();
                    if (dt.hasRow())
                    {
                        vCode = dt.Rows[0][0].toString();
                        vMsg = dt.Rows[0][1].toString();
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
                //rv = $@"0~" + "Permission Save Failed!";

            }

            return rv;
        }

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
