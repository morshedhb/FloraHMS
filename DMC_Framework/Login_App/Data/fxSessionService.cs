using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Blazored.SessionStorage;
using FB_DB_Query;
using FBUtility;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using TFEntity;
using TFEntity.DataService;
using TFEntity.General;

namespace Login_App.Data
{
    public class fxSessionService
    {
        private IDistributedCache DistributedCache;
        private ISessionStorageService _sessionStorage;
        private NavigationManager NavManager;
        IHttpContextAccessor _httpContextAccessor;

        public fxSessionService(NavigationManager navigationManager, IDistributedCache distributedCache, ISessionStorageService sessionStorage, IHttpContextAccessor httpContextAccessor)
        {
            NavManager = navigationManager;
            DistributedCache = distributedCache;
            _sessionStorage = sessionStorage;
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetDistributedSession(string userCode, MySession sessionClass)
        {
            try
            {
                string sessionID = "";
                string sessionKey = "";

                string NewSessionOnRefresh = "NewSessionOnRefresh".getSettingsValue();

                string sql = $@"EXEC dwsp_remove_exist_session {userCode},'FH'";
                DataTable dt = getDataTable(sql);


                if (NewSessionOnRefresh == "Y")
                {
                    sessionID = _httpContextAccessor.HttpContext.Session.Id;
                    sessionKey = $@"{userCode}-{sessionID}";
                }
                else
                {
                    sessionID = sessionClass.tabId;
                    sessionKey = $@"{userCode}-{sessionID}";
                }



                string DatabaseType = "DatabaseType".getSettingsValue();
                string APPID = "APPID".getSettingsValue();
                sessionClass.appSettings.ApplicationType = APPID;

                #region previous code commented at 18-10-2022
                /*
                if (DatabaseType == "SQL")
                {
                    try
                    {
                        DistributedCache.SetString(sessionKey, JsonConvert.SerializeObject(sessionClass));
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                else
                {
                    //for Oracle

                    try
                    {
                        var res = new OracleSessionService().setSession(sessionKey, sessionClass);
                    }
                    catch (Exception)
                    {
                        throw;
                    }


                }

                */

                #endregion

                if (DatabaseType == "SQL")
                {
                    var res = new SqlSessionService().setSession(sessionKey, sessionClass);
                }
                else
                {
                    var res = new OracleSessionService().setSession(sessionKey, sessionClass);
                }

            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<MySession> GetSessionValueAsync()
        {
            MySession mSession = new MySession();
            try
            {
                string sessionID = "";
                string sessionKey = "";


                string NewSessionOnRefresh = "NewSessionOnRefresh".getSettingsValue();
                string DatabaseType = "DatabaseType".getSettingsValue();

                var userCodeStr = await _sessionStorage.GetItemAsync<string>("SesUserId");
                var userCode = Convert.ToInt32(userCodeStr);
                var cacheKey = userCode + "-SessionClass";

                if (NewSessionOnRefresh == "Y")
                {
                    sessionID = _httpContextAccessor.HttpContext.Session.Id;
                    sessionKey = $@"{userCode}-{sessionID}";
                }
                else
                {
                    var tabId = await _sessionStorage.GetItemAsync<string>("tid");

                    //tabId = await js.InvokeAsync<string>("getBrowserTabId");
                    sessionID = tabId;
                    sessionKey = $@"{userCode}-{sessionID}";
                }

                cacheKey = sessionKey;

                #region previous code commented at 18-10-2022
                /*
                if (DatabaseType == "SQL")
                {
                    //For SQL
                    var sesValue = DistributedCache.GetString(cacheKey);
                    if (sesValue == null)
                    {
                        mSession = new MySession();
                        mSession = null;
                        await DistributedCache.RemoveAsync(cacheKey);
                        return await Task.FromResult(mSession);
                    }
                    else
                    {
                        mSession = JsonConvert.DeserializeObject<MySession>(sesValue);
                    }
                }
                else
                {
                    //For Oracle 
                    mSession = new OracleSessionService().getSession(cacheKey);
                }

                */

                #endregion


                if (DatabaseType == "SQL")
                {
                    mSession = new SqlSessionService().getSession(cacheKey);
                }
                else
                {
                    mSession = new OracleSessionService().getSession(cacheKey);
                }

            }
            catch (Exception)
            {
                mSession = new MySession();
                throw;
            }

            return mSession;

        }



        public MySession GetSession()
        {
            MySession userSession = new MySession();

            try
            {
                var user_id = _sessionStorage.GetItemAsync<string>("SesUserId");
                var cacheKey = user_id + "-SessionClass";
                var sesValue = DistributedCache.GetString(cacheKey);
                if (sesValue == null)
                {
                    DistributedCache.Remove(cacheKey);
                    //NavManager.NavigateTo("/Login");  //GoTo Home Page or Login Page
                }
                userSession = JsonConvert.DeserializeObject<MySession>(sesValue);
            }
            catch (Exception ex)
            {
                userSession = new MySession();
            }

            return userSession;
        }





        public async Task<bool> IsLoggedIn()
        {
            bool rv = false;
            try
            {

                var a = await GetSessionValueAsync();
                if (a != null && a.CurrentUser.user_code > 0)
                {
                    rv = true;
                }

            }
            catch (Exception ex)
            {
                rv = false;
                throw ex;
            }

            return await Task.FromResult(rv);
        }


        public async Task ClearSession(MySession mSession)
        {
            try
            {
                //string sql = $@"EXEC dwsp_remove_desktop_logonYN {mSession.CurrentUser.user_code},'FH'";
                //DataTable dt = getDataTable(sql);

                _sessionStorage.ClearAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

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

    }//class end
}
