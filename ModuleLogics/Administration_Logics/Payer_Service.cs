using FB_DB_Query;
using FBUtility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
//using TF_Common_Logics;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Administration_Logics
{
    public class Payer_Service
    {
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

        public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
            List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string sql = "";
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            #region State

            if (p.RID == "ADMTOP01016")
            {
                string stateId = fList.FirstOrDefault(r => r.RID == "ADMTOP01016").FieldValue;

                sql = $@"SELECT cityid,cityname FROM citymaster where stateid={stateId} and active=1 order by cityname";
                dt = sql.getDataTable();

                if (dt.hasRow())
                {
                    ParamValuesList.RemoveAll(x => x.RID == "ADMTOP01015");

                    foreach (DataRow dr in dt.Rows)
                    {
                        FieldValues fv = new FieldValues();
                        fv.RID = "ADMTOP01015";
                        fv.DataText = dr["cityname"].toString();
                        fv.DataValue = dr["cityid"].toString();

                        ParamValuesList.Add(fv);
                    }
                }
            }

           #endregion



            rv.Fields = p;
            rv.Fields_List = fList;
            rv.paramValuesList = ParamValuesList;
            rv.fMaster = fMaster;
            rv.vCode = vCode;
            rv.vMsg = vMsg;

            return rv;

        }



        //dosave
        public string doSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
           string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
        {
            string rv = "";
            string sql = "";
            string vCode = "";
            string vMsg = "";
            string CmName = "";
            //FX_Common_Service fxCom = new FX_Common_Service();

            DataTable dt = new DataTable();
            try
            {

                string name = fParameters.FirstOrDefault(r => r.RID == "ADMTOP01011").FieldValue;

                sql = "SELECT Name FROM Company where Name='" + name + "'";
                if (dt.hasRow())
                {
                    CmName = dt.Rows[0]["Name"].toString();
                }


                if (name == CmName)
                {
                    rv = $@"0~Name duplicate";
                    return rv;

                }


                //string instvalue = fxCom.getQuery_SP("SP_SG_SaveUpdateCompany_dy", fMaster, fParameters, "", "", "", mSession);
                //sql = string.Format(@"exec {0} {1}", "SP_SG_SaveUpdateCompany_dy", instvalue);
                //dt = sql.getDataTable_FromOutputVariable("Florabank_online");

                //if (dt.hasRow())
                //{
                //    vCode = dt.Rows[0]["vCode"].toString();
                //    vMsg = dt.Rows[0]["vMsg"].toString();

                //    if (vCode == "1")
                //    {
                //        rv = $@"1~{vMsg}";

                //    }
                //    else
                //    {
                //        rv = $@"0~{vMsg}";
                //    }
                //}



            }
            catch (Exception ex)
            {
                rv = $@"0~{ex.Message}";
            }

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

        
    }
}
