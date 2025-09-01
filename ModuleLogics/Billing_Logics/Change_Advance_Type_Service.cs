using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FB_DB_Query;
using TFEntity.DMC;
using TFEntity;
using FBUtility;
using System.Security.Cryptography.X509Certificates;
using System.Net;
using System.Reflection;

namespace Billing_Logics
{
    class Change_Advance_Type_Service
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

        public dynamic ValueChanged(FormFields p, List<FormFields> fParameters, FormMaster fMaster,
    List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            DataTable dt = new DataTable();
            //p.ShowAddRowYN = "N";
            fMaster.ShowAddRowYN = "N";
            string sql = "";
            var unitId = string.Empty;


            var fromDate = fParameters.FirstOrDefault(r => r.RID == "BMGTOP306")?.FieldDateValue;
            var chrFromDate = fromDate != null ? ((DateTime)fromDate).ToString("yyyy-MM-dd") : null;
            var toDate = fParameters.FirstOrDefault(r => r.RID == "BMGTOP307")?.FieldDateValue;
            var chrToDate = toDate != null ? ((DateTime)toDate).ToString("yyyy-MM-dd") : null;
            var inyHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "BMGTOP303").FieldValue;
            var bitType = 1;
            var intLoginFacilityId = 2;
            var chvReceiptNo = "NULL";

            //For Advance Filter Search
            if (p.RID == "BMGTOP308")
            {

                if (string.IsNullOrWhiteSpace(chrFromDate) || string.IsNullOrWhiteSpace(chrToDate))
                {
                    vCode = "-1";
                    vMsg = "Select To Date and From Date";
                }

                else
                {
                    DataTable dtSearch = new DataTable();

                    sql = $@"SP_SG_RetrieveAdvance_DY {bitType}, '{chvReceiptNo}',{inyHospitalLocationId}, {intLoginFacilityId}, '{chrFromDate}','{chrToDate}'";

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

        // Show detail on Forms
        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
        {
            List<string> rvList = new List<string>();
            rvList.Add("");
            string sql = "";
            string vCode = "";
            string vMsg = "";

            DataTable dt = new DataTable();

            #region Grid Load

            var inyHospitalLocationId = fParameters.FirstOrDefault(r => r.RID == "BMGTOP303").FieldValue;
            var intLoginFacilityId = 2;
            var chrFromDate = "";
            var chrToDate = "";
            var intReceiptId = findText;

            sql = $@"exec SP_SG_GetPatientAdvanceDetails_DY {inyHospitalLocationId}, {intLoginFacilityId}, '{chrFromDate}','{chrToDate}', {intReceiptId}";
            dt = sql.getDataTable();
            if (dt.hasRow())
            {
                var receiptId = dt.Rows[0][1];
                var patientName = dt.Rows[0][7];
                var age = dt.Rows[0][16];
                var UHID = dt.Rows[0][6];
                var DOB = dt.Rows[0][17];
                var mobile = dt.Rows[0][19];
                var address = dt.Rows[0][21];

                //
                AddOrUpdateGridRow(fMaster, fParameters, ParamValuesList, (string)receiptId, (string)patientName, (string)age, (string)UHID, (string)DOB, (string)mobile, (string)address, ref vCode, ref vMsg);
            }

            return rvList;

            #endregion Grid Load

        }

        private void AddOrUpdateGridRow(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValesList, string receiptId, string patientName, string age, string UHID, string DOB,
            string mobile, string address, ref string vCode, ref string vMsg)
        {
            if (fMaster.ShowGridInfo != null && fMaster.ShowGridInfo.Count > 0 && fMaster.ShowGridInfo[0].GridDataSource.hasRow())
            {
                InFormGrid? existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
                DataTable GridDt = existingGrid.GridDataSource.DeepCopy();

                var existingRow = GridDt.AsEnumerable().FirstOrDefault(r => r["receiptId"]?.ToString() == receiptId);

                if (existingRow == null)
                {
                    CreateGridRow(GridDt, fParameters, ParamValesList, fMaster, receiptId, patientName, age, UHID, DOB, mobile, address, ref vCode, ref vMsg);
                }
                else
                {
                    vCode = "0";
                    vMsg = "Item already exists in the grid. Please remove the existing item before adding a new one.";
                }
            }
        }

        private void CreateGridRow(DataTable gridDt, List<FormFields> fParameter, List<FieldValues> ParamValuesList, FormMaster fMaster, string receiptId, string patientName, string age, string UHID, string DOB,
           string mobile, string address, ref string vCode, ref string vMsg, InFormGrid? existingGrid = null)
        {
            DataRow gdr = gridDt.NewRow();

            int slNo = gridDt.Rows.Count + 1;
            gdr["Sno"] = slNo;
            gdr["Receipt_ID"] = receiptId;
            gdr["Patient_Name"] = patientName;
            gdr["Age"] = age;
            gdr["UHID"] = UHID;
            gdr["DOB"] = DOB;
            gdr["Mobile"] = mobile;
            gdr["Address"] = address;
            gridDt.Rows.Add(gdr);

            InFormGrid gridInfo = new InFormGrid();
            gridInfo.grid_id = 0;
            gridInfo.TabName = "Step 1";
            gridInfo.GridDataSource = gridDt;

            if (existingGrid == null)
            {
                existingGrid = fMaster.ShowGridInfo.FirstOrDefault(r => r.grid_id == 0);
            }

            if (existingGrid != null)
            {
                fMaster.ShowGridInfo.Remove(existingGrid);
            }
            fMaster.ShowGridInfo?.Add(gridInfo);
        }

    }
}
