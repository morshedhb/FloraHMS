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
using System.Collections;

namespace Inventory_Setup_Logics
{
    public class SuplierTermTagging_Logic
    {
        public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters,
            List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();
            FormFields p = new FormFields();

            Loadgrid(fParameters, fMaster, paramValuesList, mSession);
           // LoadgridPayment(fParameters, fMaster, paramValuesList, mSession);
            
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


            if (p.RID == "INVSET03092")
            {
                string StoreId = fList.FirstOrDefault(r => r.RID == "INVSET03092").FieldValue;
        

                //if (FacilityId == "-1")
                //{
                //    vCode = "0";
                //    vMsg = $@"Please enter Facility Id";
                //    rv.vCode = vCode;
                //    rv.vMsg = vMsg;
                //    return rv;
                //}

                if (!string.IsNullOrEmpty(StoreId))
                {

                    Loadgrid(fList, fMaster, ParamValuesList, mSession);
                    LoadgridPayment(fList, fMaster, ParamValuesList, mSession);
                    LoadgridWarranty(fList, fMaster, ParamValuesList, mSession);
                    LoadgridGeneral(fList, fMaster, ParamValuesList, mSession);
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
        //for delivery
        private void Loadgrid(List<FormFields> fList, FormMaster fMaster, List<FieldValues> ParamValuesList, MySession mSession)

        {
            DMC_All_Class rv = new DMC_All_Class();
            FormFields p = new FormFields();
            //p.ShowAddRowYN = "N";
            //fMaster.ShowAddRowYN = "N";
            string sql = "";
            DataTable dt = new DataTable();
            //string role = fList.FirstOrDefault(r => r.RID == "GADMRR011").FieldValue;

            string StoreId = fList.FirstOrDefault(r => r.RID == "INVSET03092").FieldValue;

            //string Role1 = role;

            sql = $@"SELECT p.NotesId, p.Notes,CASE WHEN s.Active = 1 THEN 1 ELSE 0 END AS Active
        FROM 
            PhrPONotes p
        LEFT JOIN 
            SupplierNotesTagging s 
            ON p.NotesId = s.NotesId AND s.SupplierId = '{StoreId}' WHERE p.Flag = 'D'";



            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                fList.FirstOrDefault(r => r.RID == "INVSET03096").gridFieldSource.Rows.Clear();

                for (int x = 0; x < dt.Rows.Count; x++)
                {

                    DataRow dr = fList.FirstOrDefault(r => r.RID == "INVSET03096").gridFieldSource.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dr[i] = dt.Rows[x][i];
                    }
                    fList.FirstOrDefault(r => r.RID == "INVSET03096").gridFieldSource.Rows.Add(dr);
                }
                fList.FirstOrDefault(r => r.RID == "INVSET03096").resetGridUI();
                fList.FirstOrDefault(r => r.RID == "INVSET03096").VisibleYN = "Y";
                fList.FirstOrDefault(r => r.RID == "INVSET03096").ShowAddRowYN = "N";

                var RowIds = fList.FirstOrDefault(r => r.RID == "INVSET03096").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
                foreach (int rowId in RowIds)
                {
                    string enable = fList.FirstOrDefault(r => r.RID == "INVSET03096").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Active".toUpper()).value;

                    if (enable != "0" && !string.IsNullOrWhiteSpace(enable))
                    {
                        fList.FirstOrDefault(r => r.RID == "INVSET03096").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected = true;

                    }
                }




            }

        }

        //for payment
        private void LoadgridPayment(List<FormFields> fList, FormMaster fMaster, List<FieldValues> ParamValuesList, MySession mSession)

        {
            DMC_All_Class rv = new DMC_All_Class();
            FormFields p = new FormFields();
            //p.ShowAddRowYN = "N";
            //fMaster.ShowAddRowYN = "N";
            string sql = "";
            DataTable dt = new DataTable();
            //string role = fList.FirstOrDefault(r => r.RID == "GADMRR011").FieldValue;

            string StoreId = fList.FirstOrDefault(r => r.RID == "INVSET03092").FieldValue;

            //string Role1 = role;

            sql = $@"SELECT 
            p.NotesId, 
            p.Notes, 
            CASE WHEN s.Active = 1 THEN 1 ELSE 0 END AS Active
        FROM 
            PhrPONotes p
        LEFT JOIN 
            SupplierNotesTagging s 
            ON p.NotesId = s.NotesId AND s.SupplierId ='{StoreId}' WHERE p.Flag = 'P'";



            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                fList.FirstOrDefault(r => r.RID == "INVSET030911").gridFieldSource.Rows.Clear();

                for (int x = 0; x < dt.Rows.Count; x++)
                {

                    DataRow dr = fList.FirstOrDefault(r => r.RID == "INVSET030911").gridFieldSource.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dr[i] = dt.Rows[x][i];
                    }
                    fList.FirstOrDefault(r => r.RID == "INVSET030911").gridFieldSource.Rows.Add(dr);
                }
                fList.FirstOrDefault(r => r.RID == "INVSET030911").resetGridUI();
                fList.FirstOrDefault(r => r.RID == "INVSET030911").VisibleYN = "Y";
                fList.FirstOrDefault(r => r.RID == "INVSET030911").ShowAddRowYN = "N";

                var RowIds = fList.FirstOrDefault(r => r.RID == "INVSET030911").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
                foreach (int rowId in RowIds)
                {
                    string enable = fList.FirstOrDefault(r => r.RID == "INVSET030911").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Active".toUpper()).value;

                    if (enable != "0" && !string.IsNullOrWhiteSpace(enable))
                    {
                        fList.FirstOrDefault(r => r.RID == "INVSET030911").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected = true;

                    }
                }




            }

        }

        //for warranty
        private void LoadgridWarranty(List<FormFields> fList, FormMaster fMaster, List<FieldValues> ParamValuesList, MySession mSession)

        {
            DMC_All_Class rv = new DMC_All_Class();
            FormFields p = new FormFields();
            //p.ShowAddRowYN = "N";
            //fMaster.ShowAddRowYN = "N";
            string sql = "";
            DataTable dt = new DataTable();
            //string role = fList.FirstOrDefault(r => r.RID == "GADMRR011").FieldValue;

            string StoreId = fList.FirstOrDefault(r => r.RID == "INVSET03092").FieldValue;

            //string Role1 = role;

            sql = $@"SELECT 
            p.NotesId, 
            p.Notes, 
            CASE WHEN s.Active = 1 THEN 1 ELSE 0 END AS Active
        FROM 
            PhrPONotes p
        LEFT JOIN 
            SupplierNotesTagging s 
            ON p.NotesId = s.NotesId AND s.SupplierId ='{StoreId}' WHERE p.Flag = 'W'";



            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                fList.FirstOrDefault(r => r.RID == "INVSET030915").gridFieldSource.Rows.Clear();

                for (int x = 0; x < dt.Rows.Count; x++)
                {

                    DataRow dr = fList.FirstOrDefault(r => r.RID == "INVSET030915").gridFieldSource.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dr[i] = dt.Rows[x][i];
                    }
                    fList.FirstOrDefault(r => r.RID == "INVSET030915").gridFieldSource.Rows.Add(dr);
                }
                fList.FirstOrDefault(r => r.RID == "INVSET030915").resetGridUI();
                fList.FirstOrDefault(r => r.RID == "INVSET030915").VisibleYN = "Y";
                fList.FirstOrDefault(r => r.RID == "INVSET030915").ShowAddRowYN = "N";

                var RowIds = fList.FirstOrDefault(r => r.RID == "INVSET030915").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
                foreach (int rowId in RowIds)
                {
                    string enable = fList.FirstOrDefault(r => r.RID == "INVSET030915").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Active".toUpper()).value;

                    if (enable != "0" && !string.IsNullOrWhiteSpace(enable))
                    {
                        fList.FirstOrDefault(r => r.RID == "INVSET030915").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected = true;

                    }
                }




            }

        }

        //for general
        private void LoadgridGeneral(List<FormFields> fList, FormMaster fMaster, List<FieldValues> ParamValuesList, MySession mSession)

        {
            DMC_All_Class rv = new DMC_All_Class();
            FormFields p = new FormFields();
            //p.ShowAddRowYN = "N";
            //fMaster.ShowAddRowYN = "N";
            string sql = "";
            DataTable dt = new DataTable();
            //string role = fList.FirstOrDefault(r => r.RID == "GADMRR011").FieldValue;

            string StoreId = fList.FirstOrDefault(r => r.RID == "INVSET03092").FieldValue;

            //string Role1 = role;

            sql = $@"SELECT 
            p.NotesId, 
            p.Notes, 
            CASE WHEN s.Active = 1 THEN 1 ELSE 0 END AS Active
        FROM 
            PhrPONotes p
        LEFT JOIN 
            SupplierNotesTagging s 
            ON p.NotesId = s.NotesId AND s.SupplierId ='{StoreId}' WHERE p.Flag = 'G'";



            dt = sql.getDataTable();
            if (dt.hasRow())
            {

                fList.FirstOrDefault(r => r.RID == "INVSET030919").gridFieldSource.Rows.Clear();

                for (int x = 0; x < dt.Rows.Count; x++)
                {

                    DataRow dr = fList.FirstOrDefault(r => r.RID == "INVSET030919").gridFieldSource.NewRow();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        dr[i] = dt.Rows[x][i];
                    }
                    fList.FirstOrDefault(r => r.RID == "INVSET030919").gridFieldSource.Rows.Add(dr);
                }
                fList.FirstOrDefault(r => r.RID == "INVSET030919").resetGridUI();
                fList.FirstOrDefault(r => r.RID == "INVSET030919").VisibleYN = "Y";
                fList.FirstOrDefault(r => r.RID == "INVSET030919").ShowAddRowYN = "N";

                var RowIds = fList.FirstOrDefault(r => r.RID == "INVSET030919").gridValueList.DistinctBy(r => r.rowid).Select(x => x.rowid).ToList();
                foreach (int rowId in RowIds)
                {
                    string enable = fList.FirstOrDefault(r => r.RID == "INVSET030919").gridValueList.FirstOrDefault(x => x.rowid == rowId && x.columnName.toUpper() == "Active".toUpper()).value;

                    if (enable != "0" && !string.IsNullOrWhiteSpace(enable))
                    {
                        fList.FirstOrDefault(r => r.RID == "INVSET030919").gridValueList.FirstOrDefault(x => x.rowid == rowId).isSelected = true;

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
                var allIds = string.Empty;
                var dType = fParameters.FirstOrDefault(r => r.RID == "INVSET03096").gridValueList.Where(x => x.isSelected == true).ToList();
                var pType = fParameters.FirstOrDefault(r => r.RID == "INVSET030911").gridValueList.Where(x => x.isSelected == true).ToList();
                var wType = fParameters.FirstOrDefault(r => r.RID == "INVSET030915").gridValueList.Where(x => x.isSelected == true).ToList();
                var gType = fParameters.FirstOrDefault(r => r.RID == "INVSET030919").gridValueList.Where(x => x.isSelected == true).ToList();

            var dTypeId =    string.Join("~",dType.Select(r => r.value).ToList());
            var pTypeId =    string.Join("~",pType.Select(r => r.value).ToList());
            var wTypeId =    string.Join("~",wType.Select(r => r.value).ToList());
            var gTypeId =    string.Join("~",gType.Select(r => r.value).ToList());

            var parts = new[] { dTypeId, pTypeId, wTypeId, gTypeId }.Where(s => !string.IsNullOrEmpty(s));

                allIds = string.Join("~", parts);



                var hosLoc = int.Parse(mSession.CurrentUser.branch_code);
                var userCode = int.Parse(mSession.CurrentUser.branch_code);
                var facId = 2;
                var storeiId = int.Parse(fParameters.FirstOrDefault(x => x.RID == "INVSET03092").FieldValue);
                var notesId = 0;
                var Active = 0;
                sql = $@"EXEC SP_SG_SaveSupplierTermsTagging_DY '{hosLoc}','{facId}','{storeiId}','{notesId}','{Active}','{userCode}','{allIds}',";
                dt = sql.getDataTable("SeegmaHMS");

                //if (dt.hasRow())
                //{
                //    vCode = dt.Rows[0]["vCode"].toString();
                //    vMsg = dt.Rows[0]["vMsg"].toString();

                //    if (vCode != "OK")
                //    {
                //        rv = $@"0~" + vMsg;
                //        return rv;
                //    }
                //}
                //else
                //{
                //    //dbCon_Trn.RollBack();
                //    rv = $@"0~Operation Failed !!!";
                //    return rv;
                //}



                rv = $@"1~" + "Permission Saved Successfully.";
                //loadgrid(fParameters, fMaster, ParamValuesList, mSession);
            }
            catch (Exception ex)
            {
                rv = ex.Message;
                rv = $@"0~" + "Permission Save Failed!";
            }
            return rv;
        }

    }
}


