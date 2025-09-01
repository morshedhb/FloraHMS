using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TF_Common_Logics;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
	public class FormLocalLanguage_Services
	{

		public string DoSave(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
				  string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Save Operation From Module");
			string rv = "";
			string returnMsg = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();

			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string vCode = "";
				string vMsg = "";
				string lang_id = fParameters.FirstOrDefault(x=>x.RID== "FRMLOLA0").FieldValue;

				sql = $@"SELECT lang_id FROM Form_Local_Lang WHERE lang_id ='{lang_id}'";
				string chkLangId = sql.getValue(DMC_DB);
				if(!string.IsNullOrEmpty(chkLangId))
				{
					rv = $@"0~ Language ID already Exists.";
					return rv;
				}



				sql = new DynamicQueryManager().getInlineInsertSQL(fMaster, fParameters, mSession, fMaster.TblName);
				dt = sql.ExecuteNonQuery(DMC_DB);

				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

				}
				else
				{
					vCode = "0";
					vMsg = "Local Language Save Operation does not returning anything ! Operation Rollback.";
				}

				if (vCode == "1")
				{
					returnMsg = $@"{vMsg}";
				}
				else
				{
					rv = vMsg;
					return rv;
				}

				rv = $@"1~ {returnMsg}";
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
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string sql = "";
				DataTable dt = new DataTable();


				sql = $@"SELECT * FROM Form_Local_Lang WHERE lang_id= '{findText}'";
				dt = sql.getDataTable(DMC_DB);

				if (dt.hasRow())
				{
					foreach (DataColumn dc in dt.Columns)
					{
						string colName = dc.ColumnName;
						string fieldValue = dt.Rows[0][dc.ColumnName].toString();
						var a = fParameters.FirstOrDefault(r => r.ColName.toUpper() == dc.ColumnName.toUpper());
						if (a != null)
						{
							if (a.FieldDataType.In("DATETIME", "DATE"))
							{
								a.FieldDateValue = fieldValue.toDateTime();
							}
							else
							{
								a.FieldValue = fieldValue;
							}

						}
						else
						{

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

		public string DoUpdate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID,
		   string ChargeVoucherInfo, string MarginVoucherInfo, List<FieldValues> ParamValuesList, string CommonVoucherInfo, MySession mSession)
		{
			fMaster.AddConsoleLog($@"Starting Execute Update Operation From Module");
			string rv = "";
			string returnMsg = "";

			string sql = "";
			FX_Common_Service fxCom = new FX_Common_Service();

			DataTable dt = new DataTable();



			try
			{
				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				string LOG_DB = "LOG_DB".getSettingsValue();
				if (DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				string vCode = "";
				string vMsg = "";


				string wherecluse = $@"lang_id = '{Edit_RID}'";
				sql = new DynamicQueryManager().getInlineUpdateSQL(fMaster, fParameters, mSession, "Form_Local_Lang", wherecluse);

				if (string.IsNullOrEmpty(sql))
				{
					rv = $@"0~nothing found for update";
					return rv;
				}

				dt = sql.ExecuteNonQuery(DMC_DB);

				if (dt.hasRow())
				{
					vCode = dt.Rows[0]["vCode"].toString();
					vMsg = dt.Rows[0]["vMsg"].toString();

				}
				else
				{
					vCode = "0";
					vMsg = "Local Language Update Operation does not returning anything ! Operation Rollback.";
				}

				if (vCode == "1")
				{

					returnMsg = $@"{vMsg}";
				}
				else
				{
					rv = vMsg;
					return rv;
				}

				rv = $@"1~ {returnMsg}";
				fMaster.AddConsoleLog($@"Successfully Execute Save Operation From Module");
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
