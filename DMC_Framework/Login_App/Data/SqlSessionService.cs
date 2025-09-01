using FB_DB_Query;
using FBUtility;
using Newtonsoft.Json;
using System;
using System.Data;
using TFEntity;
using TFEntity.DataService;


namespace Login_App.Data
{
    public class SqlSessionService
    {

        public DataTable getDataTable(string sql)
        {
            return sql.getDataTable_byAPI();
            /*
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            dt = apiUrl.PostAsync<DataTable>(pObj);

            return dt;
            */
        }
        public DataTable ExecuteNonQuery(string sql)
        {
            return sql.ExecuteNonQuery();

            /*
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity();
            DataTable dt = new DataTable();

            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "ExecuteNonQuery");
            pObj = new SpExecute_Entity();
            pObj.sp_name = sql;
            dt = apiUrl.PostAsync<DataTable>(pObj);

            return dt;
            */
        }


        #region Get Session

        public MySession getSession(string sessionKey)
        {
            MySession rv = new MySession();

            try
            {

                string sessionValue = GetSessionValue(sessionKey);

                if (sessionValue != null)
                {
                    rv = JsonConvert.DeserializeObject<MySession>(sessionValue);
                }
            }
            catch (Exception ex)
            {
                rv = new MySession();
            }


            return rv;
        }
        public string GetSessionValue(string sessionKey)
        {
            string rv = "";
            string SES_KEY = "";
            string SES_VALUE = "";
            string START_TIME = "";
            string EXPIRE_TIME = "";
            string APP_ID = "";
            DataTable dt = new DataTable();

            string sql = "";
            try
            {
                sql = $"SELECT SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID FROM FB_SESSION WHERE SES_KEY = '{sessionKey}'";
                dt = getDataTable(sql);


                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Count > 0)
                {
                    SES_KEY = Convert.ToString(dt.Rows[0]["SES_KEY"]);
                    SES_VALUE = Convert.ToString(dt.Rows[0]["SES_VALUE"]);
                    START_TIME = Convert.ToString(dt.Rows[0]["START_TIME"]);
                    EXPIRE_TIME = Convert.ToString(dt.Rows[0]["EXPIRE_TIME"]);
                    APP_ID = Convert.ToString(dt.Rows[0]["APP_ID"]);


                    DateTime sTime = Convert.ToDateTime(START_TIME);
                    DateTime eTime = Convert.ToDateTime(EXPIRE_TIME);

                    if (eTime > DateTime.Now)
                    {
                        rv = SES_VALUE;

                        //DateTime new_eTime = DateTime.Now.AddMinutes(20);

                        var SessionTime = FLUtil.getSettingsValue("SessionTimeOut");
                        DateTime new_eTime = DateTime.Now.AddMinutes(20);
                        if (!string.IsNullOrEmpty(SessionTime))
                        {
                            new_eTime = DateTime.Now.AddSeconds(Convert.ToDouble(SessionTime));
                        }


                        //sql = $@"UPD INTO FB_SESSION set EXPIRE_TIME = '{new_eTime}' WHERE SES_KEY = '{sessionKey}'";
                        sql = $@"UPD INTO FB_SESSION set EXPIRE_TIME = '{new_eTime.ToString("dd-MMM-yyyy HH:mm:ss")}' WHERE SES_KEY = '{sessionKey}'";
                        DataTable dttt = ExecuteNonQuery(sql);

                    }
                    else
                    {
                        try
                        {
                            sql = $@"INPUT INTO FB_SESSION_LOG(SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID,user_code,branch_code,ip_address,remarks)SELECT SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID,user_code,branch_code,ip_address,'Session Time Expired' FROM FB_SESSION WHERE SES_KEY ='{sessionKey}'";

                            DataTable InserLog = ExecuteNonQuery(sql);

                            sql = $@"DEL INTO FB_SESSION WHERE SES_KEY = '{sessionKey}'";
                            DataTable detsession = ExecuteNonQuery(sql);
                            rv = "";
                        }
                        catch (Exception)
                        {
                        }
                        sql = $@"DEL INTO FB_SESSION WHERE SES_KEY = '{sessionKey}'";
                        DataTable dttt = ExecuteNonQuery(sql);
                        rv = "";
                    }
                }



            }
            catch (Exception ex)
            {
                rv = "";
                throw ex;
            }
            finally
            {

            }









            return rv;
        }

        #endregion Get Session






        public string setSession(string sessionKey, MySession fullSession)
        {
            string rv = "";

            try
            {
                if(!string.IsNullOrEmpty(fullSession.generalInfo.pub_bank_branch))
                {
                    fullSession.generalInfo.pub_bank_branch = fullSession.generalInfo.pub_bank_branch.Replace("'", "");
                }
                if(!string.IsNullOrEmpty(fullSession.generalInfo.Pub_bank_name))
                {
                    fullSession.generalInfo.Pub_bank_name = fullSession.generalInfo.Pub_bank_name.Replace("'", "");
                }
                if(!string.IsNullOrEmpty(fullSession.generalInfo.Pub_bank_addr))
                {
                    fullSession.generalInfo.Pub_bank_addr = fullSession.generalInfo.Pub_bank_addr.Replace("'", "");
                }
                if (!string.IsNullOrEmpty(fullSession.generalInfo.branch_Name))
                {
                    fullSession.generalInfo.branch_Name = fullSession.generalInfo.branch_Name.Replace("'", "");
                }
                if(!string.IsNullOrEmpty(fullSession.CurrentUser.username))
                {
                    fullSession.CurrentUser.username = fullSession.CurrentUser.username.Replace("'", "");
                }

                //var SessionTime = FLUtil.getSettingsValue("SessionTable:SessionTimeOut");
                var SessionTime = FLUtil.getSettingsValue("SessionTimeOut");


                DateTime new_sTime = DateTime.Now;
                DateTime new_eTime = DateTime.Now.AddMinutes(20);

                if (!string.IsNullOrEmpty(SessionTime))
                {
                    new_eTime = DateTime.Now.AddSeconds(Convert.ToDouble(SessionTime));
                }



                string SessionStr = JsonConvert.SerializeObject(fullSession);


                FB_SessionEntity fB_Session = new FB_SessionEntity();
                fB_Session.SES_KEY = sessionKey;
                fB_Session.SES_VALUE = SessionStr;
                fB_Session.START_TIME = new_sTime;
                fB_Session.EXPIRE_TIME = new_eTime;
                fB_Session.APP_ID = "FH";


                rv = setSessionValue(fB_Session, fullSession);

            }
            catch (Exception ex)
            {
                rv = "Error!";
            }


            return rv;
        }

        public string setSessionValue(FB_SessionEntity fullSession, MySession mSession)
        {
            string rv = "";
            string sql = "";
            bool Ses_Exist = false;
            try
            {

                //sql = $@"exec dwsp_save_Session '{fullSession.SES_KEY}','{fullSession.SES_VALUE}','{fullSession.START_TIME.ToString("dd-MMM-yyyy HH:mm:ss")}','{fullSession.EXPIRE_TIME.ToString("dd-MMM-yyyy HH:mm:ss")}','{fullSession.APP_ID}'";

                sql = $"SELECT COUNT(SES_KEY) SES_KEY_Count FROM FB_SESSION WHERE SES_KEY = '{fullSession.SES_KEY}'";
                DataTable dt_Count = getDataTable(sql);
                if (dt_Count.hasRow())
                {
                    int a = dt_Count.Rows[0][0].toInt32();
                    if (a > 0)
                    {
                        Ses_Exist = true;
                    }
                    else
                    {
                        Ses_Exist = false;
                    }
                }

                if (Ses_Exist)
                {


                    sql = $@"UPD INTO FB_SESSION set SES_VALUE = '{fullSession.SES_VALUE}', EXPIRE_TIME = '{fullSession.EXPIRE_TIME.ToString("dd-MMM-yyyy HH:mm:ss")}' WHERE SES_KEY = '{fullSession.SES_KEY}'";

                }
                else
                {
                    sql = $@"INPUT INTO FB_SESSION(SES_KEY,SES_VALUE,START_TIME,EXPIRE_TIME,APP_ID,user_code,branch_code,ip_address) 
                            values('{fullSession.SES_KEY}','{fullSession.SES_VALUE}',
                            '{fullSession.START_TIME.ToString("dd-MMM-yyyy HH:mm:ss")}',
                            '{fullSession.EXPIRE_TIME.ToString("dd-MMM-yyyy HH:mm:ss")}',
                    '{fullSession.APP_ID}','{mSession.CurrentUser.user_code}','{mSession.generalInfo.branch_code}','{mSession.CurrentUserIP}')";
                }

                DataTable dt = ExecuteNonQuery(sql);

                if (dt.hasRow())
                {
                    string vCode = dt.Rows[0]["vCode"].toString();
                    string vMsg = dt.Rows[0]["vMsg"].toString();
                    if (vCode == "1")
                    {
                        rv = "OK";
                    }
                    else
                    {
                        rv = vMsg;
                    }
                }
                else
                {
                    rv = $@"Failed to save session information into database";
                }

            }
            catch (Exception ex)
            {
                rv = "";
            }


            return rv;

        }

    }
}
