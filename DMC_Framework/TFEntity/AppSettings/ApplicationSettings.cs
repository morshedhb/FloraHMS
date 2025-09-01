using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TFEntity.AppSettings
{
    [Serializable]
    public class ApplicationSettings
    {
        public string DatabaseType { get; set; }
        public string AllowPartialSaving { get; set; }
        public string ApplicationType { get; set; }//GB or FX 



        //public string ValueBindDelay { get; set; }
        //public string isSwift { get; set; }
        //public string ReportLogoPath { get; set; }
        //public string ShowCommandYN { get; set; }
        //public string DocStoragePath { get; set; }
        //public string IslamicBackgroundColor { get; set; }
        //public string ConevntionBackgroundColor { get; set; }
        //public string IslamicYN { get; set; }
        //public string SanctionScreeningYN { get; set; }
        //public string DMC_DB { get; set; }
        //public string APP_DB { get; set; }
        //public string BTN_Done_Caption { get; set; }
        //public string EncryptionMethod { get; set; }
        //public string NewSessionOnRefresh { get; set; }
        //public string ApplicationName { get; set; }
        //public string BrandName { get; set; }
        //public string APPID { get; set; }
        //public string RestrictChar { get; set; }
        //public string MailUserPass { get; set; }
        //public string SecurityMethodOldYN { get; set; }
        //public string AutoStatePostBackTime { get; set; }
        //public string ConStr { get; set; }
        //public string ConStrProvider { get; set; }
        //public string ConStrGetLookUp { get; set; }
        //public string ConStrGetLookUpProvider { get; set; }
        //public string ConnectionString { get; set; }
        //public string ConnectionStringHistory { get; set; }
        //public string ConnectionStringIB { get; set; }
        //public string ConnectionStringReport { get; set; }
        //public string ConnectionString_Oracle { get; set; }
        //public string ConnectionString_OracleReport { get; set; }
        //public string ConnectionString_DMC { get; set; }
        //public string ConnectionString_Oracle_DMC { get; set; }
        //public string TF_2ndCon { get; set; }
        //public string TF_2ndCon_Oracle { get; set; }
        //public string TF_CommonApiUrl { get; set; }
        //public string dmcApiUrl { get; set; }
        //public string TF_2ndConApiUrl { get; set; }
        //public string FloraCommon { get; set; }
        //public string FloraBankPublic { get; set; }
        //public string FBLogApiUrl { get; set; }
        //public string DbAgentApiUrl { get; set; }

        //public SessionTableInfo SessionTable { get; set; }
        //public List<ApiServerInfo> ApiServerIpList { get; set; }

}



    //public class SessionTableInfo
    //{
    //    public string TableName { get; set; }
    //    public string SessionTimeOut { get; set; }

    //}


    //public class ApiServerInfo
    //{
    //    public string server_name { get; set; }
    //    public string server_id { get; set; }
    //}




}
