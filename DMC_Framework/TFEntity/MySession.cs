using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TFEntity.AppSettings;
using TFEntity.General;
using TFEntity.popup;
using TFEntity.PAD;
using TFEntity.SessionEntity;
using TFEntity.SessionEntity.Voucher;
using TFEntity.Voucher;
using TFEntity.GB_Entities;
using TFEntity.DMC;
using TFEntity.FloraHealthEntity;

namespace TFEntity
{
	[Serializable]
	public class MySession
	{

		public MySession()
		{
			ClientID = "1";
			Property1 = "default value";
			//DatabaseType = "";
			alertToken = "";
			lMsg = "";
			generalInfo = new GeneralInfo();
			CurrentUser = new Users();
			otherBranch = "N";
			TempValue = "N";
			plc_type = "N";
			isSwiftCompliance = false;
			FormId = "";

			appSettings = new ApplicationSettings();
			gb_session = new Gb_Session_Entity();
			fh_session = new FH_Session_Entity();


		}


		// **** add your session properties here
		public string ClientID { get; set; }
		public string Property1 { get; set; }
		//public string DatabaseType { get; set; }
		public string alertToken { get; set; }
		public string lMsg { get; set; }

		public bool isSwiftCompliance { get; set; }


		public DateTime ServerDate { get; set; }
		public Users CurrentUser { get; set; }
		public GeneralInfo generalInfo { get; set; }
		public string otherBranch { get; set; }
		public string TempValue { get; set; }

		// For Amendment
		public string otherBranch_AMD { get; set; }
		public string plc_type { get; set; }

		//Amendment End


		public ApplicationSettings appSettings { get; set; }






		public string CurrentUserIP { get; set; } = "N/A";
		public string CurrentUserBrowserData { get; set; } = "";
		public string FormId { get; set; } = "";
		public string tabId { get; set; }
		public string session_id { get; set; } = Guid.NewGuid().ToString();
		public string SES_KEY { get; set; } = "";

		public Gb_Session_Entity gb_session { get; set; }



		#region for Flora Health Only

		public FH_Session_Entity fh_session { get; set; }

		#endregion



		public string getSessionValueByToken(MySession obj, string value)
		{
			string rv = "";
			if (value == "HOBR")
				rv = obj.generalInfo.hobr;
			if (value == "CENTERCODE")
				rv = obj.generalInfo.centre_code;
			if (value == "BRANCHCODE")
				//rv = obj.generalInfo.branch_code;
				rv = obj.CurrentUser.branch_code;
			if (value == "ADCODE")
				rv = obj.generalInfo.ad_code;
			if (value == "USERCODE")
				rv = obj.CurrentUser.user_code.ToString();
			if (value == "TDATE")
				rv = obj.ServerDate.ToString("dd-MMM-yyyy");
			if (value == "PUBCURRCODE")
				rv = obj.generalInfo.Pub_Curr_Code.Trim();
			if (value == "FLORAID")
				rv = Convert.ToString(obj.generalInfo.florabank_ID);
			if (value == "FORMID")
				rv = FormId;
			if (value == "TSYSDATE")
				rv = DateTime.Now.ToString("dd-MMM-yyyy");
			if (value == "USERLEVEL")
				rv = obj.CurrentUser.user_level.ToString();
			if (value == "USERIP")
				rv = obj.CurrentUserIP.ToString();
			if (value == "BROWSERDATA")
				rv = obj.CurrentUserBrowserData.ToString();


			return rv;
		}

		public bool isValidSession(MySession thisSession)
		{
			bool rv = false;
			try
			{
				if (thisSession != null && thisSession.CurrentUser != null && thisSession.CurrentUser.user_code > 0)
				{
					rv = true;
				}
				else
				{
					rv = false;
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}



	}
}
