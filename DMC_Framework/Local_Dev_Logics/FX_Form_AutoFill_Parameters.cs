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
using System.Collections;
using TFEntity.DataService;

namespace Local_Dev_Logics
{
	public class FX_Form_AutoFill_Parameters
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
				string RID = fParameters.FirstOrDefault(x => x.RID == "15DMA_FRM10").FieldValue;
				int Parameter_Index = fParameters.FirstOrDefault(x => x.RID == "15DMA_FRM11").FieldValue.toInt32();

				sql = $@"SELECT * FROM FormFields WHERE RID='{RID}'";
				string exRid = sql.getValue();
				if(exRid.isNullOrEmpty())
				{
					sql = $@"SELECT * FROM FX_FormFields WHERE RID='{RID}'";
					exRid = sql.getValue();
					if (exRid.isNullOrEmpty()) 
					{
						rv = $@"0~Invalid RID.";
						return rv;
					}
				}

				sql = $@"SELECT RID FROM FX_Form_AutoFill_Parameters WHERE RID ='{RID}' AND Parameter_Index ={Parameter_Index}";
				string chktRId = sql.getValue();
				if (!string.IsNullOrEmpty(chktRId))
				{
					rv = $@"0~Already data exist with rid and parameter index.";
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
					return "Invalid Update Key For This Form. !!";
				}



				string RID = findText_Array[0];
				int Parameter_Index = findText_Array[1].toInt32();

				sql = $@"SELECT RID FROM FX_Form_AutoFill_Parameters WHERE RID ='{RID}' AND Parameter_Index ={Parameter_Index}";
				string chkRid = sql.getValue();
				if (chkRid.isNullOrEmpty())
				{
					sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				}
				else
				{
					string whereClause = $@"RID = '{RID}' and Parameter_Index ='{Parameter_Index}'";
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
				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");

			}
			catch (Exception ex)
			{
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

				string rid = findText_Array[0];
				int Parameter_Index = findText_Array[1].toInt32();

				

				sql = $@"SELECT * FROM FX_Form_AutoFill_Parameters WHERE RID ='{rid}' AND Parameter_Index ='{Parameter_Index}'";
				dt = sql.getDataTable(GetDMC_DB());
				if (!dt.hasRow())
				{
					sql = $@"SELECT * FROM Form_AutoFill_Parameters WHERE RID ='{rid}' AND Parameter_Index ='{Parameter_Index}'";
					dt = sql.getDataTable(GetDMC_DB());
				}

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

				string rid = findText_Array[0];
				int Parameter_Index = findText_Array[1].toInt32();

				sql = $@"DEL INTO FX_Form_AutoFill_Parameters WHERE RID ='{rid}' AND Parameter_Index ='{Parameter_Index}'";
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

		public dynamic ValueChanged(FormFields p, List<FormFields> fList, FormMaster fMaster,
			List<FieldValues> ParamValuesList, string vCode, string vMsg, MySession mSession)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string sql = "";
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity(); 
			DataTable dt = new DataTable();

			



			rv.Fields = p;
			rv.Fields_List = fList;
			rv.paramValuesList = ParamValuesList;
			rv.fMaster = fMaster;
			rv.vCode = vCode;
			rv.vMsg = vMsg;

			return rv;

		}
	}
}
