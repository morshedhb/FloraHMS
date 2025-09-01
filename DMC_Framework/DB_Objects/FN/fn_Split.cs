using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using FBUtility;

namespace DB_Objects.FN
{
    public class fn_Split
    {
        public DataTable GetDt(string RowData, string Delimeter)
        {

            DataTable dt = new DataTable();
            List<rvDt> rvList = new List<rvDt>();
            rvDt rv = new rvDt();


            try
            {
                string[] strArray = RowData.Split(Delimeter.ToCharArray()[0]);

                for (int i = 1; i <= strArray.Length; i++)
                {
                    rv = new rvDt();
                    rv.ID = i;
                    rv.Data = strArray[i - 1];

                    rvList.Add(rv);
                }


                if (rvList.Count > 0)
                {
                    dt = rvList.ToDataTable();
                }


            }
            catch (Exception ex)
            {
                //dt = new DataTable();
                rvList = new List<rvDt>();
            }

            return dt;
        }


        private class rvDt
        {
            public int ID { get; set; }
            public string Data { get; set; }

        }

    }
}
