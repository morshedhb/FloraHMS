using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using TFEntity.DataService;
using FBUtility;
using TFEntity.DMC;
using FB_DB_Query;



namespace TF_Common_Logics
{
    public class Get_Data
    {

		public FormSettings formSettings { get; set; } = new FormSettings();
		//public Get_Data()
		//{
			
		//}

		public Get_Data(FormSettings _formSettings)
		{
			formSettings = _formSettings;
		}


		#region For FX Only

		public DataTable getDataTable_Ext(string sql)
        {
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = "APP_DB".getSettingsValue();
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

            return dt;
        }
        public DataTable getDataTable_Ext(string sql, FormMaster fMaster)
        {
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = fMaster.app_db_name;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            return dt;
        }


        #endregion




        #region Common/other modules/ CBS

        public DataTable GetTable(string sql, FormMaster fMaster)
        {
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = fMaster.app_db_name;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            return dt;
        }

        public DataTable GetTable(string sql)
        {
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; pObj.formSettings = formSettings;
            pObj.app_db_name = "APP_DB".getSettingsValue();
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

            return dt;
        }



        #endregion




    }
}
