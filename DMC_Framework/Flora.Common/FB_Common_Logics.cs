using FB_DB_Query;
using FBUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFEntity;
using TFEntity.AppSettings;
using TFEntity.DMC;

namespace Flora.Common
{
    public class FB_Common_Logics
    {
		public DataTable SaveAlertTemplate(string ref_no, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		{
			DataTable dt = new DataTable();
			string sql = "";
			string ParaValue = "N";
			try
			{


				sql = $@"SELECT para_value from fx_common_parameter WHERE para_id = '{fMaster.FormID}_ALERT_CUSTOMER_RID' AND status = 1";
				string customer_field_rid = sql.getValue("DMC_DB".getSettingsValue());

				string app_id = "APPID".getSettingsValue();
				string customer = "";
				var a = fParameters.FirstOrDefault(r => r.RID == customer_field_rid);
				if (a != null)
				{
					customer = a.FieldValue;
				}







				//sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id  ='TrnAlertMessageSentYN'";
				sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id  ='{fMaster.FormID}_ALERT_YN'";
				ParaValue = sql.getValue();
				if (ParaValue.isNullOrEmpty())
				{
					ParaValue = "N";
				}


				if (ParaValue == "N")
				{
					dt = getRvDT("1", "Sucess");
					return dt;
				}

				string alert_sms_body = fMaster.getAlertBody_SMS(fParameters, fMaster.mSession);
				string alert_email_body = fMaster.getAlertBody_EMAIL(fParameters, fMaster.mSession);
				if (!string.IsNullOrEmpty(alert_sms_body))
				{
					alert_sms_body = alert_sms_body.Replace(",", "^");
				}

				if (!string.IsNullOrEmpty(alert_email_body))
				{
					alert_email_body = alert_email_body.Replace(",", "^");
				}

				if (!string.IsNullOrEmpty(alert_sms_body) || !string.IsNullOrEmpty(alert_email_body))
				{
					sql = $@"EXEC dwsp_save_alert_template '{ref_no}','{fMaster.Module}','{fMaster.lc_type_code}','{alert_sms_body}','{alert_email_body}'";
					dt = sql.getDataTable();
				}
			}
			catch (Exception ex)
			{
				dt = getRvDT("0", ex.Message);
				QueryExecution.InsertError2DB(sql, ex.Message, "Alert Service  Method SaveAlertTemplate");
			}


			return dt;
		}


		public DataTable SaveTransactionAlert(Alert_Save_Entity alert, FormMaster fMaster, List<FormFields> fParameters, List<FieldValues> ParamValuesList)
		{
			DataTable trnDT = new DataTable();
			try
			{
				DateTime tdate = fMaster.mSession.ServerDate;
				string tdate_string = tdate.ToString("dd-MMM-yyyy");


				string sql = "";
				string paraValue = "";
				string phone_no = "";
				string email_id = "";
				string sms_body = "";
				string email_body = "";


				sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id  ='TrnAlertMessageSentYN'";
				paraValue = sql.getValue();
				if (paraValue == "N")
				{
					trnDT = getRvDT("1", "Sucess");
					return trnDT;
				}


				sql = $@"select * from fx_all_module_other_info where ref_no = '{alert.ref_no}' and module = '{fMaster.Module}' and atype_code = '{alert.atype_code}'";
				trnDT = sql.getDataTable("SeegmaHMS");
				if (trnDT.hasRow())
				{
					sms_body = trnDT.Rows[0]["alert_sms_body"].toString();
					email_body = trnDT.Rows[0]["alert_email_body"].toString();
				}

				if (!string.IsNullOrEmpty(sms_body))
				{
					sms_body = sms_body.Replace(",", "^");
				}

				if (!string.IsNullOrEmpty(email_body))
				{
					email_body = email_body.Replace(",", "^");
				}

				sql = $@"SELECT para_value FROM FX_Common_parameter WHERE para_id ='{alert.para_id}'";
				trnDT = sql.getDataTable();
				if (trnDT.hasRow())
				{
					paraValue = trnDT.Rows[0]["para_value"].toString();
				}




				sql = $@"SELECT pre_mobilno,Busi_Email FROM gl_sub_head_mstr WHERE customer ='{alert.customer}'";
				trnDT = sql.getDataTable();
				if (trnDT.hasRow())
				{
					phone_no = trnDT.Rows[0]["pre_mobilno"].toString();
					email_id = trnDT.Rows[0]["Busi_Email"].toString();
				}


				sql = "";
				if (paraValue == "SMS")
				{
					if (!string.IsNullOrEmpty(sms_body))
					{
						email_body = "";
						email_id = "";
						sql = $@"EXEC wsp_Transaction_Alert '{alert.ref_no}','{tdate_string}','{alert.group_code}','{sms_body}','{email_body}','{phone_no}','{email_id}','{paraValue}'";
					}
				}
				else if (paraValue == "EMAIL")
				{
					if (!string.IsNullOrEmpty(email_body))
					{
						sms_body = "";
						phone_no = "";
						sql = $@"EXEC wsp_Transaction_Alert '{alert.ref_no}','{tdate_string}','{alert.group_code}','{sms_body}','{email_body}','{phone_no}','{email_id}','{paraValue}'";
					}
				}
				else if (paraValue == "BOTH")
				{
					if (!string.IsNullOrEmpty(sms_body) || !string.IsNullOrEmpty(email_body))
					{
						sql = $@"EXEC wsp_Transaction_Alert '{alert.ref_no}','{tdate_string}','{alert.group_code}','{sms_body}','{email_body}','{phone_no}','{email_id}','{paraValue}'";
					}
				}
				else if (paraValue == "NONE")
				{
					sql = $@"EXEC wsp_Transaction_Alert '{alert.ref_no}','{tdate_string}','{alert.group_code}','{sms_body}','{email_body}','{phone_no}','{email_id}','{paraValue}'";
				}

				if (!string.IsNullOrEmpty(sql))
				{
					trnDT = sql.getDataTable();
				}
				else
				{
					trnDT = getRvDT("0", "ParaValue Not Setup");
				}

			}
			catch (Exception ex)
			{
				trnDT = getRvDT("0", ex.Message);
				QueryExecution.InsertError2DB("", ex.Message, "Alert Service Method SaveTransactionAlert");
			}
			return trnDT;

		}



		public DataTable SendAlert(string AuthorizeKey, FormMaster fMaster, List<FormFields> fParameters)
		{
			DataTable rvDt = new DataTable();
			string sql = "";

			try
			{
				if (fMaster.mSession.appSettings.DatabaseType == "ORACLE")
				{
					sql = $@"SELECT * FROM wv_fb_alert_log WHERE ref_no = '{AuthorizeKey}' ORDER BY tsysdate DESC fetch first row only";
				}
				else
				{
					sql = $@"SELECT TOP 1 * FROM wv_fb_alert_log WHERE ref_no = '{AuthorizeKey}' ORDER BY tsysdate DESC";
				}

				DataTable dt = sql.getDataTable("DMC_DB".getSettingsValue());


				sql = $@"exec dwsp_save_alert";

				//if(dt.hasRow())
				//{
				//	Alert_Save_Entity alert = new Alert_Save_Entity();
				//	alert.para_id = $@"{fMaster.FormID}_ALERT_TYPE";
				//	alert.ref_no = AuthorizeKey;
				//	alert.group_code = $@"{fMaster.FormID}_ALERT_AUTH_GROUP_CODE"; //"00011";
				//	alert.customer = $@"{fMaster.FormID}_ALERT_CUSTOMER_RID"; //customer;
				//	alert.atype_code = atype_code;
				//}

			}
			catch (Exception ex)
			{

			}

			return rvDt;
		}




		public DataTable getRvDT(string vCode, string vMsg)
		{
			DataTable dt = new DataTable();
			dt.Columns.Add("vCode");
			dt.Columns.Add("vMsg");

			DataRow dr = dt.NewRow();
			dr[0] = vCode;
			dr[1] = vMsg;
			dt.Rows.Add(dr);

			return dt;
		}

	}
}
