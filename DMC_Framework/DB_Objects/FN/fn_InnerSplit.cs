using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using FBUtility;

namespace DB_Objects.FN
{
    public class fn_InnerSplit
    {
        public DataTable GetDt(string RowData, string Delimeter1, string Delimeter2)
        {

            DataTable dt = new DataTable();

            List<rvDt> rvList = new List<rvDt>();
            rvDt rv = new rvDt();
            int ID = 1;
            try
            {
                //SELECT * FROM dbo.fn_InnerSplitString('00240052550133#50~00240052550526#20~00240052559001#30','~','#')

                string[] strArray1 = RowData.Split(Delimeter1.ToCharArray()[0]);//00240052550133#50

                for (int i = 1; i <= strArray1.Length; i++)
                {

                    string[] strArray2 = strArray1[i - 1].Split(Delimeter2.ToCharArray()[0]);//00240052550133     50

                    if (strArray2.Length > 1)
                    {
                        rv = new rvDt();
                        rv.ID = ID;
                        rv.Data = strArray2[0];
                        rv.Amount = strArray2[1].toDecimal(2);

                        rvList.Add(rv);

                        ID += 1;
                    }
                    if (strArray2.Length == 1)
                    {
                        rv = new rvDt();
                        rv.ID = ID;
                        rv.Data = strArray2[0];
                        //rv.Col2 = strArray2[1];

                        rvList.Add(rv);

                        ID += 1;

                    }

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
            public decimal Amount { get; set; }

        }

    }
}
