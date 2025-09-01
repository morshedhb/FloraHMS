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

namespace Local_Dev_Logics
{
	public class FX_Form_Operation_Service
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
				string form_id = fParameters.FirstOrDefault(x => x.RID == "16DMA_FRM10").FieldValue;
				string FormOperation = fParameters.FirstOrDefault(x => x.RID == "16DMA_FRM11").FieldValue;

				sql = $@"SELECT FormID FROM FormMstr WHERE FormID ='{form_id}'";
				string chkFormId = sql.getValue();
				if(chkFormId.isNullOrEmpty())
				{
					sql = $@"SELECT FormID FROM FX_FormMstr WHERE FormID ='{form_id}'";
					chkFormId = sql.getValue();
					if (chkFormId.isNullOrEmpty())
					{
						rv = $@"0~Invalid Form Id.";
						return rv;
					}
				}

				sql = $@"SELECT FormID FROM FX_Form_Operation WHERE FormID ='{form_id}' AND FormOperation ='{FormOperation}'";
				string exFormid = sql.getValue();
				if (!string.IsNullOrEmpty(exFormid))
				{
					rv = $@"0~Already this operation exist for this form.";
					return rv;
				}

				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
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
				string[] findText_Array = Edit_RID.Split("$");
				if (findText_Array.Length < 2)
				{
					rv = $@"0~Invalid where Clause !!";
					return rv;
				}

				string Form_ID = findText_Array[0];
				string FormOperation = findText_Array[1];

				sql = $@"SELECT FormID FROM FX_Form_Operation WHERE FormID ='{Form_ID}' AND FormOperation ='{FormOperation}'";
				string chkFormId = sql.getValue();
				if (chkFormId.isNullOrEmpty())
				{
					sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				}
				else
				{
					string whereClause = $@"FormID = '{Form_ID}' AND FormOperation = '{FormOperation}'";
					sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, fMaster.TblName, whereClause);
					if (string.IsNullOrEmpty(sql))
					{
						rv = $@"0~nothing found for update";
						return rv;
					}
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

				string[] findText_Array = findText.Split("$");
				if (findText_Array.Length < 2)
				{
					rvList.Add("Invalid Search Key For This Form. !!");
					return rvList;
				}

				sql = $@"select * from FX_Form_Operation where FormID = '{findText_Array[0]}' AND FormOperation = '{findText_Array[1]}'";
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
				string[] findText_Array = Ref_RID.Split("$");
				if (findText_Array.Length < 2)
				{
					return rv = $@"0~Invalid Delete Key For This Form. !!";
				}

				sql = $@"DEL INTO FX_Form_Operation where FormID = '{findText_Array[0]}' AND FormOperation = '{findText_Array[1]}'";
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
