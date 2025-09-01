using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;


namespace DMC_API.DataSource
{
    public class sp_Delete_FormParam
    {

        public DataTable Execute(Dictionary<string, object> param)
        {
            string FormID = param["@FormID"].toString().Trim();
            Int64 RID = param["@RID"].toInt64();
            string userCode = param["@userCode"].toString().Trim();
            DateTime tDate = param["@tDate"].toDateTime();
            int ActionType = param["@ActionType"].toInt32();



            DataTable dt = new DataTable();

            DataTable rvDt = new DataTable();


            int dbTrnOpen = 0;
            var db = DBCon.GetCon("ConStr");
            var dbTrn = DBCon.GetCon("ConStr");
            try
            {
               
                string sql = "";

                List<rv_Dt> rvList = new List<rv_Dt>();


                //string DelFormId = "";
                //int DelFieldIndex = 0;
                string updRID = "";
                sql = string.Format(
                    @"SELECT * FROM FormFields WHERE FormID = (SELECT FormID FROM FormFields WHERE RID = {0} ) 
                                                        AND FieldIndex > (SELECT FieldIndex FROM FormFields WHERE RID = {0} )", RID);

                dt = db.GetDataTable(sql);

                if (dt.hasRow())
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (updRID.isNullOrEmpty())
                        {
                            updRID = dr["RID"].toString();
                        }
                        else
                        {
                            updRID = string.Format(@"{0},{1}", updRID, dr["RID"].toString());
                        }
                    }
                }



                dbTrnOpen = 1;
                dbTrn.BeginTransaction();
                sql = string.Format(@"DEL INTO FormFields WHERE RID = {0}", RID);
                int a = dbTrn.ExecuteNonQueryReturnNoOfRow(sql);

                //sql = string.Format(
                //    @"UPD INTO FormFields SET FieldIndex = FieldIndex - 1 WHERE FormID = '{0}' AND RID > '{1}'",
                //    DelFormId, RID);

                if (!updRID.isNullOrEmpty())
                {
                    sql = string.Format(
                        @"UPD INTO FormFields SET FieldIndex = FieldIndex - 1 WHERE RID in ({0})", updRID);
                    a = dbTrn.ExecuteNonQueryReturnNoOfRow(sql);
                }

                rv_Dt rv = new rv_Dt();
                rv.vCode = "1";
                rv.vMsg = "Operation Successful";
                rvList.Add(rv);



                rvDt = rvList.ToDataTable();

                /*

                DELETE FormFields WHERE RID = @RID
                 * 
		UPDATE FormFields SET FieldIndex = FieldIndex - 1 WHERE FormID = @FormID AND RID > @RID

		SELECT '1' vCode, 'Operation Successful' vMsg


                */

            }
            catch (Exception ex)
            {
                if (dbTrnOpen > 0)
                {
                    dbTrn.RollBack();
                    dbTrnOpen = 0;
                }

                throw ex;

            }

            if (dbTrnOpen > 0)
            {
                dbTrn.CommitTransaction();
                dbTrnOpen = 0;
            }


            return rvDt;
        }


        private class rv_Dt
        {
            public string vCode { get; set; }
            public string vMsg { get; set; }


        }



    }
}
