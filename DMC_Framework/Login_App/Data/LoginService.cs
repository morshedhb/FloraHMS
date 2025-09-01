using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FBUtility;
using TFEntity.DataService;

namespace Login_App.Data
{
    public class LoginService
    {
        internal string getConString()
        {
            string rv = "";

            string apiUrl = "TF_CommonApiUrl".getSettingsValue();
            apiUrl = string.Format(@"{0}/SessionConnectionString/FX", apiUrl);

            rv = apiUrl.Get<string>();

            return rv;
        }


        public DataTable getDataTable(string sql)
        {
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            dt = apiUrl.PostAsync<DataTable>(pObj);

            return dt;
        }

    }
}
