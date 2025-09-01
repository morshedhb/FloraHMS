using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity.DMC;
using TFEntity;
using FB_DB_Query;
using FBUtility;
using TFEntity.DataService;

namespace Administration_Logics.Refer_Doctor_Master_Service
{
    class Refer_Doctor_Master_Service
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



        public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
        {
            List<string> rvList = new List<string>();
            rvList.Add("");
            string sql = "";
            DataTable dt = new DataTable();

            try
            {
                //string ward_station = fParameters.FirstOrDefault(r => r.RID == "ADMTOP021010").FieldValue;
                //var ward_station = findText.Substring(0, 1).ToUpper(); //W or S
                var id_code = findText;//.Substring(1, findText.Length - 1); //code
                //dt = getDataTable_Ext($"EXEC SP_SG_SearchWardStation_DY '{findText[0]}'");


                sql = $"select Id, Name,DegreeDesigination,Address,Country,State,City,Email,RefRegionId,Active, \tSpecilizationid,Pin,Fax,LicenseId,ReleaseUnsettledBillFee,FacilityId,MarketingEmployeeId,Remarks from ReferDoctorMaster where id = '{id_code}'";
                dt = getDataTable_Ext(sql);
                if (dt.hasRow())
                {
                    foreach (DataColumn dc in dt.Columns)
                    {
                        string fieldValue = dt.Rows[0][dc.ColumnName].toString();
                        var a = fParameters.FirstOrDefault(r => r.ColName.ToUpper() == dc.ColumnName.ToUpper());
                        if (a != null)
                        {
                            a.FieldValue = fieldValue;

                        }
                        else
                        {

                        }
                    }
                }

                rvList[0] = findText;
            }
            catch (Exception ex)
            {
                rvList.Add(ex.Message);
            }

            return rvList;
        }

    }
}
