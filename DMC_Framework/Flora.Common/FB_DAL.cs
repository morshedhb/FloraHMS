using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;
using FB_DB_Query;

namespace Flora.Common
{
    public class FB_DAL
    {
        private string GetAppSetttingsValueByKey(string KeyName)
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            //var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
            if (path.isNullOrEmpty())
            {
                path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            }
            configurationBuilder.AddJsonFile(path, false);
            var root = configurationBuilder.Build();
            string connectionString = root.GetSection(KeyName).Value;
            return connectionString;
        }

        public DataTable GetDt(string sql)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = GetAppSetttingsValueByKey("FloraCommon");




            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            return dt;
        }




    }
}
