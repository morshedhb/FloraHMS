using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
//using BR.Common.DataService;
using FBUtility;
using TFDataService;
using TFEntity;
using Microsoft.Extensions.Configuration;
using System.IO;
using TFEntity.DMC;
using TFEntity.DataService;
using FB_DB_Query;

namespace DB_Objects.SP
{
    public class dwsp_getMenuByUserId
    {
        List<MenuEntity> GetChildren(List<MenuEntity> foos, string menuId)
        {
            return foos
                .Where(x => x.ParentId == menuId)
                .Union(foos.Where(x => x.ParentId == menuId)
                    .SelectMany(y => GetChildren(foos, y.MenuID))
                ).ToList();
        }
        public string GetAppSetttingsValueByKey(string KeyName)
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
        private DataTable getDataTable_Ext(string sql)
        {
            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; //pObj.formSettings = fMaster.formSettings;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


            return dt;
        }
        private string getDBValue_Ext(string sql)
        {
            string rv_str = "";

            DMC_All_Class rv = new DMC_All_Class();
            string apiUrl = "";
            SpExecute_Entity pObj = new SpExecute_Entity(); 
            DataTable dt = new DataTable();


            apiUrl = "TF_CommonApiUrl".getApiUrl();
            apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
            pObj = new SpExecute_Entity(); 
            pObj.sp_name = sql; //pObj.formSettings = fMaster.formSettings;
            dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

            if (dt.hasRow())
            {
                rv_str = dt.Rows[0][0].toString();
            }
            else
            {
                rv_str = "";
            }

            return rv_str;
        }


        public List<MenuEntity> getMenusByUser(int UserCode, string Url, int ActionType)
        {
            List<MenuEntity> rvList = new List<MenuEntity>();

            string sql = "";
            DataTable dt = new DataTable();







            string isBrDayEnd = "";

            sql = $@"SELECT lockYN_web FROM user_login WHERE user_code = {UserCode}";
            isBrDayEnd = getDBValue_Ext(sql);


            List<MenuEntity> allMenuList = new List<MenuEntity>();

            sql = $@"SELECT * FROM FX_Menu_Blazor WHERE Status = 1 AND BLAZOR_URL <> 'N'";
            dt = sql.getDataTable();
            if (dt.hasRow())
            {
                allMenuList = dt.ToConvetList<MenuEntity>();
            }

            List<MenuEntity> reportMenuList = GetChildren(allMenuList, "RPTMNU").ToList();


            List<MenuEntity> rv_317 = new List<MenuEntity>();



            if (isBrDayEnd == "N")
            {
                sql = $@"SELECT DISTINCT m.MenuID ,m.ParentID ,m.ModuleCode ,m.MenuName ,m.SortOrder ,m.ToolTip ,m.florabank_ID ,m.NavigateUrl ,m.MenuNameIslamic ,
			m.IslamicYN ,m.ToolTipIslamic ,m.Status,m.FormID,m.BLAZOR_URL
			   FROM FX_Menu_Blazor m,Role_Permission_blazor p,User_Role_Map urm
												where m.MenuID = p.ObjID AND p.RoleId = urm.RoleId
												AND urm.UserCode = {UserCode}
												and m.Status = 1";
                dt = new DataTable();
                dt = sql.getDataTable();
                if (dt.hasRow())
                {
                    rv_317 = dt.ToConvetList<MenuEntity>();
                }
            }
            else
            {
                rv_317 = new List<MenuEntity>(reportMenuList);
            }


            if (Url != "/Home.aspx")
            {

            }



            rvList = rv_317.Where(r => r.BLAZOR_URL != "N").ToList();
            rvList.AddRange(reportMenuList.Where(r => r.BLAZOR_URL != "N").ToList());


            List<MenuEntity> SortedList = rvList.OrderBy(o => o.SortOrder).ToList();
            rvList = new List<MenuEntity>(SortedList);

            return rvList;
        }

        public DataTable GetDt(int UserCode, string Url, int ActionType)
        {
            DataTable rvDt = new DataTable();

            List<MenuEntity> rvList = getMenusByUser(UserCode, Url, ActionType);
            if(rvList != null && rvList.Count > 0)
            {
                rvDt = rvList.ToDataTable();
            }
            else
            {
                rvDt = new DataTable();
            }
            return rvDt;
        }










    }


}
