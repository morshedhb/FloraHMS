using System;
using System.Collections.Generic;
//using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using BR.Common.DataService;
using FBUtility;
using Microsoft.Extensions.Configuration;
using TFEntity.DMC;

namespace TFDataService
{
    public class DBCon
    {
        public static string GetAppSetttingsValueByKey(string KeyName)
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


        public static DbAgent GetCon(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleCon(conStrName);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                //DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                //return db;

                string settingsValue = GetAppSetttingsValueByKey("ConnectionString");
                string conS = string.Format(settingsValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);

                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
                return db;

            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;

        }
        public static DbAgent GetCon(string conStrName, FormSettings formSettings)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_fh.dbOptions = dbOptions;
				}

				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                DbAgent dbo_oracle = GetOracleCon(conStrName);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					dbo_oracle.dbOptions = dbOptions;
				}


				return dbo_oracle;
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                //DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                //return db;

                string settingsValue = GetAppSetttingsValueByKey("ConnectionString");
                string conS = string.Format(settingsValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);

                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db.dbOptions = dbOptions;
				}

				return db;

            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            if(formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
            {
                Dictionary<string, string> dbOptions = new Dictionary<string, string>();
                dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
                dbOptions.Add("profile_user_code", formSettings.user_code.toString());
                dbo.dbOptions = dbOptions;
			}

            return dbo;

        }

        public static DbAgent GetCon(string conStrName, string app_db_name)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = "";
            if (app_db_name.isNullOrEmpty())
            {
                APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");
            }
            else
            {
                APP_DB_Name = app_db_name;
            }


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleCon(conStrName, app_db_name);
            }


            /* commented by Zaman at 30-11-2023
            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {

                if (GlobalVariables.app_db_name.toUpper() == APP_DB_Name.toUpper())
                {
                    DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                    return db;
                }
            }
            */


            // Added by Zaman at 30-11-2023
            if (GlobalVariables.conString_List != null && GlobalVariables.conString_List.Any(r => r.dbName.toUpper() == APP_DB_Name.toUpper()))
            {
                dbconstring dbInfo = GlobalVariables.conString_List.FirstOrDefault(r => r.dbName == APP_DB_Name.toUpper());

                DbAgent db = new DbAgent(dbInfo.fullConString, dbInfo.dbProvider);
                return db;
            }



            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;
            GlobalVariables.app_db_name = APP_DB_Name;

            // Added by Zaman at 30-11-2023
            dbconstring dCon = new dbconstring();
            dCon.dbName = APP_DB_Name.toUpper();
            dCon.fullConString = conStringForApplication;
            dCon.dbProvider = conStrProvider;
            GlobalVariables.conString_List.Add(dCon);


            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;

        }
        public static DbAgent GetCon(string conStrName, string app_db_name, FormSettings formSettings)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_fh.dbOptions = dbOptions;
				}

				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = "";
            if (app_db_name.isNullOrEmpty())
            {
                APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");
            }
            else
            {
                APP_DB_Name = app_db_name;
            }


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                DbAgent db_oracle =  GetOracleCon(conStrName, app_db_name);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_oracle.dbOptions = dbOptions;
				}

				return db_oracle;
            }


            /* commented by Zaman at 30-11-2023
            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {

                if (GlobalVariables.app_db_name.toUpper() == APP_DB_Name.toUpper())
                {
                    DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                    return db;
                }
            }
            */


            // Added by Zaman at 30-11-2023
            if (GlobalVariables.conString_List != null && GlobalVariables.conString_List.Any(r => r.dbName.toUpper() == APP_DB_Name.toUpper()))
            {
                dbconstring dbInfo = GlobalVariables.conString_List.FirstOrDefault(r => r.dbName == APP_DB_Name.toUpper());

                DbAgent db = new DbAgent(dbInfo.fullConString, dbInfo.dbProvider);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db.dbOptions = dbOptions;
				}


				return db;
            }



            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;
            GlobalVariables.app_db_name = APP_DB_Name;

            // Added by Zaman at 30-11-2023
            dbconstring dCon = new dbconstring();
            dCon.dbName = APP_DB_Name.toUpper();
            dCon.fullConString = conStringForApplication;
            dCon.dbProvider = conStrProvider;
            GlobalVariables.conString_List.Add(dCon);


            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

			if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
			{
				Dictionary<string, string> dbOptions = new Dictionary<string, string>();
				dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
				dbOptions.Add("profile_user_code", formSettings.user_code.toString());
				dbo.dbOptions = dbOptions;
			}



			return dbo;

        }


        private static DbAgent GetOracleCon(string conStrName)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                //DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                //return db;


                GlobalVariables.dbUser = APP_DB_Name;

                string settingsValue = GetAppSetttingsValueByKey("ConnectionString_Oracle");
                string conS = string.Format(settingsValue, GlobalVariables.dbUser, GlobalVariables.dbPass);



                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
                return db;

            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "Oracle.ManagedDataAccess.Client";




            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            string conStrForSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = APP_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            //DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            //return db;

            GlobalVariables.conStringName = conStrName;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;


        }
        private static DbAgent GetOracleCon(string conStrName, string app_db_name)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = "";
            if (app_db_name.isNullOrEmpty())
            {
                APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");
            }
            else
            {
                APP_DB_Name = app_db_name;
            }

            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                if (GlobalVariables.app_db_name.toUpper() == APP_DB_Name.toUpper())
                {
                    //DbAgent db = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
                    //return db;

                    GlobalVariables.dbUser = APP_DB_Name;

                    string settingsValue = GetAppSetttingsValueByKey("ConnectionString_Oracle");
                    string conS = string.Format(settingsValue, GlobalVariables.dbUser, GlobalVariables.dbPass);



                    DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
                    return db;

                }
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "Oracle.ManagedDataAccess.Client";




            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            string conStrForSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = APP_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            //DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            //return db;

            GlobalVariables.conStringName = conStrName;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;
            GlobalVariables.app_db_name = APP_DB_Name;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;


        }


        public static DbAgent GetCon_DMC(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleCon_DMC(conStrName);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                string settingsValue = GetAppSetttingsValueByKey("ConnectionString");
                string conS = string.Format(settingsValue, DMC_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);

                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
                return db;
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString_DMC");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue, DMC_DB_Name, userID, pass);
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");


            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;



        }
        public static DbAgent GetCon_DMC(string conStrName, FormSettings formSettings)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);

				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_fh.dbOptions = dbOptions;
				}


				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                DbAgent db_oracle = GetOracleCon_DMC(conStrName);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_oracle.dbOptions = dbOptions;
				}

				return db_oracle;
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                string settingsValue = GetAppSetttingsValueByKey("ConnectionString");
                string conS = string.Format(settingsValue, DMC_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);

                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db.dbOptions = dbOptions;
				}

				return db;
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString_DMC");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue, DMC_DB_Name, userID, pass);
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");


            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
			if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
			{
				Dictionary<string, string> dbOptions = new Dictionary<string, string>();
				dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
				dbOptions.Add("profile_user_code", formSettings.user_code.toString());
				dbo.dbOptions = dbOptions;
			}

			return dbo;



        }

        private static DbAgent GetOracleCon_DMC(string conStrName)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                string settingsValue = GetAppSetttingsValueByKey("ConnectionString_Oracle_DMC");
                //string conS = string.Format(settingsValue, DMC_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);
                string conS = string.Format(settingsValue, DMC_DB_Name, GlobalVariables.dbPass);

                DbAgent db = new DbAgent(conS, GlobalVariables.conProvider);
                return db;
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "Oracle.ManagedDataAccess.Client";




            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle_DMC");
            string conStrForSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = DMC_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            //DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            //return db;

            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);

            return dbo;


        }





        public static DbAgent GetHistoryCon(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			//string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];
			string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetHistoryCon_Oracle(conStrName);
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue, "SeegmaHMS", userID, pass);
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;



        }
        private static DbAgent GetHistoryCon_Oracle(string conStrName)
        {
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue_Oracle, "SeegmaHMS", userID, pass);
            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;

        }







        public static DbAgent GetIBCon(string conStrName)
        {
            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetIBCon_Oracle(conStrName);
            }

            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            string userID = conStr.Split(';')[0].DoDecrypt().Substring(6);
            string pass = conStr.Split(';')[1].DoDecrypt().Substring(6);

            ////conStr = conStr.Replace("Secret", "");


            string configValue = GetAppSetttingsValueByKey("ConnectionStringIB");

            var conStringForApplication = string.Format(configValue, "Florabank_Internet", userID, pass);



            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;



        }
        public static DbAgent GetIBCon_Oracle(string conStrName)
        {

            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            string userID = conStr.Split(';')[0].DoDecrypt().Substring(6);
            string pass = conStr.Split(';')[1].DoDecrypt().Substring(6);

            ////conStr = conStr.Replace("Secret", "");


            string configValue = GetAppSetttingsValueByKey("ConnectionStringIB");
            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");

            var conStringForApplication = string.Format(configValue_Oracle, "Florabank_Internet", userID, pass);



            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;



        }

        public static DbAgent GetReportCon(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetReportCon_Oracle(conStrName);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conStringReport))
            {
                DbAgent db = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);
                return db;
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            string configValue = GetAppSetttingsValueByKey("ConnectionStringReport");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue, APP_DB_Name, userID, pass);
            }


            /*

            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;
            */


            GlobalVariables.conStringReport = conStringForApplication;
            GlobalVariables.conProviderReport = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);

            return dbo;



        }
        public static DbAgent GetReportCon(string conStrName, FormSettings formSettings)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_fh.dbOptions = dbOptions;
				}

				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                DbAgent db_oracle =  GetReportCon_Oracle(conStrName);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_oracle.dbOptions = dbOptions;
				}

                return db_oracle;   
			}


			if (!string.IsNullOrWhiteSpace(GlobalVariables.conStringReport))
            {
                DbAgent db = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db.dbOptions = dbOptions;
				}

				return db;
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            string configValue = GetAppSetttingsValueByKey("ConnectionStringReport");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                conStringForApplication = string.Format(configValue, APP_DB_Name, userID, pass);
            }


            /*

            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            return db;
            */


            GlobalVariables.conStringReport = conStringForApplication;
            GlobalVariables.conProviderReport = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);
			if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
			{
				Dictionary<string, string> dbOptions = new Dictionary<string, string>();
				dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
				dbOptions.Add("profile_user_code", formSettings.user_code.toString());
				dbo.dbOptions = dbOptions;
			}

			return dbo;



        }

        public static DbAgent GetReportCon_Oracle(string conStrName)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            if (!string.IsNullOrWhiteSpace(GlobalVariables.conStringReport))
            {
                DbAgent db = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);
                return db;
            }

            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_OracleReport");
            if (configValue_Oracle.isNullOrEmpty())
            {
                configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            }

            string conStrForSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");





            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = APP_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);
            }


            GlobalVariables.conStringReport = conStringForApplication;
            GlobalVariables.conProviderReport = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conStringReport, GlobalVariables.conProviderReport);

            return dbo;




        }



        public static string GetConString(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				//DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return fullConStr;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            string rv = "";

            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleConString(conStrName);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                return GlobalVariables.conString;
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            rv = conStringForApplication;

            return rv;

        }
        public static string GetConString(string conStrName, string app_db_name)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				//DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return fullConStr;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = "";

            if (app_db_name.isNullOrEmpty())
            {
                APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");
            }
            else
            {
                APP_DB_Name = app_db_name;
            }



            string rv = "";

            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleConString(conStrName,app_db_name);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                if (GlobalVariables.app_db_name.toUpper() == APP_DB_Name.toUpper())
                {
                    return GlobalVariables.conString;
                }
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey("ConnectionString");
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser, GlobalVariables.dbPass);


            GlobalVariables.conStringName = conStringForApplication;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;
            GlobalVariables.app_db_name = APP_DB_Name;

                rv = conStringForApplication;

            return rv;

        }

        private static string GetOracleConString(string conStrName)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");

            string rv = "";
            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                return GlobalVariables.conString;
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "Oracle.ManagedDataAccess.Client";




            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            string ConSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(ConSys36, conStrProvider);




            //string conOracle = $@"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=172.16.22.125)(PORT=1523)))
            //                        (CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=FLORAPDB)));User Id=system36;Password=sys36;";
            //DbAgent dbTemp = new DbAgent(conOracle, "Oracle.ManagedDataAccess.Client");




            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = APP_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            //DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            //return db;

            GlobalVariables.conStringName = conStrName;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;

            //DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
            rv = conStringForApplication;

            return rv;


        }
        private static string GetOracleConString(string conStrName, string app_db_name)
        {
            string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = "";

            if (app_db_name.isNullOrEmpty())
            {
                APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");
            }
            else
            {
                APP_DB_Name = app_db_name;
            }


            string rv = "";
            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString))
            {
                if (GlobalVariables.app_db_name.toUpper() == APP_DB_Name.toUpper())
                {
                    return GlobalVariables.conString;
                }
            }


            //string conStr = ConfigurationSettings.AppSettings[conStrName];
            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "Oracle.ManagedDataAccess.Client";




            //conStr = conStr.ToDecrypt();
            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");


            string configValue_Oracle = GetAppSetttingsValueByKey("ConnectionString_Oracle");
            string ConSys36 = string.Format(configValue_Oracle, "system36", "sys36");
            DbAgent dbTemp = new DbAgent(ConSys36, conStrProvider);




            //string conOracle = $@"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=172.16.22.125)(PORT=1523)))
            //                        (CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=FLORAPDB)));User Id=system36;Password=sys36;";
            //DbAgent dbTemp = new DbAgent(conOracle, "Oracle.ManagedDataAccess.Client");




            //DataTable dt = dbTemp.GetDataTable("SELECT * FROM system36");
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM DBO.wv_net_system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["netappuser"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["netappass"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                userID = APP_DB_Name;

                conStringForApplication = string.Format(configValue_Oracle, userID, pass);

                GlobalVariables.dbUser = userID;
                GlobalVariables.dbPass = pass;

            }


            //string dbConnection = string.Format(@"server=172.31.5.10; database=SeegmaHMS; user id=sa; password='fsbank");

            //DbAgent db = new DbAgent(conStringForApplication, conStrProvider);

            //return db;

            GlobalVariables.conStringName = conStrName;
            GlobalVariables.conString = conStringForApplication;
            GlobalVariables.conProvider = conStrProvider;
            GlobalVariables.app_db_name = APP_DB_Name;

            //DbAgent dbo = new DbAgent(GlobalVariables.conString, GlobalVariables.conProvider);
            rv = conStringForApplication;

            return rv;


        }






        public static DbAgent GetCon_2ndCon(string conStrName)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                return GetOracleCon(conStrName);
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString_TF_2ndCon))
            {
                DbAgent db = new DbAgent(GlobalVariables.conString_TF_2ndCon, GlobalVariables.conProvider_TF_2ndCon);
                return db;
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey(conStrName);
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser_TF_2ndCon = userID;
                GlobalVariables.dbPass_TF_2ndCon = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser_TF_2ndCon, GlobalVariables.dbPass_TF_2ndCon);


            GlobalVariables.conStringName_TF_2ndCon = conStringForApplication;
            GlobalVariables.conString_TF_2ndCon = conStringForApplication;
            GlobalVariables.conProvider_TF_2ndCon = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString_TF_2ndCon, GlobalVariables.conProvider_TF_2ndCon);

            return dbo;

        }
        public static DbAgent GetCon_2ndCon(string conStrName,FormSettings formSettings)
        {
			string APPID = GetAppSetttingsValueByKey("APPID");
			if (APPID == "FH")
			{
				string ConnectionString = GetAppSetttingsValueByKey("ConnectionString");
				string conProvider = "System.Data.SqlClient";
				string DB_User = GetAppSetttingsValueByKey("DB_User");
				string DB_Pass = GetAppSetttingsValueByKey("DB_Pass");

				string fullConStr = string.Format(ConnectionString, "SeegmaHMS", DB_User, DB_Pass);
				DbAgent db_fh = new DbAgent(fullConStr, conProvider);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_fh.dbOptions = dbOptions;
				}

				return db_fh;
			}

			string DMC_DB_Name = GetAppSetttingsValueByKey("DMC_DB");
            string APP_DB_Name = GetAppSetttingsValueByKey("APP_DB");


            string DatabaseType = GetAppSetttingsValueByKey("DatabaseType");

            if (!string.IsNullOrEmpty(DatabaseType) && DatabaseType.ToUpper() == "ORACLE")
            {
                DbAgent db_oracle = GetOracleCon(conStrName);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db_oracle.dbOptions = dbOptions;
				}

				return db_oracle;
            }


            if (!string.IsNullOrWhiteSpace(GlobalVariables.conString_TF_2ndCon))
            {
                DbAgent db = new DbAgent(GlobalVariables.conString_TF_2ndCon, GlobalVariables.conProvider_TF_2ndCon);
				if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
				{
					Dictionary<string, string> dbOptions = new Dictionary<string, string>();
					dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
					dbOptions.Add("profile_user_code", formSettings.user_code.toString());
					db.dbOptions = dbOptions;
				}

				return db;
            }


            string conStr = GetAppSetttingsValueByKey(conStrName);
            string ProviderValue = conStrName + "Provider";
            string conStrProvider = GetAppSetttingsValueByKey(ProviderValue);

            conStrProvider = "System.Data.SqlClient";


            //conStr = conStr.DoDecrypt();
            //conStr = conStr.Substring(6);//for removing first 6 charecter like   'Secret'

            //conStr = conStr.Replace("Secret", "");

            //string configValue = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string configValue = GetAppSetttingsValueByKey(conStrName);
            string conStrForSys36 = string.Format(configValue, "florabank_online", "system36", "sys36");
            DbAgent dbTemp = new DbAgent(conStrForSys36, conStrProvider);
            DataTable dt = dbTemp.GetDataTable("SELECT * FROM dbo.system36");



            string conStringForApplication = "";
            if (dt != null && dt.Rows.Count > 0)
            {
                string userID = dt.Rows[0]["web_app_user_name"].toString().ToDecrypt().Substring(6).Replace("Secret", "");
                string pass = dt.Rows[0]["system36_net"].toString().ToDecrypt().Substring(6).Replace("Secret", "");

                GlobalVariables.dbUser_TF_2ndCon = userID;
                GlobalVariables.dbPass_TF_2ndCon = pass;

            }

            conStringForApplication = string.Format(configValue, APP_DB_Name, GlobalVariables.dbUser_TF_2ndCon, GlobalVariables.dbPass_TF_2ndCon);


            GlobalVariables.conStringName_TF_2ndCon = conStringForApplication;
            GlobalVariables.conString_TF_2ndCon = conStringForApplication;
            GlobalVariables.conProvider_TF_2ndCon = conStrProvider;

            DbAgent dbo = new DbAgent(GlobalVariables.conString_TF_2ndCon, GlobalVariables.conProvider_TF_2ndCon);
			if (formSettings != null && !formSettings.ActiveProfilerYN.isNullOrEmpty() && formSettings.ActiveProfilerYN == "Y")
			{
				Dictionary<string, string> dbOptions = new Dictionary<string, string>();
				dbOptions.Add("ActiveProfilerYN", formSettings.ActiveProfilerYN);
				dbOptions.Add("profile_user_code", formSettings.user_code.toString());
				dbo.dbOptions = dbOptions;
			}

			return dbo;

        }





    }
}
