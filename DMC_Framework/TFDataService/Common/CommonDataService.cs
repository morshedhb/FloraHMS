using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
//using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BR.Common.DataService;
using FBUtility;
using TFEntity;
using TFEntity.Common;
using TFEntity.DataService;
using TFEntity.DMC;

namespace TFDataService.Common
{
	public class CommonDataService
	{
		public FormSettings formSettings { get; set; } = new FormSettings();


		public CommonDataService()
		{
		}
		public CommonDataService(FormSettings _formSettings)
		{
			formSettings = _formSettings;
		}


		public string getSessionConString(string AppName)
		{
			string rv = "";
			if (AppName == "GB")
			{
				rv = DBCon.GetConString("ConStr", "FLORABANK_ONLINE");
			}
			else if (AppName == "HUB")
			{
				rv = DBCon.GetConString("ConStr", "SeegmaHMS");
			}
			else if (AppName == "FH")
			{
				rv = DBCon.GetConString("ConStr", "db_HMS");
			}
			else
			{
				rv = DBCon.GetConString("ConStr");
			}
			return rv;
		}
		public DataTable GetDataTable(string sp_Name, Dictionary<string, object> param, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			sp_Name = sp_Name.Trim();
			string spName = sp_Name.ToUpper();
			DataTable dt = new DataTable();
			//string isOutParaYN = "";

			Dictionary<string, object> pObjects = new Dictionary<string, object>();
			pObjects = param;


			//var db = new DbAgent();
			var db = DBCon.GetCon("ConStr", app_db_name,formSettings);


			try
			{
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "DMCController")//check the class name
				{
					db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}

				// commented at 30-11-2023
				/*
                string sql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                DataTable tDt = db.GetDataTable(sql);
                if (tDt != null && tDt.Rows.Count > 0)
                {
                    dt = new DynamicMethodExecute().executeDataTable(sp_Name, "Execute", param);
                    return dt;
                }
                */


				// Added at 30-11-2023
				if (GlobalVariables.cSharp_SPName_List == null)
				{
					GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
					string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
					DataTable spDt = db.GetDataTable(spSQL);
					if (spDt.hasRow())
					{
						foreach (DataRow dr in spDt.Rows)
						{
							cSharp_SPName sp = new cSharp_SPName();
							sp.spName = dr["para_value"].toString();

							GlobalVariables.cSharp_SPName_List.Add(sp);
						}
					}
				}

				if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
				{
					dt = new DynamicMethodExecute().executeDataTable(sp_Name, "Execute", param);
					return dt;
				}



				if (cls.toString() == "ReportWebService")
				{
					db = DBCon.GetReportCon("ConStr");
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}

				Dictionary<string, object> dicForDataTable = new Dictionary<string, object>();

				List<SQLParam> ParamList = getSpParametersWithTableType(spName, param, app_db_name);

				if (DatabaseType == "ORACLE")
				{
					#region ORACLE
					if (ParamList != null && ParamList.Count > 0)
					{
						db.BeginTransaction();
						dt = db.GetDataTable(spName, ParamList);

						foreach (SQLParam outp in ParamList)
						{
							if (outp.Direction == ParameterDirection.InputOutput ||
								outp.Direction == ParameterDirection.Output)
							{
								if (outp.Name.StartsWith("@"))
								{

									string parameterName_out = outp.Name;
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;
									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);

								}
								else
								{
									string parameterName_Out = "@" + outp.Name.Substring(2);
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_Out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
											break;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;

									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
								}
							}
						}



						db.CommitTransaction();
					}

					else
					{
						db.BeginTransaction();
						//dt = db.GetDataTable(string.Format(@"exec {0}", spName));
						dt = db.GetDataTable(string.Format(@"{0}", spName));
						db.CommitTransaction();
					}




					if (dt.hasRow())
					{

					}
					else
					{
						if (ParamList.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
						{
							foreach (SQLParam p in ParamList)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dt.Columns.Add(p.Name.Replace("@", ""));
								}
							}

							DataRow dr = dt.NewRow();

							foreach (SQLParam p in ParamList)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dr[p.Name.Replace("@", "")] = p.Value;
								}
							}

							dt.Rows.Add(dr);
						}
					}


					#endregion
				}
				else
				{
					#region SQL
					if (ParamList != null && ParamList.Count > 0)
					{
						dt = db.GetDataTable(spName, ParamList);

						foreach (SQLParam outp in ParamList)
						{
							if (outp.Direction == ParameterDirection.InputOutput ||
								outp.Direction == ParameterDirection.Output)
							{
								if (outp.Name.StartsWith("@"))
								{

									string parameterName_out = outp.Name;
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;
								}
								else
								{
									string parameterName_Out = "@" + outp.Name.Substring(2);
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_Out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
											break;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;

									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
								}
							}
						}

					}

					else
					{
						//dt = db.GetDataTable(string.Format(@"exec {0}", spName));
						dt = db.GetDataTable(string.Format(@"{0}", spName));
					}



					if (dt.hasRow())
					{

					}
					else
					{
						if (ParamList.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
						{
							foreach (SQLParam p in ParamList)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dt.Columns.Add(p.Name.Replace("@", ""));
								}
							}

							DataRow dr = dt.NewRow();

							foreach (SQLParam p in ParamList)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dr[p.Name.Replace("@", "")] = p.Value;
								}
							}

							dt.Rows.Add(dr);
						}
					}




					#endregion SQL
				}

			}
			catch (Exception ex)
			{
				dt = new DataTable();

				if (DatabaseType == "ORACLE")
				{
					db.RollBack();
				}
				throw ex;
			}
			return dt;
		}

		public DataTable ReturnDataTableBySQL(string sql, string app_db_name)
		{
			DataTable dt = new DataTable();
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);


			try
			{
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "DMCController")//check the class name
				{
					db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}


				if (DatabaseType == "ORACLE")
				{
					if (sql.Split(" ")[0].toUpper() == "EXEC")
					{
						string spName = getSpName(sql);
						Dictionary<string, object> pDic = getParamForSPFromSQL_ORACLE(sql);

						//commented at 30-11-2023
						/*
                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                        DataTable tDt = db.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }

                        */

						// Added at 30-11-2023
						if (GlobalVariables.cSharp_SPName_List == null)
						{
							GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
							string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
							DataTable spDt = db.GetDataTable(spSQL);
							if (spDt.hasRow())
							{
								foreach (DataRow dr in spDt.Rows)
								{
									cSharp_SPName sp = new cSharp_SPName();
									sp.spName = dr["para_value"].toString();

									GlobalVariables.cSharp_SPName_List.Add(sp);
								}
							}
						}

						if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
						{
							dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
							return dt;
						}









						if (cls.toString() == "DMCController")//check the class name
						{
							db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
						}
						else if (cls.toString() == "TF_2ndConController")
						{
							db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
						}
						else
						{
							db = DBCon.GetCon("ConStr", app_db_name, formSettings);
						}









						List<SQLParam> param = getParamForInlineSP(spName, pDic, app_db_name);

						db.BeginTransaction();
						dt = db.GetDataTable(spName, param);
						db.CommitTransaction();

						if (dt.hasRow())
						{

						}
						else
						{
							foreach (SQLParam p in param)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dt.Columns.Add(p.Name);
								}
							}

							DataRow dr = dt.NewRow();

							foreach (SQLParam p in param)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dr[p.Name] = p.Value;
								}
							}

							dt.Rows.Add(dr);
						}



					}
					else
					{
						db.BeginTransaction();
						sql = sql.Replace("^", ",");
						dt = db.GetDataTable(sql);
						db.CommitTransaction();


					}
				}
				else
				{
					if (sql.Split(" ")[0].toUpper() == "EXEC")
					{
						string spName = getSpName(sql);
						Dictionary<string, object> pDic = getParamForSPFromSQL_SQL(sql);

						//commented at 30-11-2023
						/*
                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                        DataTable tDt = db.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }
                        */


						// Added at 30-11-2023
						if (GlobalVariables.cSharp_SPName_List == null)
						{
							GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
							string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
							DataTable spDt = db.GetDataTable(spSQL);
							if (spDt.hasRow())
							{
								foreach (DataRow dr in spDt.Rows)
								{
									cSharp_SPName sp = new cSharp_SPName();
									sp.spName = dr["para_value"].toString();

									GlobalVariables.cSharp_SPName_List.Add(sp);
								}
							}
						}

						if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
						{
							dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
							return dt;
						}




						if (cls.toString() == "DMCController")//check the class name
						{
							db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
						}
						else if (cls.toString() == "TF_2ndConController")
						{
							db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
						}
						else
						{
							db = DBCon.GetCon("ConStr", app_db_name, formSettings);
						}






						List<SQLParam> param = getParamForInlineSP(spName, pDic, app_db_name);

						//db.BeginTransaction();
						dt = db.GetDataTable(spName, param);
						//db.CommitTransaction();

						if (dt.hasRow())
						{

						}
						else
						{
							if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
							{
								foreach (SQLParam p in param)
								{
									if (p.Direction == ParameterDirection.InputOutput ||
										p.Direction == ParameterDirection.Output)
									{
										dt.Columns.Add(p.Name);
									}
								}

								DataRow dr = dt.NewRow();

								foreach (SQLParam p in param)
								{
									if (p.Direction == ParameterDirection.InputOutput ||
										p.Direction == ParameterDirection.Output)
									{
										dr[p.Name] = p.Value;
									}
								}

								dt.Rows.Add(dr);
							}
						}

					}
					else
					{
						sql = sql.Replace("^", ",");
						dt = db.GetDataTable(sql);
					}
				}


			}
			catch (Exception ex)
			{
				if (DatabaseType == "ORACLE")
				{
					db.RollBack();
				}

				throw ex;
			}
			return dt;
		}
		public DataTable ReturnDataTableBySQL_FromOutputVariable(string sql, string app_db_name)
		{
			DataTable dt = new DataTable();
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);


			try
			{
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "DMCController")//check the class name
				{
					db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}


				if (DatabaseType == "ORACLE")
				{
					if (sql.Split(" ")[0].toUpper() == "EXEC")
					{
						string spName = getSpName(sql);
						Dictionary<string, object> pDic = getParamForSPFromSQL_ORACLE(sql);


						//commented at 30-11-2023
						/*
                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                        DataTable tDt = db.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }
                        */


						// Added at 30-11-2023
						if (GlobalVariables.cSharp_SPName_List == null)
						{
							GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
							string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
							DataTable spDt = db.GetDataTable(spSQL);
							if (spDt.hasRow())
							{
								foreach (DataRow dr in spDt.Rows)
								{
									cSharp_SPName sp = new cSharp_SPName();
									sp.spName = dr["para_value"].toString();

									GlobalVariables.cSharp_SPName_List.Add(sp);
								}
							}
						}

						if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
						{
							dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
							return dt;
						}




						if (cls.toString() == "DMCController")//check the class name
						{
							db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
						}
						else if (cls.toString() == "TF_2ndConController")
						{
							db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
						}
						else
						{
							db = DBCon.GetCon("ConStr", app_db_name, formSettings);
						}









						List<SQLParam> param = getParamForInlineSP(spName, pDic, app_db_name);

						db.BeginTransaction();
						dt = db.GetDataTable_FromOutputVariable(spName, param);
						db.CommitTransaction();

						if (dt.hasRow())
						{

						}
						else
						{
							foreach (SQLParam p in param)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dt.Columns.Add(p.Name);
								}
							}

							DataRow dr = dt.NewRow();

							foreach (SQLParam p in param)
							{
								if (p.Direction == ParameterDirection.InputOutput ||
									p.Direction == ParameterDirection.Output)
								{
									dr[p.Name] = p.Value;
								}
							}

							dt.Rows.Add(dr);
						}



					}
				}
				else
				{
					if (sql.Split(" ")[0].toUpper() == "EXEC")
					{
						string spName = getSpName(sql);
						Dictionary<string, object> pDic = getParamForSPFromSQL_SQL(sql);

						//commented at 30-11-2023
						/*
                        string tsql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                        DataTable tDt = db.GetDataTable(tsql);
                        if (tDt != null && tDt.Rows.Count > 0)
                        {
                            dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
                            return dt;
                        }
                        */



						// Added at 30-11-2023
						if (GlobalVariables.cSharp_SPName_List == null)
						{
							GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
							string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
							DataTable spDt = db.GetDataTable(spSQL);
							if (spDt.hasRow())
							{
								foreach (DataRow dr in spDt.Rows)
								{
									cSharp_SPName sp = new cSharp_SPName();
									sp.spName = dr["para_value"].toString();

									GlobalVariables.cSharp_SPName_List.Add(sp);
								}
							}
						}

						if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
						{
							dt = new DynamicMethodExecute().executeDataTable(spName, "Execute", pDic);
							return dt;
						}




						if (cls.toString() == "DMCController")//check the class name
						{
							db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
						}
						else if (cls.toString() == "TF_2ndConController")
						{
							db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
						}
						else
						{
							db = DBCon.GetCon("ConStr", app_db_name, formSettings);
						}






						List<SQLParam> param = getParamForInlineSP(spName, pDic, app_db_name);

						//db.BeginTransaction();
						dt = db.GetDataTable_FromOutputVariable(spName, param);
						//db.CommitTransaction();

						if (dt.hasRow())
						{

						}
						else
						{
							if (param.Count(r => r.Direction == ParameterDirection.InputOutput || r.Direction == ParameterDirection.Output) > 0)
							{
								foreach (SQLParam p in param)
								{
									if (p.Direction == ParameterDirection.InputOutput ||
										p.Direction == ParameterDirection.Output)
									{
										dt.Columns.Add(p.Name);
									}
								}

								DataRow dr = dt.NewRow();

								foreach (SQLParam p in param)
								{
									if (p.Direction == ParameterDirection.InputOutput ||
										p.Direction == ParameterDirection.Output)
									{
										dr[p.Name] = p.Value;
									}
								}

								dt.Rows.Add(dr);
							}
						}

					}
				}


			}
			catch (Exception ex)
			{
				if (DatabaseType == "ORACLE")
				{
					db.RollBack();
				}

				throw ex;
			}
			return dt;
		}

		public string getSpName(string sql)
		{
			string[] p = sql.Split(",");

			string[] p1 = p[0].Split(" ");

			string s = p1[1].Trim();
			s = s.Replace("'", "");

			return s;
		}

		public Dictionary<string, object> getParamForSPFromSQL_ORACLE(string sql)
		{
			return getParamForSPFromSQL_SQL(sql);

			#region working but commented at 03-02-2022 for making same as SQL
			/*
            Dictionary<string, object> rv = new Dictionary<string, object>();
            string[] p = sql.Split(",");


            for (int i = 0; i < p.Length; i++)
            {
                if (i == 0)
                {
                    string[] p1 = p[i].Split(" ");


                    string firstValue = "";

                    for (int x = 0; x < p1.Length; x++)
                    {
                        if (x > 1)
                        {
                            firstValue = $@"{firstValue}{p1[x]}";
                        }
                    }


                    //string s = p1[p1.Length - 1].Trim();
                    string s = firstValue.Trim();
                    //bid09112021>>s = s.Replace("'", "''");
                    if (s.Length > 2)
                    {
                        if (s[0].toString() == "'")
                        {
                            s = s.Substring(1, s.Length - 2);
                        }
                    }
                    s = s.Replace("^", ",");
                    rv.Add((i + 1).toString(), s);
                    continue;
                }

                string str = p[i].Trim().Trim();
                //bid09112021>>str = str.Replace("'", "''");
                if (str.Length > 2)
                {
                    if (str[0].toString() == "'")
                    {
                        str = str.Substring(1, str.Length - 2);
                    }
                }
                str = str.Replace("^", ",");
                rv.Add((i + 1).toString(), str);
            }


            return rv;
            */
			#endregion
		}
		public Dictionary<string, object> getParamForSPFromSQL_SQL(string sql)
		{

			Dictionary<string, object> rv = new Dictionary<string, object>();
			string[] p = sql.Split(",");


			for (int i = 0; i < p.Length; i++)
			{
				if (i == 0)
				{
					string[] p1 = p[i].Split(" ");


					string firstValue = "";

					for (int x = 0; x < p1.Length; x++)
					{
						if (x > 1)
						{
							if (firstValue.isNullOrEmpty())
							{
								firstValue = $@"{firstValue}{p1[x]}";
							}
							else
							{
								firstValue = $@"{firstValue} {p1[x]}";
							}
						}
					}

					//bid13012022
					if (firstValue == "''")
					{
						firstValue = "";
					}


					//string s = p1[p1.Length - 1].Trim();
					string s = firstValue.Trim();
					//bid09112021>>s = s.Replace("'", "''");
					if (s.Length > 2)
					{
						if (s[0].toString() == "'")
						{
							s = s.Substring(1, s.Length - 2);
						}
					}
					s = s.Replace("^", ",");
					rv.Add((i + 1).toString(), s);
					continue;
				}

				string str = p[i].Trim().Trim();
				//bid09112021>>str = str.Replace("'", "''");
				if (str.Length > 2)
				{
					if (str[0].toString() == "'")
					{
						str = str.Substring(1, str.Length - 2);
					}
				}
				else if (str == "''")// BID 03-01-2022
				{
					str = "";
				}
				str = str.Replace("^", ",");
				rv.Add((i + 1).toString(), str);
			}


			return rv;
		}

		public List<SQLParam> getParamForInlineSP(string spName, Dictionary<string, object> parems, string app_db_name)//for passing table type value in sp
		{
			spName = spName.Trim();
			List<SQLParam> ParamList = new List<SQLParam>();
			DataTable dt = new DataTable();

			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			#region oracle

			if (DatabaseType == "ORACLE")
			{
				dt = ReturnDataTableBySQL(
					string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
						spName), app_db_name);

				if (dt == null || dt.Rows.Count <= 0)
				{
					dt = ReturnDataTableBySQL(
						string.Format(
							@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
							spName.toUpper()), app_db_name);
				}



				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["ARGUMENT_NAME"].toString();
						string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["PLS_TYPE"].toString();
						if (SpParameterDataType.isNullOrEmpty())
						{
							SpParameterDataType = dr["DATA_TYPE"].toString();
						}
						string SpParameterPosition = dr["POSITION"].toString();
						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getOracleParameterDataType(SpParameterDataType);


						foreach (KeyValuePair<string, object> p in parems)
						{
							string ParamPosition = p.Key.toUpper();
							if (ParamPosition == SpParameterPosition)
							{
								string pKey = SpParameterName;

								//var pValue = getValueWithTableType(pDbType, p.Value);

								object pValue = new object();
								if (pDirection == ParameterDirection.Output || pDirection == ParameterDirection.Output)
								{
									pValue = ".";
								}
								else
								{
									pValue = getValueWithTableType(pDbType, p.Value);
								}

								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

								break;
							}
						}

					}
				}
			}

			#endregion

			#region SQL

			if (DatabaseType == "SQL")
			{
				dt = ReturnDataTableBySQL(
					string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
						spName), app_db_name);

				if (dt == null || dt.Rows.Count <= 0)
				{
					dt = ReturnDataTableBySQL(
						string.Format(
							@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position",
							spName.toUpper()), app_db_name);
				}



				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["ARGUMENT_NAME"].toString();
						string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["DATA_TYPE"].toString();
						string SpParameterPosition = dr["POSITION"].toString();
						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getParameterDataType(SpParameterDataType);


						foreach (KeyValuePair<string, object> p in parems)
						{
							string ParamPosition = p.Key.toUpper();
							if (ParamPosition == SpParameterPosition)
							{
								if (pDbType == SqlDbType.Decimal)
								{
									int TotalDeciaml_Length = dr["DATA_PRECISION"].toInt32();
									int AfterDeciaml_Length = dr["DATA_SCALE"].toInt32();

									string pKey = SpParameterName;

									var pValue = getValueWithTableType(pDbType, p.Value);

									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, TotalDeciaml_Length, AfterDeciaml_Length));

									break;

								}
								else
								{
									string pKey = SpParameterName;

									var pValue = getValueWithTableType(pDbType, p.Value);

									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

									break;
								}

							}
						}

					}
				}
			}

			#endregion


			return ParamList;
		}





		public object ReturnObjectBySQL(string sql, string app_db_name)
		{
			object obj = new object();
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);

			try
			{
				//var db = new DbAgent();
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "DMCController")//check the class name
				{
					db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}

				sql = sql.Replace("^", ",");
				obj = db.ExecuteScalar(sql);

			}
			catch (Exception ex)
			{
				/*
                string rv = "";
                try
                {
                    rv = InsertError(ex, sql, app_db_name);
                }
                catch (Exception exx)
                {
                    rv = "000";
                }

                Exception rvEx = new Exception(string.Format("ERROR !! ID - {0}", rv));

                throw rvEx;
                */
				throw ex;
			}
			return obj;
		}

		public int ReturnIntBySQL(string sql, string app_db_name)
		{
			int rvInt = 0;
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);

			try
			{
				//var db = new DbAgent();
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "DMCController")//check the class name
				{
					db = DBCon.GetCon_DMC("ConnectionString_DMC", formSettings);
				}
				else if (cls.toString() == "TF_2ndConController")
				{
					db = DBCon.GetCon_2ndCon("TF_2ndCon", formSettings);
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}
				sql = sql.Replace("^", ",");
				rvInt = db.ExecuteNonQueryReturnNoOfRow(sql);

			}
			catch (Exception ex)
			{
				/*
                string rv = "";
                try
                {
                    rv = InsertError(ex, sql, app_db_name);
                }
                catch (Exception exx)
                {
                    rv = "000";
                }

                Exception rvEx = new Exception(string.Format("ERROR !! ID - {0}", rv));

                throw rvEx;
                */

				throw ex;
			}
			return rvInt;
		}



		public List<ReturnValue> ExecuteSP(string spName, Dictionary<string, string> parems, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");
			spName = spName.Trim();
			List<ReturnValue> rvList = new List<ReturnValue>();

			if (DatabaseType == "ORACLE")
			{
				if (spName.ToUpper() == "WSP_SAVE_USER_ACTIVITY")
				{
					//Need to implement the logic
					return rvList;
				}
			}


			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);
			string sql = spName;
			//List<SQLParam> ParamList = getSpParameters(spName, parems);




			/* commented at 30-11-2023
            string Checksql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

            DataTable tDt = db.GetDataTable(Checksql);

            if (tDt != null && tDt.Rows.Count > 0)
            {
                Dictionary<string, object> pDicDynamic = new Dictionary<string, object>();
                foreach (KeyValuePair<string, string> s in parems)
                {
                    pDicDynamic.Add(s.Key, s.Value);
                }

                rvList = new DynamicMethodExecute().executeReturnValue(spName, "Execute_Output", pDicDynamic);

                foreach (KeyValuePair<string, object> k in pDicDynamic)
                {
                    parems[k.Key] = k.Value.toString();
                }

                return rvList;
            }
            */

			// Added at 30-11-2023
			if (GlobalVariables.cSharp_SPName_List == null)
			{
				GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
				string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
				DataTable spDt = db.GetDataTable(spSQL);
				if (spDt.hasRow())
				{
					foreach (DataRow dr in spDt.Rows)
					{
						cSharp_SPName sp = new cSharp_SPName();
						sp.spName = dr["para_value"].toString();

						GlobalVariables.cSharp_SPName_List.Add(sp);
					}
				}
			}

			if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
			{
				Dictionary<string, object> pDicDynamic = new Dictionary<string, object>();
				foreach (KeyValuePair<string, string> s in parems)
				{
					pDicDynamic.Add(s.Key, s.Value);
				}

				rvList = new DynamicMethodExecute().executeReturnValue(spName, "Execute_Output", pDicDynamic);

				foreach (KeyValuePair<string, object> k in pDicDynamic)
				{
					parems[k.Key] = k.Value.toString();
				}

				return rvList;
			}









			db = DBCon.GetCon("ConStr", app_db_name, formSettings);

			List<SQLParam> ParamList = getSpParametersWithTableType_for_getSpParameters(spName, parems, app_db_name);


			db.ExecuteSqlReturnOutput(sql, ParamList);

			//DataTable dt = db.GetDataTable(sql, ParamList);




			//PropertyInfo[] properties = typeof(T).GetProperties();
			//foreach (PropertyInfo property in properties)
			//{
			//    //property.SetValue(record, value);

			//    string ParamName = "@v" + property.Name;
			//}




			#region getRetrunValues


			Dictionary<string, object> dicForDataTable = new Dictionary<string, object>();

			foreach (SQLParam outp in ParamList)
			{
				if (outp.Direction == ParameterDirection.InputOutput ||
					outp.Direction == ParameterDirection.Output)
				{
					if (outp.Name.StartsWith("@"))
					{

						string parameterName_out = outp.Name;
						string parameterName_CodeEnd = "";
						foreach (KeyValuePair<string, string> pa in parems)
						{
							if (pa.Key.ToLower() == parameterName_out.ToLower())
							{
								parameterName_CodeEnd = pa.Key;
							}
						}

						parems[parameterName_CodeEnd] = outp.Value.toString();

						dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
					}
					else
					{
						string parameterName_Out = "@" + outp.Name.Substring(2);
						string parameterName_CodeEnd = "";
						foreach (KeyValuePair<string, string> pa in parems)
						{
							if (pa.Key.ToLower() == parameterName_Out.ToLower())
							{
								parameterName_CodeEnd = pa.Key;
								break;
							}
						}

						parems[parameterName_CodeEnd] = outp.Value.toString();

						dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
					}
				}
			}


			foreach (var p in dicForDataTable)
			{
				ReturnValue rv = new ReturnValue();
				rv.rKey = p.Key.toString();
				rv.rValue = p.Value.toString();

				rvList.Add(rv);

			}


			#endregion getRetrunValues

			return rvList;
		}


		public DataTable ExecuteSP_ReturnDataTable(string spName, Dictionary<string, string> parems, string app_db_name)
		{
			spName = spName.Trim();
			DataTable dt = new DataTable("ReturnDT");
			List<SQLParam> ParamList = getSpParameters(spName, parems, app_db_name);

			/*
            var db = DBCon.GetCon("ConStr");


            if (ParamList != null && ParamList.Count > 0)
            {
                dt = db.GetDataTable(spName, ParamList);
            }
            else
            {
                //dt = db.GetDataTable(string.Format(@"exec {0}", spName));
                dt = db.GetDataTable(string.Format(@"{0}", spName));
            }
            */

			Dictionary<string, object> p = new Dictionary<string, object>();
			foreach (KeyValuePair<string, string> k in parems)
			{
				p.Add(k.Key, k.Value);
			}

			dt = GetDataTable(spName, p, app_db_name);

			return dt;
		}

		public DataTable GetDataTableBySQL(string query, Dictionary<string, string> param, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");
			DataTable dt = new DataTable();

			string queryType = query.Trim().IndexOf(" ") > -1 ? "TEXT" : "SP";
			//var db = new DbAgent();
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);


			try
			{
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "ReportWebService")
				{
					db = DBCon.GetReportCon("ConStr");
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}


				if (param.Count > 0)
				{
					List<SQLParam> ParamList = new List<SQLParam>();
					foreach (KeyValuePair<string, string> pValue in param)
					{
						ParamList.Add(new SQLParam(pValue.Key, pValue.Value, SqlDbType.VarChar));
					}

					if (DatabaseType == "ORACLE")
					{

						db.BeginTransaction();
						dt = db.GetDataTable(query, ParamList);
						db.CommitTransaction();
					}
					else
					{
						dt = db.GetDataTable(query, ParamList);

					}
				}
				else
				{
					if (DatabaseType == "ORACLE")
					{

						db.BeginTransaction();
						dt = db.GetDataTable(query);
						db.CommitTransaction();
					}
					else
					{
						dt = db.GetDataTable(query);

					}
				}
			}
			catch (Exception ex)
			{
				if (DatabaseType == "ORACLE")
				{
					db.RollBack();
				}

				/*
                string rv = "";
                try
                {
                    rv = InsertError(ex, query, app_db_name);
                }
                catch (Exception exx)
                {
                    rv = "000";
                }

                Exception rvEx = new Exception(string.Format("ERROR !! ID - {0}", rv));

                throw rvEx;
                */
				throw ex;
			}
			return dt;
		}

















		private List<SQLParam> getSpParametersWithTableType_for_getSpParameters(string spName, Dictionary<string, string> parems, string app_db_name)//for passing table type value in sp
		{
			spName = spName.Trim();
			List<SQLParam> ParamList = new List<SQLParam>();
			DataTable dt = new DataTable();

			string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

			if (DatabaseType == "ORACLE")
			{
				#region oracle
				dt = ReturnDataTableBySQL(
						string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position", spName), app_db_name);

				if (dt == null || dt.Rows.Count <= 0)
				{
					dt = ReturnDataTableBySQL(
						string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position", spName.toUpper()), app_db_name);
				}



				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["ARGUMENT_NAME"].toString();
						string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["PLS_TYPE"].toString();
						//string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						//string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getOracleParameterDataType(SpParameterDataType);
						//int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
						//    getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, string> p in parems)
						{
							string parameterName = p.Key.ToUpper().Replace("@", "V_");
							if (parameterName == SpParameterName.ToUpper())
							{

								//string pKey = p.Key;
								string pKey = parameterName;

								var pValue = getValueWithTableType(pDbType, p.Value);

								//if (size > 0)
								//{
								//    ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								//}
								//else
								//{
								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								//}

								break;
							}
							else if (("I" + parameterName) == SpParameterName.ToUpper())
							{

								string pKey = "I" + parameterName;

								var pValue = getValueWithTableType(pDbType, p.Value);

								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

								break;
							}
						}

					}
				}
				#endregion
			}

			else
			{
				#region SQL
				dt = ReturnDataTableBySQL(
					string.Format(@"select * from information_schema.parameters WHERE specific_name='{0}'", spName), app_db_name);

				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["PARAMETER_NAME"].toString();
						string SpParameterDirection = dr["PARAMETER_MODE"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["DATA_TYPE"].toString();
						string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getParameterDataType(SpParameterDataType);
						int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
							getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, string> p in parems)
						{
							//if (pDirection == ParameterDirection.Input)
							//{
							if (p.Key.ToUpper() == SpParameterName.ToUpper())
							{

								string pKey = p.Key;
								var pValue = getValueWithTableType(pDbType, p.Value);

								if (size > 0)
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								}
								else
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								}

								break;
							}
							//}
							//else
							//{
							//    ParamList.Add(new SQLParam(SpParameterName, DBNull.Value, pDirection, pDbType, size));
							//}

						}

					}
				}

				#endregion
			}


			return ParamList;
		}

		private List<SQLParam> getSpParametersWithTableType(string spName, Dictionary<string, object> parems, string app_db_name)//for passing table type value in sp
		{
			spName = spName.Trim();
			List<SQLParam> ParamList = new List<SQLParam>();
			DataTable dt = new DataTable();

			string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

			if (DatabaseType == "ORACLE")
			{
				#region oracle
				dt = ReturnDataTableBySQL(
						string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position", spName), app_db_name);

				if (dt == null || dt.Rows.Count <= 0)
				{
					dt = ReturnDataTableBySQL(
						string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position", spName.toUpper()), app_db_name);
				}



				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["ARGUMENT_NAME"].toString();
						string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["PLS_TYPE"].toString();
						//string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						//string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getOracleParameterDataType(SpParameterDataType);
						//int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
						//    getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, object> p in parems)
						{
							string parameterName = p.Key.ToUpper().Replace("@", "V_");
							if (parameterName == SpParameterName.ToUpper())
							{

								//string pKey = p.Key;
								string pKey = parameterName;

								var pValue = getValueWithTableType(pDbType, p.Value);

								//if (size > 0)
								//{
								//    ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								//}
								//else
								//{
								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								//}

								break;
							}
							else if (("I" + parameterName) == SpParameterName.ToUpper())
							{

								string pKey = "I" + parameterName;

								var pValue = getValueWithTableType(pDbType, p.Value);

								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

								break;
							}
						}

					}
				}
				#endregion
			}

			else
			{
				#region SQL
				dt = ReturnDataTableBySQL(
					string.Format(@"select * from information_schema.parameters WHERE specific_name='{0}'", spName), app_db_name);

				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["PARAMETER_NAME"].toString();
						string SpParameterDirection = dr["PARAMETER_MODE"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["DATA_TYPE"].toString();
						string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getParameterDataType(SpParameterDataType);
						int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
							getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, object> p in parems)
						{
							//if (pDirection == ParameterDirection.Input)
							//{
							if (p.Key.ToUpper() == SpParameterName.ToUpper())
							{

								string pKey = p.Key;
								var pValue = getValueWithTableType(pDbType, p.Value);

								if (size > 0)
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								}
								else
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								}

								break;
							}
							//}
							//else
							//{
							//    ParamList.Add(new SQLParam(SpParameterName, DBNull.Value, pDirection, pDbType, size));
							//}

						}

					}
				}

				#endregion
			}


			return ParamList;
		}

		private List<SQLParam> getSpParameters(string spName, Dictionary<string, string> parems, string app_db_name)
		{
			spName = spName.Trim();
			List<SQLParam> ParamList = new List<SQLParam>();
			DataTable dt = new DataTable();
			string DatabaseType = ConfigurationSettings.AppSettings["DatabaseType"];

			if (DatabaseType == "ORACLE")
			{
				#region ORACLE


				dt = ReturnDataTableBySQL(
					string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE OBJECT_NAME = UPPER('{0}') order by position", spName), app_db_name);

				if (dt == null || dt.Rows.Count <= 0)
				{
					dt = ReturnDataTableBySQL(
						string.Format(@"SELECT * FROM USER_ARGUMENTS WHERE upper(OBJECT_NAME) = '{0}' order by position", spName.toUpper()), app_db_name);
				}

				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["ARGUMENT_NAME"].toString();
						string SpParameterDirection = dr["IN_OUT"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["DATA_TYPE"].toString();
						//string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						//string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getOracleParameterDataType(SpParameterDataType);
						//int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
						//    getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, string> p in parems)
						{
							string parameterName = p.Key.ToUpper().Replace("@", "V_");

							if (parameterName == SpParameterName.ToUpper())
							{

								string pKey = p.Key;
								var pValue = getValue(pDbType, p.Value);

								//if (size > 0)
								//{
								//    ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								//}
								//else
								//{
								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								//}

								break;
							}

							else if (("I" + parameterName) == SpParameterName.ToUpper())
							{

								string pKey = "I" + parameterName;

								var pValue = getValueWithTableType(pDbType, p.Value);

								ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));

								break;
							}


						}

					}
				}
				#endregion

			}
			else
			{
				#region SQL

				dt = ReturnDataTableBySQL(
						string.Format(@"select * from information_schema.parameters WHERE specific_name='{0}'", spName), app_db_name);

				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						string SpParameterName = dr["PARAMETER_NAME"].toString();
						string SpParameterDirection = dr["PARAMETER_MODE"].toString().ToUpper() == "IN" ? "I" : "O";
						string SpParameterDataType = dr["DATA_TYPE"].toString();
						string SpParameterSize = dr["CHARACTER_MAXIMUM_LENGTH"].toString().toInt32().toString();
						string SpParameterSizeNumericPrecision = dr["NUMERIC_PRECISION"].toString().toInt32().toString();

						ParameterDirection pDirection = getParameterDirection(SpParameterDirection);
						SqlDbType pDbType = getParameterDataType(SpParameterDataType);
						int size = getSpParameterSize(SpParameterSize, SpParameterSizeNumericPrecision,
							getParameterDataType(SpParameterDataType));


						foreach (KeyValuePair<string, string> p in parems)
						{
							//if (pDirection == ParameterDirection.Input)
							//{
							if (p.Key.ToUpper() == SpParameterName.ToUpper())
							{

								string pKey = p.Key;
								var pValue = getValue(pDbType, p.Value);

								if (size > 0)
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType, size));
								}
								else
								{
									ParamList.Add(new SQLParam(pKey, pValue, pDirection, pDbType));
								}

								break;
							}
							//}
							//else
							//{
							//    ParamList.Add(new SQLParam(SpParameterName, DBNull.Value, pDirection, pDbType, size));
							//}

						}

					}
				}
				#endregion
			}
			return ParamList;
		}

		private object getValue(SqlDbType pDbType, string p)
		{
			object rv = new object();
			if (string.IsNullOrEmpty(p))
			{
				rv = DBNull.Value;
			}
			else
			{
				if (pDbType == SqlDbType.DateTime)
				{
					if (p.toDateTime() == DateTime.MinValue)
					{
						rv = DBNull.Value;
					}
					else
					{
						rv = p;
					}
				}
				else
				{
					rv = p;
				}
			}

			return rv;
		}
		private object getValueWithTableType(SqlDbType pDbType, object p)//for passing table type value in sp
		{
			object rv = new object();
			if (p == null)
			{
				rv = DBNull.Value;
			}
			else
			{
				if (pDbType == SqlDbType.DateTime)
				{
					if (p.toDateTime() == DateTime.MinValue)
					{
						rv = DBNull.Value;
					}
					else
					{
						rv = p.toDateTime().ToString("dd-MMM-yyyy").toDateTime();
					}
				}
				else if (pDbType == SqlDbType.Int || pDbType == SqlDbType.Decimal)
				{
					if (p.toString().Trim().isNullOrEmpty())
					{
						rv = DBNull.Value;
					}
					else
					{
						rv = p;
					}
				}
				else
				{
					rv = p;
				}
			}

			return rv;
		}

		private int getSpParameterSize(string SpParameterSize, string SpParameterSizeNumericPrecision,
			SqlDbType sqlDbType)
		{
			int rv = 0;
			if (sqlDbType == SqlDbType.Decimal)
			{
				rv = SpParameterSizeNumericPrecision.toInt32() > 0 ? SpParameterSizeNumericPrecision.toInt32() : 15;
			}
			if (sqlDbType == SqlDbType.Int)
			{
				rv = 10;
			}
			if (sqlDbType == SqlDbType.VarChar)
			{
				rv = SpParameterSize.toInt32() > 0 ? SpParameterSize.toInt32() : 5000;
			}

			return rv;
		}

		private SqlDbType getParameterDataType(string SpParameterDataType)
		{
			SqlDbType rv = SqlDbType.VarChar;

			if (SpParameterDataType.ToUpper() == "VARCHAR" || SpParameterDataType.ToUpper() == "CHAR" ||
				SpParameterDataType.ToUpper() == "NVARCHAR" || SpParameterDataType.ToUpper() == "TEXT" ||
				SpParameterDataType.ToUpper() == "NTEXT" || SpParameterDataType.ToUpper() == "NCHAR")
			{
				rv = SqlDbType.VarChar;
			}
			else if (SpParameterDataType.ToUpper() == "NUMERIC" || SpParameterDataType.ToUpper() == "FLOAT" ||
					 SpParameterDataType.ToUpper() == "DECIMAL")
			{
				rv = SqlDbType.Decimal;
			}
			else if (SpParameterDataType.ToUpper() == "INT" || SpParameterDataType.ToUpper() == "BIGINT" ||
					 SpParameterDataType.ToUpper() == "SMALLINT" || SpParameterDataType.ToUpper() == "TINYINT")
			{
				rv = SqlDbType.Int;
			}
			else if (SpParameterDataType.ToUpper() == "DATE" || SpParameterDataType.ToUpper() == "DATETIME")
			{
				rv = SqlDbType.DateTime;
			}
			else if (SpParameterDataType.ToUpper() == "TABLE TYPE")
			{
				rv = SqlDbType.Structured;
			}
			else
			{
				rv = SqlDbType.VarChar;
			}


			return rv;
		}
		private SqlDbType getOracleParameterDataType(string SpParameterDataType)
		{
			SqlDbType rv = SqlDbType.VarChar;

			if (SpParameterDataType.ToUpper() == "VARCHAR2" || SpParameterDataType.ToUpper() == "CHAR" ||
				SpParameterDataType.ToUpper() == "NVARCHAR2" || SpParameterDataType.ToUpper() == "TEXT" ||
				SpParameterDataType.ToUpper() == "NTEXT" || SpParameterDataType.ToUpper() == "NCHAR")
			{
				rv = SqlDbType.VarChar;
			}
			else if (SpParameterDataType.ToUpper() == "NUMERIC" || SpParameterDataType.ToUpper() == "FLOAT" ||
					 SpParameterDataType.ToUpper() == "DECIMAL" || SpParameterDataType.ToUpper() == "NUMBER")
			{
				rv = SqlDbType.Decimal;
			}
			else if (SpParameterDataType.ToUpper() == "INT" || SpParameterDataType.ToUpper() == "BIGINT" ||
					 SpParameterDataType.ToUpper() == "SMALLINT" || SpParameterDataType.ToUpper() == "TINYINT" ||
					 SpParameterDataType.ToUpper() == "INTEGER")
			{
				rv = SqlDbType.Int;
			}
			else if (SpParameterDataType.ToUpper() == "DATE" || SpParameterDataType.ToUpper() == "DATETIME")
			{
				rv = SqlDbType.DateTime;
			}
			else if (SpParameterDataType.ToUpper() == "TABLE TYPE")
			{
				rv = SqlDbType.Structured;
			}
			else if (SpParameterDataType.ToUpper() == "OPAQUE/XMLTYPE")
			{
				rv = SqlDbType.Xml;
			}
			else if (SpParameterDataType.ToUpper() == "CLOB")
			{
				rv = SqlDbType.Udt;
			}
			else
			{
				rv = SqlDbType.VarChar;
			}


			return rv;
		}

		private ParameterDirection getParameterDirection(string SpParameterDirection)
		{
			ParameterDirection rv = ParameterDirection.Input;
			if (SpParameterDirection == "I")
			{
				rv = ParameterDirection.Input;
			}
			else if (SpParameterDirection == "O")
				rv = ParameterDirection.Output;
			else
			{
				rv = ParameterDirection.InputOutput;
			}
			return rv;
		}










		public List<ReturnValue> ExecuteSP_ReturnOutput_WithInternalTrn_WithoutFrontSPCheck(string spName, Dictionary<string, object> parems, DbAgent pdb, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			List<ReturnValue> rvList = new List<ReturnValue>();
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);
			try
			{
				spName = spName.Trim();

				if (DatabaseType == "ORACLE")
				{
					if (spName.ToUpper() == "WSP_SAVE_USER_ACTIVITY")
					{
						//Need to implement the logic
						return rvList;
					}
				}


				string sql = spName;
				List<SQLParam> ParamList = getSpParametersWithTableType(spName, parems, app_db_name);

				if (DatabaseType == "ORACLE")
				{
					pdb.ExecuteSqlReturnOutput(sql, ParamList);

				}
				else
				{
					pdb.ExecuteSqlReturnOutput(sql, ParamList);
				}

				#region getRetrunValues

				foreach (var p in ParamList)
				{
					if (p.Direction == ParameterDirection.Output)
					{
						ReturnValue rv = new ReturnValue();
						if (p.Name.Contains("@"))
						{
							rv.rKey = p.Name;
						}
						else
						{
							rv.rKey = p.Name.Replace("V_", "@");
						}

						rv.rValue = p.Value.toString();

						rvList.Add(rv);

					}

				}



				#endregion getRetrunValues


			}
			catch (Exception ex)
			{
				throw ex;
			}



			return rvList;
		}

		public DataTable GetDataTable_WithInternalTrn(string sp_Name, Dictionary<string, object> param, DbAgent pdb, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			sp_Name = sp_Name.Trim();
			string spName = sp_Name.ToUpper();
			DataTable dt = new DataTable();

			Dictionary<string, object> pObjects = new Dictionary<string, object>();
			pObjects = param;


			//var db = new DbAgent();
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);


			try
			{
				var mth = new StackTrace().GetFrame(1).GetMethod();
				var cls = mth.ReflectedType.Name;

				if (cls.toString() == "ReportWebService")
				{
					db = DBCon.GetReportCon("ConStr");
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}




				/* Commented at 30-11-2023
                string sql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                DataTable tDt = db.GetDataTable(sql);
                if (tDt != null && tDt.Rows.Count > 0)
                {
                    dt = new DynamicMethodExecute().executeDataTable(sp_Name, "Execute", param);
                    return dt;
                }
                */


				// Added at 30-11-2023
				if (GlobalVariables.cSharp_SPName_List == null)
				{
					GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
					string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
					DataTable spDt = db.GetDataTable(spSQL);
					if (spDt.hasRow())
					{
						foreach (DataRow dr in spDt.Rows)
						{
							cSharp_SPName sp = new cSharp_SPName();
							sp.spName = dr["para_value"].toString();

							GlobalVariables.cSharp_SPName_List.Add(sp);
						}
					}
				}


				if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
				{
					dt = new DynamicMethodExecute().executeDataTable(sp_Name, "Execute", param);
					return dt;
				}










				if (cls.toString() == "ReportWebService")
				{
					db = DBCon.GetReportCon("ConStr");
				}
				else
				{
					db = DBCon.GetCon("ConStr", app_db_name, formSettings);
				}

				Dictionary<string, object> dicForDataTable = new Dictionary<string, object>();

				List<SQLParam> ParamList = getSpParametersWithTableType(spName, param, app_db_name);

				if (DatabaseType == "ORACLE")
				{
					#region ORACLE
					if (ParamList != null && ParamList.Count > 0)
					{
						dt = pdb.GetDataTable(spName, ParamList);

						foreach (SQLParam outp in ParamList)
						{
							if (outp.Direction == ParameterDirection.InputOutput ||
								outp.Direction == ParameterDirection.Output)
							{
								if (outp.Name.StartsWith("@"))
								{

									string parameterName_out = outp.Name;
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;
									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);

								}
								else
								{
									string parameterName_Out = "@" + outp.Name.Substring(2);
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_Out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
											break;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;

									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
								}
							}
						}

					}

					else
					{
						dt = pdb.GetDataTable(string.Format(@"{0}", spName));
					}
					#endregion
				}
				else
				{
					#region SQL
					if (ParamList != null && ParamList.Count > 0)
					{
						dt = pdb.GetDataTable(spName, ParamList);

						foreach (SQLParam outp in ParamList)
						{
							if (outp.Direction == ParameterDirection.InputOutput ||
								outp.Direction == ParameterDirection.Output)
							{
								if (outp.Name.StartsWith("@"))
								{

									string parameterName_out = outp.Name;
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;
								}
								else
								{
									string parameterName_Out = "@" + outp.Name.Substring(2);
									string parameterName_CodeEnd = "";
									foreach (KeyValuePair<string, object> pa in param)
									{
										if (pa.Key.ToLower() == parameterName_Out.ToLower())
										{
											parameterName_CodeEnd = pa.Key;
											break;
										}
									}

									param[parameterName_CodeEnd] = outp.Value;

									dicForDataTable.Add(parameterName_CodeEnd, outp.Value);
								}
							}
						}

					}

					else
					{
						dt = pdb.GetDataTable(string.Format(@"{0}", spName));
					}

					#endregion SQL
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}
			return dt;
		}

		public List<ReturnValue> ExecuteSP_ReturnOutput_WithInternalTrn(string spName, Dictionary<string, object> parems, DbAgent pdb, string app_db_name)
		{
			string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");

			List<ReturnValue> rvList = new List<ReturnValue>();
			var db = DBCon.GetCon("ConStr", app_db_name, formSettings);
			try
			{
				spName = spName.Trim();

				if (DatabaseType == "ORACLE")
				{
					if (spName.ToUpper() == "WSP_SAVE_USER_ACTIVITY")
					{
						//Need to implement the logic
						return rvList;
					}
				}

				/*
                string Checksql = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME' and upper(para_value) = '{0}'", spName.toUpper());

                DataTable tDt = db.GetDataTable(Checksql);
                if (tDt != null && tDt.Rows.Count > 0)
                {
                    rvList = new DynamicMethodExecute().executeReturnValue(spName, "Execute_Output", parems);
                    return rvList;
                }
                */


				// Added at 30-11-2023
				if (GlobalVariables.cSharp_SPName_List == null)
				{
					GlobalVariables.cSharp_SPName_List = new List<cSharp_SPName>();
					string spSQL = string.Format(@"select * from FX_Common_parameter where para_group = 'C#_SP_NAME'");
					DataTable spDt = db.GetDataTable(spSQL);
					if (spDt.hasRow())
					{
						foreach (DataRow dr in spDt.Rows)
						{
							cSharp_SPName sp = new cSharp_SPName();
							sp.spName = dr["para_value"].toString();

							GlobalVariables.cSharp_SPName_List.Add(sp);
						}
					}
				}

				if (GlobalVariables.cSharp_SPName_List != null && GlobalVariables.cSharp_SPName_List.Any(r => r.spName.toUpper() == spName.toUpper()))
				{
					rvList = new DynamicMethodExecute().executeReturnValue(spName, "Execute_Output", parems);
					return rvList;
				}



				string sql = spName;
				List<SQLParam> ParamList = getSpParametersWithTableType(spName, parems, app_db_name);

				if (DatabaseType == "ORACLE")
				{
					pdb.ExecuteSqlReturnOutput(sql, ParamList);

				}
				else
				{
					pdb.ExecuteSqlReturnOutput(sql, ParamList);
				}

				#region getRetrunValues

				foreach (var p in ParamList)
				{
					if (p.Direction == ParameterDirection.Output)
					{
						ReturnValue rv = new ReturnValue();
						if (p.Name.Contains("@"))
						{
							rv.rKey = p.Name;
						}
						else
						{
							rv.rKey = p.Name.Replace("V_", "@");
						}

						rv.rValue = p.Value.toString();

						rvList.Add(rv);

					}

				}



				#endregion getRetrunValues


			}
			catch (Exception ex)
			{
				throw ex;
			}



			return rvList;
		}





		public string InsertError2DB(app_error_log_entity err)
		{
			string rv = "";
			try
			{
				string tSysDate = "";

				string DatabaseType = DBCon.GetAppSetttingsValueByKey("DatabaseType");
				string APP_DB = DBCon.GetAppSetttingsValueByKey("APP_DB");
				if (DatabaseType == "ORACLE")
				{
					tSysDate = "SYSDATE";
				}
				else
				{
					tSysDate = "GETDATE()";
				}

				string SourceQueryText_s = "";
				if (!err.query_text.isNullOrEmpty())
				{
					SourceQueryText_s = err.query_text.Replace("'", "~");
				}
				string errorMessage_s = "";
				if (!err.error_msg.isNullOrEmpty())
				{
					errorMessage_s = err.error_msg.Replace("'", "~");
				}

				Random random = new Random();
				int randomNumber = random.Next(100, 1000);
				string error_id = $@"{DateTime.Now.ToString("yyMMddHHmmssfff")}{randomNumber}";

				string sql = $@"INPUT INTO app_error_log(error_id,tsysdate,query_text,error_msg,remarks)
                                VALUES  ({error_id},{tSysDate},'{SourceQueryText_s}','{errorMessage_s}','{err.remarks}')";



				var db = DBCon.GetCon("ConStr", APP_DB, formSettings);

				sql = sql.Replace("^", ",");
				int rvInt = db.ExecuteNonQueryReturnNoOfRow(sql);

				rv = $@"{error_id}";



			}
			catch (Exception exx)
			{
				rv = $@"Error Insertion Failed ({exx.Message}) - 000";
			}
			return rv;
		}


		public DataSet getDataSet(string sql, string app_db_name)
		{
			DataSet ds = new DataSet();
			try
			{
				var db = DBCon.GetCon("ConStr", app_db_name);
				ds = db.GetDataSet(sql);
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return ds;
		}



	}
}
