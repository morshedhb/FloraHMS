using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
//using BR.Common.DataService;
using FBUtility;
using TFDataService;

namespace DB_Objects.SP
{
	public class dwsp_chk_usr_frm_permission
	{
		class errorDt
		{
			public string vCode { get; set; } = "";
			public string vMsg { get; set; } = "";
		}

		class menuDt
		{
			public string MenuID { get; set; }
			public string ParentID { get; set; }
			public string ModuleCode { get; set; }
			public string MenuName { get; set; }
			public int SortOrder { get; set; }
			public string ToolTip { get; set; }
			public string florabank_ID { get; set; }
			public string NavigateUrl { get; set; }
			public string MenuNameIslamic { get; set; }
			public string IslamicYN { get; set; }
			public string ToolTipIslamic { get; set; }
			public int Status { get; set; }
			public string FormID { get; set; }
			public string BLAZOR_URL { get; set; }

		}





		public DataTable GetDt(FX_Data db, int user_code, string formid)
		{
			DataTable rvDt = new DataTable();
			List<errorDt> errList = new List<errorDt>();


			try
			{
				DataTable dt = new DataTable();
				string isReportYN = "";
				string sql = "";
				string databaseType = "DatabaseType".getSettingsValue();
				string APPID = "APPID".getSettingsValue();

				string APP_DB = "APP_DB".getSettingsValue();
				string DMC_DB = "DMC_DB".getSettingsValue();
				if(DMC_DB.isNullOrEmpty())
				{
					DMC_DB = "SeegmaHMS";
				}

				if (APPID == "GB")
				{
					sql = $@"exec dwsp_chk_usr_frm_permission {user_code},'{formid}'";
					rvDt = db.getDt(sql);
					return rvDt;
				}

				if (databaseType == "SQL")
				{
					sql = $@"select reportYN {DMC_DB}.dbo.FormMstr WHERE FormID = '{formid}'";
				}
				else
				{
					sql = $@"select reportYN {DMC_DB}.FormMstr WHERE FormID = '{formid}'";
				}

				dt = db.getDt(sql);
				if (dt.hasRow())
				{
					isReportYN = dt.Rows[0]["reportYN"].toString();
				}
				else
				{
					isReportYN = "N";
				}

				if (user_code == null || user_code <= 0)
				{
					errorDt err = new errorDt();
					err.vCode = "0";
					err.vMsg = "Invalid Session User Code";
					errList.Add(err);
					return errList.ToDataTable();
				}


				if (isReportYN != "Y")
				{
					if (formid.isNullOrEmpty())
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Invalid Form ID";
						errList.Add(err);
						return errList.ToDataTable();
					}

					sql = $@"SELECT * FROM FX_Menu_Blazor WHERE FormID = '{formid}'";
					dt = db.getDt(sql);
					if (dt.hasRow())
					{
						//valid formid
					}
					else
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Invalid Form ID";
						errList.Add(err);
						return errList.ToDataTable();
					}

				}



				//sql = $@"exec dwsp_getMenuByUserId {user_code},'/Home.aspx',1";
				//dt = db.getDt(sql);

				dt = new dwsp_getMenuByUserId().GetDt(user_code, "/Home.aspx", 1);

				if (dt.hasRow())
				{
					List<menuDt> MenuList = dt.ToConvetList<menuDt>();

					if (MenuList.Any(r => r.FormID == formid))
					{
						//Valid
					}
					else
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Access Denied";
						errList.Add(err);
						return errList.ToDataTable();
					}
				}
				else
				{
					errorDt err = new errorDt();
					err.vCode = "0";
					err.vMsg = "Access Denied";
					errList.Add(err);
					return errList.ToDataTable();
				}




				errorDt success = new errorDt();
				success.vCode = "1";
				success.vMsg = "Access Permitted";
				errList.Add(success);
				rvDt = errList.ToDataTable();


				/*


				 */



			}
			catch (Exception ex)
			{
				errorDt success = new errorDt();
				success.vCode = "-1";
				success.vMsg = ex.Message;
				errList.Add(success);
				rvDt = errList.ToDataTable();
			}


			return rvDt;
		}


		public DataTable GetDt(int user_code, string formid)
		{
			FX_Data db = new FX_Data();
			DataTable rvDt = new DataTable();
			List<errorDt> errList = new List<errorDt>();

			string APP_DB = "APP_DB".getSettingsValue();
			string DMC_DB = "DMC_DB".getSettingsValue();
			if (DMC_DB.isNullOrEmpty())
			{
				DMC_DB = "SeegmaHMS";
			}


			try
			{
				DataTable dt = new DataTable();
				string isReportYN = "";
				string sql = "";
				string databaseType = "DatabaseType".getSettingsValue();
				string APPID = "APPID".getSettingsValue();

				if (APPID == "GB")
				{
					sql = $@"exec dwsp_chk_usr_frm_permission {user_code},'{formid}'";
					rvDt = db.getDt(sql);
					return rvDt;
				}


				if (databaseType == "SQL")
				{
					sql = $@"select reportYN from {DMC_DB}.dbo.FormMstr WHERE FormID = '{formid}'";
				}
				else
				{
					sql = $@"select reportYN from {DMC_DB}.FormMstr WHERE FormID = '{formid}'";
				}

				dt = db.getDt(sql);
				if (dt.hasRow())
				{
					isReportYN = dt.Rows[0]["reportYN"].toString();
				}
				else
				{
					isReportYN = "N";
				}

				if (user_code == null || user_code <= 0)
				{
					errorDt err = new errorDt();
					err.vCode = "0";
					err.vMsg = "Invalid Session User Code";
					errList.Add(err);
					return errList.ToDataTable();
				}


				if (isReportYN != "Y")
				{
					if (formid.isNullOrEmpty())
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Invalid Form ID";
						errList.Add(err);
						return errList.ToDataTable();
					}

					sql = $@"SELECT * FROM FX_Menu_Blazor WHERE FormID = '{formid}'";
					dt = db.getDt(sql);
					if (dt.hasRow())
					{
						//valid formid
					}
					else
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Invalid Form ID";
						errList.Add(err);
						return errList.ToDataTable();
					}


					dt = new dwsp_getMenuByUserId().GetDt(user_code, "/Home.aspx", 1);

					if (dt.hasRow())
					{
						List<menuDt> MenuList = dt.ToConvetList<menuDt>();

						if (MenuList.Any(r => r.FormID == formid))
						{
							//Valid
						}
						else
						{
							errorDt err = new errorDt();
							err.vCode = "0";
							err.vMsg = "Access Denied";
							errList.Add(err);
							return errList.ToDataTable();
						}
					}
					else
					{
						errorDt err = new errorDt();
						err.vCode = "0";
						err.vMsg = "Access Denied";
						errList.Add(err);
						return errList.ToDataTable();
					}



				}



				//sql = $@"exec dwsp_getMenuByUserId {user_code},'/Home.aspx',1";
				//dt = db.getDt(sql);





				errorDt success = new errorDt();
				success.vCode = "1";
				success.vMsg = "Access Permitted";
				errList.Add(success);
				rvDt = errList.ToDataTable();


				/*


				 */



			}
			catch (Exception ex)
			{
				errorDt success = new errorDt();
				success.vCode = "-1";
				success.vMsg = ex.Message;
				errList.Add(success);
				rvDt = errList.ToDataTable();
			}


			return rvDt;
		}





	}
}
