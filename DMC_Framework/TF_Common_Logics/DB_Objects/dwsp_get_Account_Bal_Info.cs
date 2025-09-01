using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using TFEntity.DataService;
using FBUtility;

namespace TF_Common_Logics.DB_Objects
{
    public class dwsp_get_Account_Bal_Info
    {



        public DataTable getDataTable(List<sp_parameters> param_List)
        {
            DataTable rvDt = new DataTable();

            List<rvDt_dt> rvDt_List = new List<rvDt_dt>();
            string sql = "";

            try
            {

                sql = @"exec asdfasdfasd";
                //DataTable dt = new Get_Data().getDataTable_Ext(sql);



            }
            catch (Exception ex)
            {
                rvDt_List = new List<rvDt_dt>();
                rvDt_dt r = new rvDt_dt();
                r.vCode = "-1";
                r.vMsg = ex.Message;
                rvDt_List.Add(r);
                rvDt = rvDt_List.ToDataTable();
            }






            rvDt.TableName = "rvTable";
            return rvDt;
        }


        private class rvDt_dt
        {
            public string vCode { get; set; }
            public string vMsg { get; set; }

        }



    }
}
