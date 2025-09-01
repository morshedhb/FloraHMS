using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FB_DB_Query;
using FBUtility;
using Microsoft.Extensions.Configuration;
using TF_Common_Logics;
using TFDataService;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;

namespace Local_Dev_Logics
{
	public class FX_FormMaster_Services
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
				string FormType = fParameters.FirstOrDefault(x => x.RID == "FRM136").FieldValue;
				if (FormType == "1")
				{
					string RID = "";
					string Form_ID = fParameters.FirstOrDefault(x => x.RID == "FRM12").FieldValue;

					sql = $@"SELECT RID FROM FormMstr WHERE FormID = '{Form_ID}'";
					RID = sql.getValue(GetDMC_DB());
					if(string.IsNullOrEmpty(RID))
					{
						rv = $@"0~Invalid Form ID. Form ID not Found.";
						return rv;
					}

					sql = $@"SELECT RID FROM FX_FormMstr WHERE FormID = '{Form_ID}'";
					RID = sql.getValue(GetDMC_DB());
					if (!string.IsNullOrEmpty(RID))
					{
						rv = $@"0~Information Already Exists. Please find and update existing information.";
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

				sql = $@"SELECT RID FROM FX_FormMstr WHERE FormID = '{Edit_RID}'";
				string RID = sql.getValue(GetDMC_DB());
				if(string.IsNullOrEmpty(RID))
				{
					rv = $@"0~Invalid Form ID";
					return rv;
				}

				string whereClause = $@"FormID = '{Edit_RID}'";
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
		public string DoValidate(string FormID, FormMaster fMaster, List<FormFields> fParameters, string Edit_RID, MySession mSession)
		{
			string rv = "";

			try
			{
				rv = "Success";
			}
			catch (Exception ex)
			{
				rv = ex.Message;
			}

			return rv;
		}
		public dynamic Form_OnLoad(FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> paramValuesList, string vCode, string vMsg, MySession mSession)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string sql = "";
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity(); 
			DataTable dt = new DataTable();

			FormFields p = new FormFields();
			// Do here form load event logics



			//rv.Fields = p;
			rv.Fields_List = fParameters;
			rv.paramValuesList = paramValuesList;
			rv.fMaster = fMaster;
			rv.vCode = vCode;
			rv.vMsg = vMsg;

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

			string APP_DB = "APP_DB".getSettingsValue();
			string DMC_DB = "DMC_DB".getSettingsValue();
			string LOG_DB = "LOG_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}


			if (p.RID.In("FRM10", "FRM12"))
			{
				string rid_formid_value = "";
				string FRID = p.FieldValue;
				string FormId = p.FieldValue;
				if (!FRID.isNullOrEmpty())
				{
					rid_formid_value = FRID;
				}
				if (!FormId.isNullOrEmpty())
				{
					rid_formid_value = FormId;
				}

				if (!string.IsNullOrEmpty(rid_formid_value))
				{
					if (mSession.appSettings.DatabaseType == "ORACLE")
					{
						sql = $@"SELECT * FROM {DMC_DB}.FormMstr WHERE FormID ='{FRID}' ";
					}
					else
					{
						sql = $@"SELECT * FROM {DMC_DB}.dbo.FormMstr WHERE FormID ='{FRID}' ";
					}

					dt = sql.getDataTable();
					if (dt.hasRow())
					{
						fList.FirstOrDefault(r => r.RID == "FRM10").FieldValue = dt.Rows[0]["RID"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM11").FieldValue = dt.Rows[0]["ClientID"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM12").FieldValue = dt.Rows[0]["FormID"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM13").FieldValue = dt.Rows[0]["DeveloperID"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM14").FieldValue = dt.Rows[0]["Module"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM15").FieldValue = dt.Rows[0]["FormName"].toString();
						if (mSession.appSettings.DatabaseType == "ORACLE")
						{
							fList.FirstOrDefault(r => r.RID == "FRM16").FieldValue = dt.Rows[0]["sysdate_"].toString();
						}
						else
						{
							fList.FirstOrDefault(r => r.RID == "FRM16").FieldValue = dt.Rows[0]["sysdate"].toString();
						}
							
						fList.FirstOrDefault(r => r.RID == "FRM17").FieldValue = dt.Rows[0]["Status"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM18").FieldValue = dt.Rows[0]["AppType"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM19").FieldValue = dt.Rows[0]["sortOrder"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM110").FieldValue = dt.Rows[0]["TblName"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM111").FieldValue = dt.Rows[0]["ChangeTableStructureYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM112").FieldValue = dt.Rows[0]["NumberOfColumns"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM113").FieldValue = dt.Rows[0]["Voucher_Tab_Show_YN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM114").FieldValue = dt.Rows[0]["Logic_Class"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM115").FieldValue = dt.Rows[0]["DLL_Path"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM116").FieldValue = dt.Rows[0]["Load_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM117").FieldValue = dt.Rows[0]["Validation_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM118").FieldValue = dt.Rows[0]["Save_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM119").FieldValue = dt.Rows[0]["Update_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM120").FieldValue = dt.Rows[0]["Del_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM121").FieldValue = dt.Rows[0]["Find_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM122").FieldValue = dt.Rows[0]["Lost_Focus_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM123").FieldValue = dt.Rows[0]["Command_Func_Name"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM124").FieldValue = dt.Rows[0]["Save_Btn_VisibleYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM125").FieldValue = dt.Rows[0]["Update_Btn_VisibleYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM126").FieldValue = dt.Rows[0]["Delete_Btn_VisibleYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM127").FieldValue = dt.Rows[0]["Voucher_Class"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM128").FieldValue = dt.Rows[0]["Voucher_DLL_Path"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM129").FieldValue = dt.Rows[0]["AuthorizeYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM130").FieldValue = dt.Rows[0]["lc_type_code"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM131").FieldValue = dt.Rows[0]["charge_voucher_opType"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM132").FieldValue = dt.Rows[0]["margin_voucher_opType"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM133").FieldValue = dt.Rows[0]["Copy_Btn_VisibleYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM134").FieldValue = dt.Rows[0]["reportYN"].toString();
						fList.FirstOrDefault(r => r.RID == "FRM135").FieldValue = mSession.CurrentUser.user_code.toString();

					}
				}
				else
				{
					vCode = "0";
					vMsg = "Please Input RID";
				}
			}

			if (p.RID.In("FRM136"))
			{
				if (p.FieldValue == "2")// value 2 = New form entry
				{
					fList.FirstOrDefault(r => r.RID == "FRM10").FieldValue = "";
					fList.FirstOrDefault(r => r.RID == "FRM11").FieldValue = "";
					fList.FirstOrDefault(r => r.RID == "FRM12").FieldValue = "";

					fList.FirstOrDefault(r => r.RID == "FRM10").enableYN = "N";
					fList.FirstOrDefault(r => r.RID == "FRM11").enableYN = "N";
					fList.FirstOrDefault(r => r.RID == "FRM12").enableYN = "N";
				}
				else // 1 = Existing Form Modification
				{
					fList.FirstOrDefault(r => r.RID == "FRM10").FieldValue = "";
					fList.FirstOrDefault(r => r.RID == "FRM11").FieldValue = "";
					fList.FirstOrDefault(r => r.RID == "FRM12").FieldValue = "";

					fList.FirstOrDefault(r => r.RID == "FRM10").enableYN = "Y";
					fList.FirstOrDefault(r => r.RID == "FRM11").enableYN = "Y";
					fList.FirstOrDefault(r => r.RID == "FRM12").enableYN = "Y";
				}
			}




			rv.Fields = p;
			rv.Fields_List = fList;
			rv.paramValuesList = ParamValuesList;
			rv.fMaster = fMaster;
			rv.vCode = vCode;
			rv.vMsg = vMsg;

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


				sql = $@"SELECT * FROM FX_FormMstr WHERE FormID = '{findText}'";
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

		protected DataTable geDataTable(string sql, SpExecute_Entity pObj)
		{
			string apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity(); 
			pObj.sp_name = sql; //pObj.formSettings = fMaster.formSettings;
			DataTable dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025
			return dt;
		}
	}
}
