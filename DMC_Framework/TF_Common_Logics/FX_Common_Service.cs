using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using FBUtility;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using TFEntity;
using TFEntity.DataService;
using TFEntity.DMC;
using FB_DB_Query;

namespace TF_Common_Logics
{
	public class FX_Common_Service
	{
		private string GetAppSetttingsValueByKey(string KeyName)
		{
			var configurationBuilder = new ConfigurationBuilder();
			var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
			//var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
			if (path.isNullOrEmpty())
			{
				path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
			}
			configurationBuilder.AddJsonFile(path, false);
			var root = configurationBuilder.Build();
			string connectionString = root.GetSection(KeyName).Value;
			return connectionString;
		}

		public DataTable getDataTable_Ext(string sql, FormMaster fMaster)
		{
			DMC_All_Class rv = new DMC_All_Class();
			string apiUrl = "";
			SpExecute_Entity pObj = new SpExecute_Entity(); 
			DataTable dt = new DataTable();


			apiUrl = "TF_CommonApiUrl".getApiUrl();
			apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
			pObj = new SpExecute_Entity(); 
			pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
			dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025


			return dt;
		}



		public string getQuery_SP(string spName, FormMaster fMaster, List<FormFields> fParameters,
			string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession)
		{
			string rv = "";

			try
			{
				rv = getSPValues(fMaster, fParameters, spName, ChargeVoucherInfo, MarginVoucherInfo, CommonVoucherInfo, mSession, ""); //Its also working
																																	   //rv = string.Format(@"exec {0} {1}", spName, values);
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}


		private string getSPValues(FormMaster fMaster, List<FormFields> fParameters, string sp_Name, string ChargeVoucherInfo, string MarginVoucherInfo, string CommonVoucherInfo, MySession mSession, string Ext_Value_List)
		{
			fMaster.AddConsoleLog($@"Start preparing SP Values");
			string rv = "";
			string apiUrl = "";

			string ref_id = "";
			string ActionType = "";

			if (!Ext_Value_List.isNullOrEmpty())
			{
				string[] a_array = Ext_Value_List.Split("~");
				if (a_array.Length > 1)
				{
					ActionType = a_array[0].toString();
					ref_id = a_array[1].toString();
				}
			}


			string sql = string.Format(@"SELECT OBJECT_NAME,ARGUMENT_NAME,DATA_TYPE,POSITION,IN_OUT FROM USER_ARGUMENTS WHERE OBJECT_NAME = '{0}' ORDER BY POSITION ", sp_Name.toUpper());
			fMaster.AddConsoleLog($@"Executing Query as ");
			fMaster.AddConsoleLog(sql.DoEncrypt_Log());


			DataTable spInfoDT = getDataTable_Ext(sql, fMaster);

			fMaster.AddConsoleLog($@"Query executed without error. ");

			fMaster.AddConsoleLog($@"getting all fields 4 input ");

			//DataTable FormParameterDT = wsp_getFormParameters4Input(fMaster, mSession);
			DataTable FormParameterDT = fParameters.ToDataTable();



			List<FormFields> ffList = new List<FormFields>();
			ffList = FormParameterDT.ToConvetList<FormFields>();
			fMaster.AddConsoleLog($@"starting loop for setting default values and session values for allFields4inpu ");

			string allScreeningRefID = getRefIDs(fMaster, fParameters);

			#region previous wokring code commented at 08-09-2024 by zaman
			//foreach (FormFields p in ffList)
			//         {
			//             FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();

			//             if (a != null && !a.FieldValue.isNullOrEmpty())
			//             {
			//                 //bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");

			//                 if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
			//                 {
			//                     p.FieldDateValue = a.FieldDateValue.ToLocalTime();
			//                 }
			//                 else
			//                 {
			//                     if (a.FieldValue.isNullOrEmpty())
			//                     {
			//                         p.FieldValue = a.FieldValue;
			//                     }
			//                     else
			//                     {
			//                         p.FieldValue = a.FieldValue.Replace(",", "^");
			//                     }
			//                 }
			//             }

			//             else if (!p.SessionValueToken.toString().isNullOrEmpty())
			//             {
			//                 string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
			//                 if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
			//                 {
			//                     p.FieldDateValue = value.toDateTime().ToLocalTime();
			//                 }
			//                 else
			//                 {
			//                     p.FieldValue = value;
			//                 }
			//             }
			//             // Added by zaman at 26-01-2021
			//             else if (!p.DefaultValues.isNullOrEmpty())
			//             {
			//                 if (p.DefaultValues == "tSysDate")
			//                 {
			//                     if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
			//                     {
			//                         p.FieldDateValue = DateTime.Now;
			//                     }
			//                     else
			//                     {
			//                         p.FieldValue = DateTime.Now.toString();
			//                     }
			//                 }
			//                 else
			//                 {
			//                     p.FieldValue = p.DefaultValues;
			//                 }
			//             }
			//             else
			//             {
			//                 //FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();
			//                 if (a != null && !a.FieldValue.isNullOrEmpty())
			//                 {
			//                     //bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");
			//                 }

			//                 if (a != null)
			//                 {
			//                     if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
			//                     {
			//                         p.FieldDateValue = a.FieldDateValue.ToLocalTime();
			//                     }
			//                     else
			//                     {
			//                         if (a.FieldValue.isNullOrEmpty())
			//                         {
			//                             p.FieldValue = a.FieldValue;
			//                         }
			//                         else
			//                         {
			//                             p.FieldValue = a.FieldValue.Replace(",", "^");
			//                         }
			//                     }
			//                 }
			//             }

			//         }

			#endregion

			foreach (FormFields p in ffList)
			{
				FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();

				if (a != null && !a.FieldValue.isNullOrEmpty())
				{
					//bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");

					if (!p.SessionValueToken.toString().isNullOrEmpty())
					{
						if (a.VisibleYN == "N")
						{
							string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
							if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
							{
								p.FieldDateValue = value.toDateTime().ToLocalTime();
							}
							else
							{
								p.FieldValue = value;
							}
						}
						else
						{
							if (a.enableYN == "N")
							{
								string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
								if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
								{
									p.FieldDateValue = value.toDateTime().ToLocalTime();
								}
								else
								{
									p.FieldValue = value;
								}
							}
							else
							{
								if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
								{
									p.FieldDateValue = a.FieldDateValue.ToLocalTime();
								}
								else
								{
									if (a.FieldValue.isNullOrEmpty())
									{
										p.FieldValue = a.FieldValue;
									}
									else
									{
										p.FieldValue = a.FieldValue.Replace(",", "^");
									}
								}
							}

						}
					}
					else
					{
						if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
						{
							p.FieldDateValue = a.FieldDateValue.ToLocalTime();
						}
						else
						{
							if (a.FieldValue.isNullOrEmpty())
							{
								p.FieldValue = a.FieldValue;
							}
							else
							{
								p.FieldValue = a.FieldValue.Replace(",", "^");
							}
						}
					}

				}

				else if (!p.SessionValueToken.toString().isNullOrEmpty())
				{
					/* commented by zaman at 03-05-2023
                    string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
                    if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
                    {
                        p.FieldDateValue = value.toDateTime().ToLocalTime();
                    }
                    else
                    {
                        p.FieldValue = value;
                    }
                    */

					string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
					if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
					{
						if (p.FieldDateValue == null || p.FieldDateValue == DateTime.MinValue)
						{
							p.FieldDateValue = value.toDateTime().ToLocalTime();
						}
					}
					else
					{
						if (p.FieldValue.isNullOrEmpty())
						{
							p.FieldValue = value;
						}
					}




				}
				// Added by zaman at 26-01-2021
				else if (!p.DefaultValues.isNullOrEmpty())
				{
					if (!p.DefaultValues.isNullOrEmpty() && p.DefaultValues.toUpper() == "TSYSDATE")
					{
						if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
						{
							p.FieldDateValue = DateTime.Now;
						}
						else
						{
							p.FieldValue = DateTime.Now.toString();
						}
					}
					else
					{
						//p.FieldValue = p.DefaultValues;//Commented at 28-Sep-2024
						p.FieldValue = p.DefaultValues.toGetDefaultValue();
					}
				}
				else
				{
					//FormFields a = fParameters.Where(r => r.FieldIndex == p.FieldIndex).FirstOrDefault();
					if (a != null && !a.FieldValue.isNullOrEmpty())
					{
						//bid09112021>>a.FieldValue = a.FieldValue.Replace("'", "");
					}

					if (a != null)
					{
						if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
						{
							p.FieldDateValue = a.FieldDateValue.ToLocalTime();
						}
						else
						{
							if (a.FieldValue.isNullOrEmpty())
							{
								p.FieldValue = a.FieldValue;
							}
							else
							{
								p.FieldValue = a.FieldValue.Replace(",", "^");
							}
						}
					}
				}

			}

			if (spInfoDT.hasRow())
			{
				foreach (DataRow dr in spInfoDT.Rows)
				{
					string pValue = "";
					string pName = dr["ARGUMENT_NAME"].toString();
					string colName = pName.Replace("@", "");
					string In_Out = dr["IN_OUT"].toString();
					string positon = dr["POSITION"].toString();

					if (ActionType == "LOCAL_JOB_SP")
					{
						if (positon == "1")
						{
							pValue = ref_id;
						}
						else if (colName.toUpper() == "CHARGEVOUCHERINFO" || colName.toUpper() == "V_CHARGEVOUCHERINFO")
						{
							pValue = ChargeVoucherInfo;
						}
						else if (colName.toUpper() == "MARGINVOUCHERINFO" || colName.toUpper() == "V_MARGINVOUCHERINFO")
						{
							pValue = MarginVoucherInfo;
						}
						else if (colName.toUpper() == "VOUCHERDATA" || colName.toUpper() == "V_VOUCHERDATA")
						{
							//string tStr = $@"{CommonVoucherInfo}${fMaster.charge_voucher_opType}";
							pValue = CommonVoucherInfo;
						}
						else if (colName.toUpper() == "SCREENING_REF_IDS" || colName.toUpper() == "V_SCREENING_REF_IDS")
						{
							pValue = allScreeningRefID;
						}
						else if (colName.toUpper() == "AUTHORIZEKEY" || colName.toUpper() == "V_AUTHORIZEKEY")
						{
							pValue = $"'{ChargeVoucherInfo}'";
						}
						else//if sp parameter is not for voucher related
						{
							if (In_Out == "IN")
							{

								//FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();
								//FormFields p = ffList.Where(r =>
								//    r.ColName.toUpper() == colName.toUpper() ||
								//    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

								FormFields p = ffList.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();


								if (p != null)
								{
									if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
									{
										if (p.FieldDateValue == DateTime.MinValue)
										{
											pValue = "NULL";
										}
										else
										{
											pValue = string.Format(@"'{0}'", p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy"));
										}
									}
									else if (p.FieldDataType.toUpper()
										.In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
									{
										if (p.FieldValue.isNullOrEmpty())
										{
											pValue = "NULL";
										}
										else
										{
											if (p.Control_Type == "DD")
											{
												if (p.FieldValue.toString() == "-1")
												{
													pValue = $@"NULL";
												}
												else
												{
													pValue = string.Format(@"{0}", p.FieldValue.toString());
												}

											}
											else
											{
												pValue = string.Format(@"{0}", p.FieldValue.toString());
											}

										}
									}
									else
									{
										if (p.FieldValue.isNullOrEmpty())
										{
											pValue = "NULL";
										}
										else
										{
											if (p.Control_Type == "DD")
											{
												if (p.FieldValue.toString() == "-1")
												{
													pValue = $@"NULL";
												}
												else
												{
													pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
												}

											}
											else
											{
												pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
											}
										}
									}
								}
								else
								{
									pValue = "NULL";
								}
							}
							else
							{
								pValue = "NULL";
							}
						}
					}
					else
					{
						if (colName.toUpper() == "CHARGEVOUCHERINFO" || colName.toUpper() == "V_CHARGEVOUCHERINFO")
						{
							pValue = ChargeVoucherInfo;
						}
						else if (colName.toUpper() == "MARGINVOUCHERINFO" || colName.toUpper() == "V_MARGINVOUCHERINFO")
						{
							pValue = MarginVoucherInfo;
						}
						else if (colName.toUpper() == "VOUCHERDATA" || colName.toUpper() == "V_VOUCHERDATA")
						{
							//string tStr = $@"{CommonVoucherInfo}${fMaster.charge_voucher_opType}";
							pValue = CommonVoucherInfo;
						}
						else if (colName.toUpper() == "SCREENING_REF_IDS" || colName.toUpper() == "V_SCREENING_REF_IDS")
						{
							pValue = allScreeningRefID;
						}
						else if (colName.toUpper() == "AUTHORIZEKEY" || colName.toUpper() == "V_AUTHORIZEKEY")
						{
							pValue = $"'{ChargeVoucherInfo}'";
						}
						else//if sp parameter is not for voucher related
						{
							if (In_Out == "IN")
							{

								//FormFields p = fParameters.Where(r => r.ColName.toUpper() == colName.toUpper() || r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();
								//FormFields p = ffList.Where(r =>
								//    r.ColName.toUpper() == colName.toUpper() ||
								//    r.ColName.toUpper() == ("V_" + colName).toUpper()).FirstOrDefault();

								FormFields p = ffList.Where(r => r.ColName.toUpper() == colName.toUpper() || ("V_" + r.ColName.toUpper()) == colName.toUpper() || ("I_" + r.ColName.toUpper()) == colName.toUpper()).FirstOrDefault();


								if (p != null)
								{
									if (p.FieldDataType.toUpper().In("DATE", "DATETIME"))
									{
										if (p.FieldDateValue == DateTime.MinValue)
										{
											pValue = "NULL";
										}
										else
										{
											pValue = string.Format(@"'{0}'", p.FieldDateValue.ToLocalTime().ToString("dd-MMM-yyyy"));
										}
									}
									else if (p.FieldDataType.toUpper()
										.In("INT", "INTEGER", "DECIMAL", "NUMERIC", "FLOAT", "NUMBER"))
									{
										if (p.FieldValue.isNullOrEmpty())
										{
											pValue = "NULL";
										}
										else
										{
											if (p.Control_Type == "DD")
											{
												if (p.FieldValue.toString() == "-1")
												{
													pValue = $@"NULL";
												}
												else
												{
													pValue = string.Format(@"{0}", p.FieldValue.toString());
												}

											}
											else
											{
												pValue = string.Format(@"{0}", p.FieldValue.toString());
											}
										}
									}
									else
									{
										if (p.FieldValue.isNullOrEmpty())
										{
											pValue = "NULL";
										}
										else
										{
											if (p.Control_Type == "DD")
											{
												if (p.FieldValue.toString() == "-1")
												{
													pValue = $@"NULL";
												}
												else
												{
													pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
												}

											}
											else
											{
												pValue = string.Format(@"'{0}'", p.FieldValue.Replace(",", "^"));
											}

										}
									}
								}
								else
								{
									pValue = "NULL";
								}
							}
							else
							{
								pValue = "NULL";
							}
						}
					}

					if (pValue.isNullOrEmpty())
					{
						pValue = "NULL";
					}
					else
					{
						pValue = pValue.Replace(",", "^");
					}

					if (rv.isNullOrEmpty())
					{
						rv = pValue;
					}
					else
					{
						rv = string.Format(@"{0},{1}", rv, pValue);
					}
				}
			}

			return rv;
		}



		private string GetApiUrl()
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				//var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				string apiUrl = root.GetSection("dmcApiUrl").Value;

				rv = apiUrl;

			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}
		private dynamic Get<T>(string apiUrl)
		{
			try
			{
				using (var client = new HttpClient())
				{
					client.BaseAddress = new Uri(apiUrl);
					client.DefaultRequestHeaders.Accept.Clear();
					client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					var response = client.GetAsync(apiUrl);
					if (response.Result.IsSuccessStatusCode)
					{
						var data = response.Result.Content.ReadAsStringAsync();
						var result = JsonConvert.DeserializeObject<T>(data.Result);
						return result;
					}
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
			return null;
		}

		//public DataTable wsp_getFormParameters4Input(FormMaster fMaster, MySession mSession)
		//{
		//    DataTable dt = new DataTable();
		//    if (!fMaster.FormID.isNullOrEmpty())
		//    {
		//        string apiUrl = GetApiUrl();
		//        apiUrl = string.Format(@"{0}/{1}/{2}/{3}", apiUrl, "GetDataTable_wsp_getFormParameters4Input", fMaster.FormID, mSession.CurrentUser.user_code);
		//        dt = Get<DataTable>(apiUrl);

		//        List<FormFields> rvList = dt.ToConvetList<FormFields>();


		//        rvList = SettingSessionValue(rvList, mSession);

		//        rvList = defaultValueRemapping(rvList, fMaster);

		//        dt = rvList.ToDataTable();
		//    }
		//    return dt;
		//}

		//public List<FormFields> SettingSessionValue(List<FormFields> fParameters, MySession mSession)
		//{
		//    List<FormFields> rvList = new List<FormFields>();
		//    rvList = fParameters;

		//    #region Setting Session Value

		//    foreach (FormFields p in rvList)
		//    {
		//        if (p.Left_Right.isNullOrEmpty())
		//        {
		//            p.Left_Right = "L";
		//        }
		//        if (!p.SessionValueToken.toString().isNullOrEmpty())
		//        {
		//            string value = mSession.getSessionValueByToken(mSession, p.SessionValueToken);
		//            if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
		//            {
		//                p.FieldDateValue = value.toDateTime().ToLocalTime();
		//            }
		//            else
		//            {
		//                p.FieldValue = value;
		//            }
		//        }

		//        // Added by zaman at 26-01-2021
		//        else if (!p.DefaultValues.isNullOrEmpty())
		//        {
		//            if (p.DefaultValues == "tSysDate")
		//            {
		//                if (p.FieldDataType.ToUpper() == "DATE" || p.FieldDataType.ToUpper() == "DATETIME")
		//                {
		//                    p.FieldDateValue = DateTime.Now;
		//                }
		//                else
		//                {
		//                    p.FieldValue = DateTime.Now.toString();
		//                }
		//            }
		//            else
		//            {
		//                p.FieldValue = p.DefaultValues;
		//            }
		//        }


		//    }


		//    #endregion


		//    return rvList;
		//}

		//public List<FormFields> defaultValueRemapping(List<FormFields> fParameters, FormMaster fMaster)
		//{
		//    List<FormFields> rvList = fParameters;

		//    if (!fMaster.QueryString.isNullOrEmpty())
		//    {
		//        string Qsql = $@"exec dwsp_defaultValueRemapping '{fMaster.FormID}','{fMaster.QueryString}'";
		//        DataTable Qdt = Qsql.getDataTable();
		//        if (Qdt.hasRow())
		//        {
		//            foreach (DataRow dr in Qdt.Rows)
		//            {
		//                if (dr["RID"].toString() == "FMSTR_TYPE")
		//                {
		//                    fMaster.lc_type_code = dr["value"].toString();
		//                }
		//                foreach (FormFields f in rvList)
		//                {
		//                    if (f.RID == dr["RID"].toString())
		//                    {
		//                        f.FieldValue = dr["value"].toString();
		//                        f.enableYN = "N";
		//                    }
		//                }
		//            }
		//        }
		//    }

		//    return rvList;
		//}

		private string getRefIDs(FormMaster fMaster, List<FormFields> fParameters)
		{
			string rv = "";

			try
			{
				//SELECT * FROM dbo.fn_InnerSplitString('1~a#2~b','#','~')
				foreach (FormFields f in fParameters)
				{
					if (!f.screening.RefId.isNullOrEmpty() && f.screening.RefId > 0)
					{
						if (rv.isNullOrEmpty())
						{
							rv = $@"{f.RID}~{f.screening.RefId}";
						}
						else
						{
							rv = $@"{rv}#{f.RID}~{f.screening.RefId}";
						}
					}
				}
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}



	}//end class

}
