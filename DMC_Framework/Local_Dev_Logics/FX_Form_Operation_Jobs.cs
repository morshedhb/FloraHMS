using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFEntity.DMC;
using TFEntity;
using System.Security.Cryptography;

namespace Local_Dev_Logics
{
	public class FX_Form_Operation_Jobs
	{
		public string GetDMC_DB()
		{
			return FLUtil.getSettingsValue("DMC_DB");
		}

		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
			string rv = "";
			string returnMsg = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";

			try
			{

				sql = $@"SELECT (ISNULL(MAX(op_id),0) + 1) new_op_id FROM FX_Form_Operation_Jobs";
				string new_op_id = sql.getValue();

				fParameters.FirstOrDefault(x=>x.RID== "13DMA_FRM10").FieldValue = new_op_id;

				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				dt = sql.ExecuteNonQuery(GetDMC_DB());

				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg} New Opertion ID '{new_op_id}'";
					}
					else
					{
						rv = $@"0~{vMsg}";
					}
				}
				else
				{
					rv = $@"0~Save operation does not return anything";
				}

				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");
			}
			catch (Exception ex)
			{
				rv = ex.Message;
			}

			return rv;
		}

		public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
			string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
			string rv = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";

			try
			{
				string Form_id = fParameters.FirstOrDefault(x=>x.RID== "13DMA_FRM11").FieldValue;

				//sql = $@"SELECT FormID FROM FormMstr WHERE FormID = '{Form_id}'";
				//string chkFormId = sql.getValue();
				//if (chkFormId.isNullOrEmpty())
				//{
				//	rv = $@"0~Invalid Form ID.";
				//	return rv;
				//}


				sql = $@"SELECT op_id FROM FX_Form_Operation_Jobs WHERE op_id = '{Edit_RID}'";
				string op_id = sql.getValue();
				if(op_id.isNullOrEmpty())
				{
					rv = $@"0~Invalid Operation ID for Update Information.";
					return rv;
				}


				string whereClause = $@"op_id = '{Edit_RID}'";
				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, whereClause);
				if (string.IsNullOrEmpty(sql))
				{
					rv = $@"0~nothing found for update";
					return rv;
				}
				dt = sql.ExecuteNonQuery(GetDMC_DB());
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg}";
					}
					else
					{
						rv = $@"0~{vMsg}";
					}
				}
				else
				{
					rv = $@"0~nothing found for update";
				}
				//dbCon.CommitTransaction();
				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

			}
			catch (Exception ex)
			{
				//dbCon.RollBack();
				rv = ex.Message;
			}

			return rv;
		}

		public List<string> DoFind(string findText, FormMaster fMaster, List<FormFields> fParameters, MySession mSession, List<FieldValues> ParamValuesList)
		{
			List<string> rvList = new List<string>();
			rvList.Add("");

			try
			{
				string sql = "";
				DataTable dt = new DataTable();

				sql = $@"SELECT * FROM FX_Form_Operation_Jobs WHERE op_id ={findText}";
				dt = sql.getDataTable(GetDMC_DB());
				if (dt.hasRow())
				{
					foreach (DataColumn dc in dt.Columns)
					{
						string colName = dc.ColumnName;
						string fieldValue = dt.Rows[0][dc.ColumnName].toString();
						var a = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper());
						if (a != null)
						{
							a.FieldValue = fieldValue;
						}
					}

					rvList[0] = findText;
				}
				else
				{
					rvList.Add("No record found. !!");
				}



			}
			catch (Exception ex)
			{
				rvList.Add(ex.Message);
			}



			return rvList;
		}

		public string DoDelete(FormMaster fMaster, List<FormFields> fParameters, string Ref_RID, MySession mSession)
		{
			string rv = "";
			string sql = "";
			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";
			try
			{

				sql = $@"DEL INTO FX_Form_Operation_Jobs where op_id = '{Ref_RID}'";
				dt = sql.ExecuteNonQuery(GetDMC_DB());
				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg}";
					}
					else
					{
						rv = $@"0~{vMsg}";
					}
				}
				else
				{
					rv = $@"0~nothing found for Delete";
				}

			}
			catch (Exception ex)
			{
				rv = ex.Message;
			}

			return rv;
		}
	}
}
