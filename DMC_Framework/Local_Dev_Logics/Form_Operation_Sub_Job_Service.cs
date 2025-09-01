using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFDataService;
using TFEntity.DataService;
using TFEntity.DMC;
using TFEntity;

namespace Local_Dev_Logics
{
	public class Form_Operation_Sub_Job_Service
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
			FX_Data db = new FX_Data(fMaster.formSettings);

			DataTable dt = new DataTable();
			string vCode = "";
			string vMsg = "";

			try
			{

				int Max_OpId = 0;

				sql = $@"SELECT TOP 1 op_id FROM {fMaster.TblName} ORDER BY op_id DESC";
				dt = sql.getDataTable(GetDMC_DB());
				if (dt.hasRow())
				{
					Max_OpId = dt.Rows[0]["op_id"].toInt32();
					if (string.IsNullOrEmpty(Max_OpId.toString()))
					{
						Max_OpId = 1;
					}
					else
					{
						Max_OpId = Max_OpId + 1;
					}
				}

				fParameters.FirstOrDefault(x => x.RID == "17DMA_FRM10").FieldValue = Max_OpId.ToString();
				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				dt = sql.ExecuteNonQuery(GetDMC_DB());

				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

					if (vCode == "1")
					{
						rv = $@"1~{vMsg} with Op id '{Max_OpId}'";



						string fromId = fParameters.FirstOrDefault(x => x.RID == "17DMA_FRM11").FieldValue;
						string from_operation = fParameters.FirstOrDefault(x => x.RID == "17DMA_FRM13").FieldValue;
						string para_id = fromId + "-" + Max_OpId.toString();
						string para_details = "if value is Y then allowed to unAuthorized Otherwise Not Allowed";

						if (from_operation == "UNAUTH")
						{
							sql = $@"SELECT app_db_name FROM FormMstr WHERE FormID='{fromId}'";
							string app_db_name = sql.getValue();

							if (app_db_name.toUpper() == "SeegmaHMS".toUpper())
							{
								sql = $@"INPUT INTO FX_Common_parameter
                                (para_id,para_value,para_detail,para_group)
                                VALUES('{para_id}','Y','{para_details}','UNAUTH')";
								dt = sql.ExecuteNonQuery("SeegmaHMS");
								if (dt.hasRow())
								{
									vCode = dt.Rows[0]["vCode"].toString();
									vMsg = dt.Rows[0]["vMsg"].toString();
									if (vCode != "1")
									{
										rv = rv + "Failed to data insert common Parameter.";
									}
								}
							}
						}

					}
					else
					{
						rv = $@"0~{vMsg}";
						return rv;
					}
				}
				else
				{
					rv = $@"0~Save operation does not return anything";
					return rv;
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


				sql = $@"select * from {fMaster.TblName} where op_id = '{findText}'";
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

				sql = $@"DEL INTO {fMaster.TblName} where op_id = '{Ref_RID}'";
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
