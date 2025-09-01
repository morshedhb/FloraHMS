using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using OfficeOpenXml;
using System.Runtime.Serialization.Formatters.Binary;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
//using System.Runtime.InteropServices;
//using System.Data.Common;

namespace FBUtility
{
	public static class FLUtil
	{
		public static string TF_CommonApiUrl = "";
		public static string dmcApiUrl = "";
		public static string TF_2ndConApiUrl = "";
		public static string FloraCommon = "";
		public static string FloraBankPublic = "";
		public static string FBLogApiUrl = "";
		public static string DbAgentApiUrl = "";

		//public static string TF_CommonApiUrl = "TF_CommonApiUrl".getSettingsValue();
		//public static string dmcApiUrl = "dmcApiUrl".getSettingsValue();
		//public static string TF_2ndConApiUrl = "TF_2ndConApiUrl".getSettingsValue();
		//public static string FloraCommon = "FloraCommon".getSettingsValue();
		//public static string FloraBankPublic = "FloraBankPublic".getSettingsValue();
		//public static string FBLogApiUrl = "FBLogApiUrl".getSettingsValue();
		//public static string DbAgentApiUrl = "DbAgentApiUrl".getSettingsValue();

		public static void setStaticValues(this string varName, string varValue)
		{
			if (varName == "TF_CommonApiUrl")
			{
				TF_CommonApiUrl = varValue;
			}
			else if (varName == "dmcApiUrl")
			{
				dmcApiUrl = varValue;
			}
			else if (varName == "TF_2ndConApiUrl")
			{
				TF_2ndConApiUrl = varValue;
			}
			else if (varName == "FloraCommon")
			{
				FloraCommon = varValue;
			}
			else if (varName == "FloraBankPublic")
			{
				FloraBankPublic = varValue;
			}
			else if (varName == "FBLogApiUrl")
			{
				FBLogApiUrl = varValue;
			}
			else if (varName == "DbAgentApiUrl")
			{
				DbAgentApiUrl = varValue;
			}
		}

		//public static void WriteLog(string log)
		//{
		//    //ServiceConfiguration sc = new ServiceConfiguration();
		//    string filename = DateTime.Now.ToString("yyyyMMdd") + "_FB.log";


		//    string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
		//    int index = appPath.LastIndexOf("\\");
		//    appPath = appPath.Remove(index);
		//    //string path = Path.Combine(sc.logLocation, "Log" + DateTime.Now.Year.ToString());
		//    string path = Path.Combine(appPath, "Log" + DateTime.Now.Year.ToString());


		//    if (!Directory.Exists(path))
		//    {
		//        Directory.CreateDirectory(path);
		//    }
		//    try
		//    {
		//        File.AppendAllText(path + "\\" + filename,
		//                           "\r\n" + DateTime.Now.ToString("dd HH:mm:ss.f") + "\t >> \t" + log);
		//    }
		//    catch (Exception ex)
		//    {
		//        //WriteLog(ex.Message);
		//    }
		//}

		public static void WriteLog(string log)
		{

			//Old code comment 
			/*
              //ServiceConfiguration sc = new ServiceConfiguration();
            string filename = DateTime.Now.ToString("yyyyMMdd") + "_FB.log";


            string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            int index = appPath.LastIndexOf("\\");
            appPath = appPath.Remove(index);
            //string path = Path.Combine(sc.logLocation, "Log" + DateTime.Now.Year.ToString());
            string path = Path.Combine(appPath, "Log" + DateTime.Now.Year.ToString());


            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            try
            {
                File.AppendAllText(path + "\\" + filename,
                                   "\r\n" + DateTime.Now.ToString("dd HH:mm:ss.f") + "\t >> \t" + log);
            }
            catch (Exception ex)
            {
                //WriteLog(ex.Message);
            }
             */

			//Old code for windows and Linux compatibility  
			string filename = DateTime.Now.ToString("yyyyMMdd") + "_FB.log";
			string appPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
			string path = Path.Combine(appPath, "Log" + DateTime.Now.Year.ToString());

			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			try
			{
				string fullPath = Path.Combine(path, filename);
				File.AppendAllText(fullPath, Environment.NewLine + DateTime.Now.ToString("dd HH:mm:ss.f") + "\t >> \t" + log);
			}
			catch (Exception ex)
			{

			}
		}

		public static void toWriteLog(this string log)
		{
			WriteLog(log);
		}
		public static void WriteLogDrive(string log)
		{
			//ServiceConfiguration sc = new ServiceConfiguration();
			string filename = DateTime.Now.ToString("yyyyMMdd") + "_FB.log";


			//string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
			//int index = appPath.LastIndexOf("\\");
			//appPath = appPath.Remove(index);
			////string path = Path.Combine(sc.logLocation, "Log" + DateTime.Now.Year.ToString());
			//string path = Path.Combine(appPath, "Log" + DateTime.Now.Year.ToString());

			string path = "D:\\TF_ErrorLog1";

			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			try
			{
				File.AppendAllText(path + "\\" + filename,
								   "\r\n" + DateTime.Now.ToString("dd HH:mm:ss.f") + "\t >> \t" + log);
			}
			catch (Exception ex)
			{
				//WriteLog(ex.Message);
			}
		}

		public static string GetErrorMessage(this string ErrorMsg)
		{
			string rv = "";

			if (ErrorMsg.Contains("Object ref"))
			{
				rv = "ErrorCode: 101; Invalid object mapping!!";
			}

			else if (ErrorMsg.Contains("Input String Was not"))
			{
				rv = "ErrorCode: 102; Invalid user input";
			}

			else if (ErrorMsg.Contains("Framwork"))
			{
				rv = "ErrorCode: 103; Error occur due to invalid syntax/Network Error/Database connection Error";
			}
			else
			{
				rv = ErrorMsg;
			}

			return rv;
		}

		public static List<T> ConvertTo<T>(DataTable datatable) where T : new()
		{
			List<T> Temp = new List<T>();
			try
			{
				List<string> columnsNames = new List<string>();
				foreach (DataColumn DataColumn in datatable.Columns)
					columnsNames.Add(DataColumn.ColumnName);
				Temp = datatable.AsEnumerable().ToList().ConvertAll<T>(row => getObject<T>(row, columnsNames));
				return Temp;
			}
			catch
			{
				return Temp;
			}

		}

		public static List<T> ToConvetList<T>(this DataTable datatable) where T : new()
		{
			List<T> Temp = new List<T>();
			try
			{
				//string DatabaseType = getSettingsValue("DatabaseType");
				//if(DatabaseType== "ORACLE")
				//{
				//	List<string> columnsNames = new List<string>();
				//	foreach (DataColumn DataColumn in datatable.Columns)
				//		columnsNames.Add(DataColumn.ColumnName);
				//	Temp = datatable.AsEnumerable().ToList().ConvertAll<T>(row => getObject<T>(row, columnsNames));
				//}
				//else
				//{
				//	var json = JsonConvert.SerializeObject(datatable, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
				//	Temp = JsonConvert.DeserializeObject<List<T>>(json);
				//}
				//return Temp;

				//List<string> columnsNames = new List<string>();
				//foreach (DataColumn DataColumn in datatable.Columns)
				//	columnsNames.Add(DataColumn.ColumnName);
				//Temp = datatable.AsEnumerable().ToList().ConvertAll<T>(row => getObject<T>(row, columnsNames));
				//return Temp;

				Type typeParameterType = typeof(T);

				var a = typeParameterType.GetProperties();
				//var aaa = typeParameterType.GetMembers();


				DataTable dtCloned = datatable.Clone();

				foreach (PropertyInfo pi in a)
				{
					/* commented at 22-04-2024 by Zaman
                    if (pi.PropertyType.Name.toUpper().In("INT", "INT32"))
                    {
                        //datatable.Columns[pi.Name].DataType = pi.PropertyType;

                        //adapter.FillSchema(table, SchemaType.Source);
                        //table.Columns[2].DataType = typeof(Int32);
                        //adapter.Fill(table);
                        if (dtCloned.Columns.Contains(pi.Name))
                        {
                            dtCloned.Columns[pi.Name].DataType = pi.PropertyType;
                        }
                    }
                    */

					if (dtCloned.Columns.Contains(pi.Name))
					{
						dtCloned.Columns[pi.Name].DataType = pi.PropertyType;
					}

				}

				foreach (DataRow row in datatable.Rows)
				{
					dtCloned.ImportRow(row);
				}



				var json = JsonConvert.SerializeObject(dtCloned, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
				Temp = JsonConvert.DeserializeObject<List<T>>(json);
				return Temp;
			}
			catch (Exception ex)
			{
				return Temp;
			}

		}

		private static T getObject<T>(DataRow row, List<string> columnsName) where T : new()
		{
			T obj = new T();
			try
			{
				string columnname = "";
				string value = "";
				PropertyInfo[] Properties;
				Properties = typeof(T).GetProperties();
				foreach (PropertyInfo objProperty in Properties)
				{
					columnname = columnsName.Find(name => name.ToLower() == objProperty.Name.ToLower());
					if (!string.IsNullOrEmpty(columnname))
					{
						//value = row[columnname].ToString();//commented by zaman at 20-08-2020
						//value = row[columnname].toString().Trim();//commented by zaman at 18-11-2023

						if (objProperty.PropertyType == typeof(DateTime))
						{
							value = row[columnname].toDateTime().ToString("dd-MMM-yyyy");
						}
						else
						{
							value = row[columnname].toString().Trim();
						}

						//if (!string.IsNullOrEmpty(value))
						if (!string.IsNullOrWhiteSpace(value))
						{
							if (Nullable.GetUnderlyingType(objProperty.PropertyType) != null)
							{
								//value = row[columnname].ToString().Replace("$", "").Replace(",", "");// commented at 18-11-2023

								if (objProperty.PropertyType == typeof(DateTime))
								{
									value = row[columnname].toDateTime().ToString("dd-MMM-yyyy").Replace("$", "").Replace(",", "");
								}
								else
								{
									value = row[columnname].ToString().Replace("$", "").Replace(",", "");
								}



								objProperty.SetValue(obj,
													 Convert.ChangeType(value,
																		Type.GetType(
																			Nullable.GetUnderlyingType(
																				objProperty.PropertyType).ToString())),
													 null);
							}
							else
							{
								//value = row[columnname].ToString().Replace("%", "");// commented at 18-11-2023
								if (objProperty.PropertyType == typeof(DateTime))
								{
									value = row[columnname].toDateTime().ToString("dd-MMM-yyyy").Replace("%", "");
								}
								else
								{
									value = row[columnname].ToString().Replace("%", "");
								}
								objProperty.SetValue(obj,
													 Convert.ChangeType(value,
																		Type.GetType(objProperty.PropertyType.ToString())),
													 null);
							}
						}
					}
				}
				return obj;
			}
			catch
			{
				return obj;
			}
		}

		public static DataTable ToDataTable<T>(this List<T> items)
		{
			DataTable dataTable = new DataTable(typeof(T).Name);

			//Get all the properties
			PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
			foreach (PropertyInfo prop in Props)
			{
				//Setting column names as Property names
				dataTable.Columns.Add(prop.Name, prop.PropertyType);
			}
			foreach (T item in items)
			{
				var values = new object[Props.Length];
				for (int i = 0; i < Props.Length; i++)
				{
					//inserting property values to datatable rows
					values[i] = Props[i].GetValue(item, null);
				}
				dataTable.Rows.Add(values);
			}
			//put a breakpoint here and check datatable
			return dataTable;
		}

		public static string toString(this object value)
		{
			string rv = "";
			try
			{
				rv = Convert.ToString(value);
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}

		public static string Left(this object value, int chars)
		{
			string rv = "";
			try
			{
				rv = value.toString().Substring(0, chars);
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}

		public static string Right(this object value, int chars)
		{
			string rv = "";
			try
			{
				rv = value.toString().Substring(value.toString().Length - chars - 1, chars);
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}



		public static bool isNullOrEmpty(this object value)
		{
			if (value == null)
			{
				return true;
			}
			else
			{
				return string.IsNullOrWhiteSpace(value.toString());
			}
		}

		public static string toUpper(this object value)
		{
			string rv = "";
			try
			{
				//rv = Convert.ToString(value);
				rv = value.toString().ToUpper();
			}
			catch (Exception ex)
			{
				rv = value.toString();
			}

			return rv;
		}

		//public static string toUpper(this string value)
		//{
		//    string rv = "";
		//    try
		//    {
		//        //rv = Convert.ToString(value);
		//        rv = value.ToUpper();
		//    }
		//    catch (Exception ex)
		//    {
		//        rv = value.toString();
		//    }

		//    return rv;
		//}
		public static string toLower(this object value)
		{
			string rv = "";
			try
			{
				//rv = Convert.ToString(value);
				rv = value.toString().ToLower();
			}
			catch (Exception ex)
			{
				rv = value.toString();
			}

			return rv;
		}



		public static int toInt32(this object value)
		{
			int rv = 0;
			try
			{
				rv = Convert.ToInt32(value);
			}
			catch (Exception ex)
			{
				rv = 0;
			}

			return rv;
		}

		public static Int64 toInt64(this object value)
		{
			Int64 rv = 0;
			try
			{
				rv = Convert.ToInt64(value);
			}
			catch (Exception ex)
			{
				rv = 0;
			}

			return rv;
		}

		public static Int16 toInt16(this object value)
		{
			Int16 rv = 0;
			try
			{
				rv = Convert.ToInt16(value);
			}
			catch (Exception ex)
			{
				rv = 0;
			}

			return rv;
		}

		public static decimal toDecimal(this object value, int decimals)
		{
			decimal rv = 0;
			try
			{
				if (value.isNullOrEmpty())
				{
					return 0;
				}

				rv = Convert.ToDecimal(value);
				rv = decimal.Round(rv, decimals, MidpointRounding.AwayFromZero);
			}
			catch (Exception)
			{
				rv = 0;
			}

			return rv;
		}
		public static decimal toDecimal_floor(this object value, int decimals)
		{
			decimal rv = 0;
			try
			{
				rv = Convert.ToDecimal(value);
				rv = decimal.Round(rv, decimals, MidpointRounding.ToZero);
			}
			catch (Exception)
			{
				rv = 0;
			}

			return rv;
		}

		public static double toDouble(this object value)
		{
			double rv = 0;
			try
			{
				rv = Convert.ToDouble(value);
			}
			catch (Exception)
			{
				rv = 0;
			}

			return rv;
		}

		public static DateTime toDateTime(this object value)
		{
			DateTime rv = DateTime.MinValue;
			try
			{
				rv = Convert.ToDateTime(value);
			}
			catch (Exception ex)
			{
				rv = DateTime.MinValue;
			}

			return rv;
		}
		public static string getTime(this object value)
		{
			string rv = "";
			try
			{
				if (string.IsNullOrWhiteSpace(value.toString()))
				{
					rv = DateTime.Now.ToString("h:mm");
				}
				else
				{
					rv = value.toDateTime().ToString("h:mm");
				}
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}

		public static bool isInt(this object value)
		{
			bool rv = true;
			try
			{
				int val = Convert.ToInt32(value);
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}
		public static bool isValidNumber(this object value)
		{
			bool rv = true;
			try
			{
				foreach (char c in value.toString().ToCharArray())
				{
					if (!char.IsDigit(c))
					{
						if (c != '.')
						{
							rv = false;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}
		public static bool isValidNumberWithNegetive(this object value)
		{
			bool rv = true;
			try
			{
				foreach (char c in value.toString().ToCharArray())
				{
					if (!char.IsDigit(c))
					{
						if (c == '.' || c == '-')
						{
							continue;
						}
						else
						{
							rv = false;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}
		public static bool isValidDigit(this object value)
		{
			bool rv = true;
			try
			{
				foreach (char c in value.toString().ToCharArray())
				{
					if (!char.IsDigit(c))
					{
						rv = false;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		public static bool isDecimal(this object value)
		{
			bool rv = true;
			try
			{
				Decimal val = Convert.ToDecimal(value);
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		public static bool isDate(this object value)
		{
			bool rv = true;
			try
			{
				DateTime val = Convert.ToDateTime(value);
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		public static string RemoveSpecialCharacters(this object value)
		{
			string str = value.toString();
			return Regex.Replace(str, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);
		}

		public static bool isValidInputDate(this object value)
		{
			bool rv = true;

			List<string> monthList = new List<string>();
			monthList.Add("JAN");
			monthList.Add("FEB");
			monthList.Add("MAR");
			monthList.Add("APR");
			monthList.Add("MAY");
			monthList.Add("JUN");
			monthList.Add("JUL");
			monthList.Add("AUG");
			monthList.Add("SEP");
			monthList.Add("OCT");
			monthList.Add("NOV");
			monthList.Add("DEC");

			List<string> month31List = new List<string>();
			month31List.Add("JAN");
			month31List.Add("MAR");
			month31List.Add("MAY");
			month31List.Add("JUL");
			month31List.Add("AUG");
			month31List.Add("OCT");
			month31List.Add("DEC");



			try
			{
				DateTime tdate = Convert.ToDateTime(value);

				if (tdate == DateTime.MinValue)
				{
					rv = false;
					return rv;
				}

				if (tdate.Date.Day.toInt32() > 31)
				{
					rv = false;
					return rv;
				}

				if (!monthList.Contains(tdate.ToString("dd-MMM-yyyy").Substring(3, 3).ToUpper()))//for checking Month (JAN)
				{
					rv = false;
					return rv;
				}

				if (tdate.Date.Day.toInt32() == 31)
				{
					if (month31List.Contains(tdate.ToString("MMM").ToUpper()))
					{

					}
					else
					{
						rv = false;
						return rv;
					}
				}

				#region FEB Month's Date Validation
				if (tdate.ToString("MMM").ToUpper() == "FEB")
				{
					if (tdate.Date.Day.toInt32() <= 28)
					{

					}
					else
					{
						if (tdate.Date.Day.toInt32() > 29)
						{
							rv = false;
							return rv;
						}

						if (tdate.Date.Day.toInt32() == 29)
						{
							if (tdate.Year.toInt32() % 4 == 0)
							{

							}
							else
							{
								rv = false;
								return rv;
							}
						}

					}
				}


				#endregion


				if (tdate.Date.Day.toInt32() < 1)
				{
					rv = false;
					return rv;
				}


			}
			catch (Exception ex)
			{
				rv = false;
			}


			return rv;
		}

		//public static DateTime FormatDateForDB(this object value)
		//{
		//    DateTime rv = new DateTime();


		//    return rv;
		//}


		public static string removeInvalidChars(this string value)
		{


			StringBuilder sb = new StringBuilder(value.Length);
			foreach (char c in value)
			{
				string str = c.toString();


				//string test = "Привет";
				byte[] utf8Bytes = Encoding.UTF8.GetBytes(c.ToString());
				str = Encoding.Unicode.GetString(utf8Bytes);

				String str1 = Encoding.Unicode.GetString(utf8Bytes);
				String str2 = Encoding.UTF8.GetString(utf8Bytes);


				//if ((int)c > 127) // you probably don't want 127 either
				//    continue;
				//if ((int)c < 32)  // I bet you don't want control characters 
				//    continue;
				//if (str == "�")
				//continue;
				if (string.IsNullOrEmpty(c.ToString()))
					continue;
				if (c == '?')
					continue;
				sb.Append(c);
			}

			string rv = sb.ToString();

			return rv;

			/*
            string str = value.toString();
            string patern = "AllowedCharForUserInput".getSettingsValue();
            //return Regex.Replace(str, "[^a-zA-Z0-9_. /#$%^&*()!@~]+", "", RegexOptions.Compiled);
            //return Regex.Replace(str, patern, "", RegexOptions.Compiled);
            string rv = "";
            rv = Regex.Replace(value, @"[^\u0000-\u007F]+", string.Empty);
            return rv;
            */
		}


		public static bool isValidInputText(this string str)
		{
			bool rv = true;

			try
			{
				if ("APPID".getSettingsValue() == "DMA")
				{
					rv = true;
					return rv;
				}


				//byte b24 = (byte)'\\';

				string invalidChars = "RestrictChar".getSettingsValue();
				byte[] invalidChars_byte = Encoding.ASCII.GetBytes(invalidChars);

				byte[] charByte = Encoding.ASCII.GetBytes(str);

				foreach (byte c in charByte)
				{

					char charValue = (char)c;

					if (c == 92)
					{
						// BackSlash is not allowed

						rv = false;
						break;
					}
					if (invalidChars_byte.Any(x => x == c))
					{
						//user define restriction comes form appsettings.json
						rv = false;
						break;
					}

					if (c == 9 || c == 10 || c == 13)
					{
						// \n \t \r is allowed
						continue;
					}
					if (c < 32 || c > 127)
					{
						//char charValue = (char)c;
						rv = false;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}


			return rv;



			////String s1 = "testभारत";
			////rv = System.Text.ASCIIEncoding.UTF8.GetString(System.Text.ASCIIEncoding.UTF8.GetBytes(value)) != value;

			//string WithUnicodeCharacter = "a hebrew character:\uFB2F";

			//if (value.Any(c => c > 255))
			//{
			//    rv = false;
			//}





			////string pattern = @"\\u[\da-fA-F]{4}";

			////string input = System.Text.ASCIIEncoding.UTF8.GetString(System.Text.ASCIIEncoding.UTF8.GetBytes(value));
			//string input = value.Replace("\\", "\\\\");
			//string symbol = Regex.Unescape(value);

			//string pattern = @"\\u[0-9a-fA-F]{4}";
			//Regex regex = new Regex(pattern);
			//MatchCollection matches = regex.Matches(input);

			//if (matches.Count > 0)
			//{
			//    rv = false;
			//}


			/*
            //foreach (byte c in asciiBytes)
            //{
            //    char charValue1 = (char)1;
            //    char charValue2 = (char)2;
            //    char charValue3 = (char)3;
            //    char charValue4 = (char)4;
            //    char charValue5 = (char)5;
            //    char charValue6 = (char)6;
            //    char charValue7 = (char)7;
            //    char charValue8 = (char)8;
            //    char charValue9 = (char)9;//\t
            //    char charValue10 = (char)10;//\n
            //    char charValue11 = (char)11;
            //    char charValue12 = (char)12;
            //    char charValue13 = (char)13;//\r
            //    char charValue14 = (char)14;
            //    char charValue15 = (char)15;
            //    char charValue16 = (char)16;
            //    char charValue17 = (char)17;
            //    char charValue18 = (char)18;
            //    char charValue19 = (char)19;
            //    char charValue20 = (char)20;
            //    char charValue21 = (char)21;
            //    char charValue22 = (char)22;
            //    char charValue23 = (char)23;
            //    char charValue24 = (char)24;
            //    char charValue25 = (char)25;
            //    char charValue26 = (char)26;
            //    char charValue27 = (char)27;
            //    char charValue28 = (char)28;
            //    char charValue29 = (char)29;
            //    char charValue30 = (char)30;
            //    char charValue31 = (char)31;
            //    char charValue32 = (char)32;// Space


            //    byte b1 = (byte)'~';//126
            //    byte b2 = (byte)'`';//96
            //    byte b3 = (byte)'!';//33
            //    byte b4 = (byte)'@';
            //    byte b5 = (byte)'#';
            //    byte b6 = (byte)'$';
            //    byte b7 = (byte)'%';
            //    byte b8 = (byte)'^';
            //    byte b9 = (byte)'&';
            //    byte b10 = (byte)'*';
            //    byte b11 = (byte)'(';
            //    byte b12 = (byte)')';
            //    byte b13 = (byte)'_';
            //    byte b14 = (byte)'-';
            //    byte b15 = (byte)'+';
            //    byte b16 = (byte)'=';
            //    byte b17 = (byte)'{';
            //    byte b18 = (byte)'[';
            //    byte b19 = (byte)'}';
            //    byte b20 = (byte)']';
            //    byte b21 = (byte)':';
            //    byte b22 = (byte)';';
            //    byte b23 = (byte)'"';
            //    byte b24 = (byte)'\'';
            //    byte b25 = (byte)'<';
            //    byte b26 = (byte)',';
            //    byte b27 = (byte)'>';
            //    byte b28 = (byte)'.';
            //    byte b29 = (byte)'?';
            //    byte b30 = (byte)'/';
            //    byte b31 = (byte)'|';
            //    byte b32 = (byte)'\\';
            //    //byte b33 = (byte)'~';
            //    //byte b34 = (byte)'~';
            //    //byte b35 = (byte)'~';
            //    //byte b36 = (byte)'~';
            //    //byte b37 = (byte)'~';
            //    //byte b38 = (byte)'~';
            //    //byte b39 = (byte)'~';
            //    //byte b40 = (byte)'~';




            //    if (c < 32 || c > 127)
            //    {
            //        char charValue = (char)c;
            //        rv = false;
            //    }
            //}
            */



		}




		public static string FormatDateForUI(this object value)
		{
			string rv = "";

			rv = value.toDateTime().ToString("dd-MMM-yyyy");

			return rv;
		}

		public static string toValidSwiftMultiLine(this string value, int lines, int chars)
		{
			string rv = "OK";
			try
			{

				string text = value.toString();

				List<string> sList = new List<string>();

				using (StringReader sr = new StringReader(text))
				{
					string line;
					while ((line = sr.ReadLine()) != null)
					{
						sList.Add(line);
					}
				}

				if (sList.Count > lines)
				{
					rv = string.Format(@"Maximum {0} Lines Allowed", lines);
				}
				else
				{
					foreach (string s in sList)
					{
						int LineNumber = sList.IndexOf(s) + 1;
						if (s == "")
						{
							rv = string.Format(@"Empty line is not allowed. Error in line number {0}", LineNumber);
							break;
						}
						else if (s.Length > chars)
						{
							rv = string.Format("Maximum {0} Lines and {1} Charecters in each line Allowed. Error in line number {2}", lines, chars, LineNumber);
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				rv = "Error!!!";
			}

			return rv;
		}

		public static string getTextFromMultilineString(this string value, int lines)
		{
			string rv = "";
			try
			{

				string text = value.toString();

				List<string> sList = new List<string>();

				using (StringReader sr = new StringReader(text))
				{
					string line;
					while ((line = sr.ReadLine()) != null)
					{
						sList.Add(line);
					}
				}


				if (sList.Count > lines)
				{
					for (int i = 0; i < lines; i++)
					{
						if (string.IsNullOrEmpty(rv))
						{
							rv = sList[i];
						}
						else
						{
							rv = "\n" + sList[i];
						}
					}
				}
				else
				{
					for (int i = 0; i < sList.Count; i++)
					{
						if (string.IsNullOrEmpty(rv))
						{
							rv = sList[i];
						}
						else
						{
							rv = "\n" + sList[i];
						}
					}
				}





				//if (sList.Count >= 2)
				//{
				//    rv = sList[0] + "\n" + sList[1];
				//}
				//else if(sList.Count == 1)
				//{
				//    rv = sList[0];
				//}


			}
			catch (Exception ex)
			{
				rv = "Error!!!";
			}

			return rv;
		}

		public static bool IsInvlaidCharForSwift(this string data)
		{
			if (string.IsNullOrWhiteSpace(data))
			{
				return false;
			}
			bool found = false;
			if (data.Contains("!")
				|| data.Contains("^")
				|| data.Contains("[")
				|| data.Contains("]")
				|| data.Contains('"')
				|| data.Contains("~")
				|| data.Contains("--")
				|| data.Contains("@")
				|| data.Contains("#")
				|| data.Contains("$")
				|| data.Contains("%")
				|| data.Contains("&")
				|| data.Contains("*")
				//|| data.Contains("'")
				|| data.Contains(";")
				//|| data.Contains("(")
				//|| data.Contains(")")
				|| data.Contains("{")
				|| data.Contains("}")
				|| data.Contains("<")
				|| data.Contains(">")
				|| data.Contains("=")
				|| data.Contains("|")
				|| data.Contains("\\")
				) found = true;

			//= ! " % _ & * < > ; { @ #.
			return found;
		}

		public static bool isValidSwiftCode(this object value)
		{
			bool rv = true;

			try
			{
				if (value.toString().Trim().Length < 8 || value.toString().Trim().Length > 11)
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

		public static int getIntOnly(this object value)
		{
			int rv = 0;

			string intString = "";

			if (value != null && value.toString().Length > 0)
			{
				foreach (char c in value.toString().ToCharArray())
				{
					if (char.IsDigit(c))
					{
						intString += c;
					}
					else
					{
						break;
					}
				}
			}

			rv = intString.toInt32();

			return rv;
		}

		public static string getIntString(this object value)
		{
			string intString = "";

			if (value != null && value.toString().Length > 0)
			{
				foreach (char c in value.toString().ToCharArray())
				{
					if (char.IsDigit(c))
					{
						intString += c;
					}
					else
					{
						break;
					}
				}
			}

			return intString;
		}

		public static bool In<T>(this T item, params T[] items)
		{
			if (items == null)
			//throw new ArgumentNullException("items");
			{
				return false;
			}

			return items.Contains(item);
		}
		public static bool NotIn<T>(this T item, params T[] items)
		{
			bool rv = false;

			if (items == null)
				throw new ArgumentNullException("items");

			if (items.Contains(item))
			{
				rv = false;
			}
			else
			{
				rv = true;
			}



			return rv;// items.Contains(item);
		}

		public static T toABS<T>(this T value)
		{
			try
			{
				dynamic d = value;
				return Math.Abs(d);
			}
			catch (Exception ex)
			{
				return value;
			}

		}

		public static bool hasRow(this DataTable dt)
		{
			bool rv = false;
			try
			{
				if (dt != null && dt.Rows.Count > 0 && dt.Columns.Count > 0)
				{
					rv = true;
				}
			}
			catch (Exception ex)
			{
				rv = false;
			}

			return rv;
		}

		public static string toCOALESCE(this DataTable table, string colName)
		{
			string rv = "";
			try
			{
				foreach (DataRow dr in table.Rows)
				{
					if (!dr[colName].toString().Trim().isNullOrEmpty())
					{
						if (rv.isNullOrEmpty())
						{
							rv = dr[colName].toString();
						}
						else
						{
							rv = string.Format(@"{0},{1}", rv, dr[colName].toString());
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



		public static string getSettingsValue(this string KeyName)
		{
			string rv = "";
			try
			{
				string varName = KeyName;

				if (varName == "TF_CommonApiUrl" && !TF_CommonApiUrl.isNullOrEmpty())
				{
					return TF_CommonApiUrl;
				}
				else if (varName == "dmcApiUrl" && !dmcApiUrl.isNullOrEmpty())
				{
					return dmcApiUrl;
				}
				else if (varName == "TF_2ndConApiUrl" && !TF_2ndConApiUrl.isNullOrEmpty())
				{
					return TF_2ndConApiUrl;
				}
				else if (varName == "FloraCommon" && !FloraCommon.isNullOrEmpty())
				{
					return FloraCommon;
				}
				else if (varName == "FloraBankPublic" && !FloraBankPublic.isNullOrEmpty())
				{
					return FloraBankPublic;
				}
				else if (varName == "FBLogApiUrl" && !FBLogApiUrl.isNullOrEmpty())
				{
					return FBLogApiUrl;
				}
				else if (varName == "DbAgentApiUrl" && !DbAgentApiUrl.isNullOrEmpty())
				{
					return DbAgentApiUrl;
				}
				else
				{
					var configurationBuilder = new ConfigurationBuilder();
					var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
					////var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
					configurationBuilder.AddJsonFile(path, false);
					var root = configurationBuilder.Build();
					rv = root.GetSection(KeyName).Value;
				}

			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}
		public static string getSettingsValue_Raw(this string KeyName)
		{
			string rv = "";
			try
			{
				var configurationBuilder = new ConfigurationBuilder();
				var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
				////var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
				configurationBuilder.AddJsonFile(path, false);
				var root = configurationBuilder.Build();
				rv = root.GetSection(KeyName).Value;

			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}
		public static string getApiUrl(this string KeyName)
		{
			string rv = "";
			try
			{
				string varName = KeyName;

				if (varName == "TF_CommonApiUrl" && !TF_CommonApiUrl.isNullOrEmpty())
				{
					return TF_CommonApiUrl;
				}
				else if (varName == "dmcApiUrl" && !dmcApiUrl.isNullOrEmpty())
				{
					return dmcApiUrl;
				}
				else if (varName == "TF_2ndConApiUrl" && !TF_2ndConApiUrl.isNullOrEmpty())
				{
					return TF_2ndConApiUrl;
				}
				else if (varName == "FloraCommon" && !FloraCommon.isNullOrEmpty())
				{
					return FloraCommon;
				}
				else if (varName == "FloraBankPublic" && !FloraBankPublic.isNullOrEmpty())
				{
					return FloraBankPublic;
				}
				else if (varName == "FBLogApiUrl" && !FBLogApiUrl.isNullOrEmpty())
				{
					return FBLogApiUrl;
				}
				else if (varName == "DbAgentApiUrl" && !DbAgentApiUrl.isNullOrEmpty())
				{
					return DbAgentApiUrl;
				}
				else
				{
					var configurationBuilder = new ConfigurationBuilder();
					var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
					////var path = Path.GetFullPath(Path.Combine(@"..\Shared", "sharedsettings.json"));
					configurationBuilder.AddJsonFile(path, false);
					var root = configurationBuilder.Build();
					rv = root.GetSection(KeyName).Value;
				}

			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}


		public static dynamic Get<T>(this string apiUrl)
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

		public static dynamic PostAsync<T>(this string apiUrl, dynamic entity)
		{
			try
			{
				using (var client = new HttpClient())
				{
					client.BaseAddress = new Uri(apiUrl);
					client.DefaultRequestHeaders.Accept.Clear();
					client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					var jsonString = JsonConvert.SerializeObject(entity);
					var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

					var response = client.PostAsync(apiUrl, content);
					if (response.Result.IsSuccessStatusCode)
					{
						var data = response.Result.Content.ReadAsStringAsync();
						var result = JsonConvert.DeserializeObject<T>(data.Result);


						string a = typeof(T).Name;
						if (a.toUpper() == "DATATABLE")
						{
							DataTable dt = JsonConvert.DeserializeObject<DataTable>(data.Result);
							if (dt.Columns.Contains("ERRORMESSAGE"))
							{
								string erroCode = dt.Rows[0][0].toString();
								string erroMessage = dt.Rows[0][1].toString();
								Exception exx = new Exception(erroMessage);
								//return null;
								throw exx;
							}
						}
						else if (a.toUpper() == "DATASET")
						{
							DataSet ds = JsonConvert.DeserializeObject<DataSet>(data.Result);
							if (ds != null && ds.Tables.Count > 0)
							{
								DataTable dt = ds.Tables[0];
								if (dt.Columns.Contains("ERRORMESSAGE"))
								{
									string erroCode = dt.Rows[0][0].toString();
									string erroMessage = dt.Rows[0][1].toString();
									Exception exx = new Exception(erroMessage);
									//return null;
									throw exx;
								}
							}
						}

						return result;
					}
					else// this else block added at 03-10-2024
					{
						var data = response.Result.Content.ReadAsStringAsync();
						var result = JsonConvert.DeserializeObject<T>(data.Result);
						if (result != null)
						{
							string a = typeof(T).Name;
							if (a.toUpper() == "DATATABLE")
							{
								DataTable dt = JsonConvert.DeserializeObject<DataTable>(data.Result);
								if (dt.Columns.Contains("ERRORMESSAGE"))
								{
									string erroCode = dt.Rows[0][0].toString();
									string erroMessage = dt.Rows[0][1].toString();
									Exception exx = new Exception(erroMessage);
									//return null;
									throw exx;
								}
							}
							else if (a.toUpper() == "DATASET")
							{
								DataSet ds = JsonConvert.DeserializeObject<DataSet>(data.Result);
								if (ds != null && ds.Tables.Count > 0)
								{
									DataTable dt = ds.Tables[0];
									if (dt.Columns.Contains("ERRORMESSAGE"))
									{
										string erroCode = dt.Rows[0][0].toString();
										string erroMessage = dt.Rows[0][1].toString();
										Exception exx = new Exception(erroMessage);
										//return null;
										throw exx;
									}
								}
							}
							return result;
						}
					}
				}
			}
			catch (Exception ex)
			{
				string log = $@"FLUtil>PostAsync>{ex.Message}";
				log.toWriteLog();
				throw ex;
			}
			return null;
		}


		public static byte[] getExcelWorkbook(this DataTable FindGridDt)
		{
			var stream = new MemoryStream();

			ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
			using (var xl = new ExcelPackage(stream))
			{
				var ws = xl.Workbook.Worksheets.Add("Sheet1");

				#region Header row

				int HeaderColIndex = 1;
				foreach (DataColumn dc in FindGridDt.Columns)
				{
					string colName = dc.ColumnName.Replace("_", " ").toTitleCase();

					ws.Cells[1, HeaderColIndex].Value = colName;
					ws.Cells[1, HeaderColIndex].Style.Font.Size = 14;
					ws.Cells[1, HeaderColIndex].Style.Font.Bold = true;

					HeaderColIndex += 1;
				}

				#endregion

				#region report content

				int rowIndex = 2;//leaving first row for header
				int colIndex = 1;
				foreach (DataRow dr in FindGridDt.Rows)
				{
					colIndex = 1;
					foreach (DataColumn dc in FindGridDt.Columns)
					{
						if (dc.DataType.toString().In("System.Int64", "System.Int32", "System.Int16", "System.UInt64", "System.UInt32", "System.UInt16", "Int64", "Int32", "Int16", "UInt64", "UInt32", "UInt16"))
						{
							ws.Cells[rowIndex, colIndex].Style.Numberformat.Format = "0";
						}
						else if (dc.DataType.toString().In("System.Decimal", "System.Double", "Decimal", "Double"))
						{
							ws.Cells[rowIndex, colIndex].Style.Numberformat.Format = "#,##0.00";
						}
						else if (dc.DataType.toString().In("System.DateTime", "DateTime", "TimeSpan"))
						{
							ws.Cells[rowIndex, colIndex].Style.Numberformat.Format = "dd-MMM-yyyy HH:mm";
						}
						else
						{
							ws.Cells[rowIndex, colIndex].Style.Numberformat.Format = "@";
						}

						ws.Cells[rowIndex, colIndex].Value = dr[dc];
						colIndex += 1;
					}

					rowIndex += 1;
				}


				#endregion report content




				return xl.GetAsByteArray();
			}
		}

		public static string toTitleCase(this string title)
		{
			return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(title.ToLower());
		}


		#region fn_InnerSplitString
		public static DataTable InnerSplitString(this Dictionary<string, object> param)
		{
			string RowData = param["@RowData"].toString();
			string Delimeter1 = param["@Delimeter1"].toString();
			string Delimeter2 = param["@Delimeter2"].toString();

			DataTable dt = new DataTable();

			List<rvDt> rvList = new List<rvDt>();
			rvDt rv = new rvDt();
			int ID = 1;
			try
			{
				//SELECT * FROM dbo.fn_InnerSplitString('00240052550133#50~00240052550526#20~00240052559001#30','~','#')

				string[] strArray1 = RowData.Split(Delimeter1.ToCharArray()[0]);//00240052550133#50

				for (int i = 1; i <= strArray1.Length; i++)
				{

					string[] strArray2 = strArray1[i - 1].Split(Delimeter2.ToCharArray()[0]);//00240052550133     50

					if (strArray2.Length > 1)
					{
						rv = new rvDt();
						rv.ID = ID;
						rv.Col1 = strArray2[0];
						rv.Col2 = strArray2[1];

						rvList.Add(rv);

						ID += 1;
					}
					if (strArray2.Length == 1)
					{
						rv = new rvDt();
						rv.ID = ID;
						rv.Col1 = strArray2[0];
						//rv.Col2 = strArray2[1];

						rvList.Add(rv);

						ID += 1;

					}

				}


				if (rvList.Count > 0)
				{
					dt = rvList.ToDataTable();
				}


			}
			catch (Exception ex)
			{
				//dt = new DataTable();
				rvList = new List<rvDt>();
			}

			return dt;
		}

		private class rvDt
		{
			public int ID { get; set; }
			public string Col1 { get; set; }
			public string Col2 { get; set; }

		}

		#endregion


		public static T DeepCopy<T>(this T other)
		{
			using (MemoryStream ms = new MemoryStream())
			{
				BinaryFormatter formatter = new BinaryFormatter();
				formatter.Serialize(ms, other);
				ms.Position = 0;
				return (T)formatter.Deserialize(ms);
			}
		}




		//class SpExecute_Entity
		//{
		//    public string sp_name { get; set; }
		//    public Dictionary<string, object> pDic { get; set; }
		//    public string app_db_name { get; set; } = "";

		//}

		//public static DataTable getDataTable(this string sql)
		//{
		//    DataTable dt = new DataTable();

		//    string apiUrl = "";
		//    SpExecute_Entity pObj = new SpExecute_Entity(); 

		//    apiUrl = "TF_CommonApiUrl".getApiUrl();
		//    apiUrl = string.Format(@"{0}/{1}", apiUrl, "GetDt");
		//    pObj = new SpExecute_Entity(); 
		//    pObj.sp_name = sql; pObj.formSettings = fMaster.formSettings;
		//    pObj.app_db_name = getSettingsValue("APP_DB");
		//    dt = pObj.getDataTable(); //apiUrl.PostAsync<DataTable>(pObj); // Commented by Zaman at 02-02-2025

		//    dt.TableName = "ReturnDT";
		//    return dt;
		//}



		//public static DataTable SaveRecord(UserAc)
		//{
		//    DataTable dt = new DataTable();
		//    try
		//    {
		//        dt = sql.getDataTable();
		//    }
		//    catch (Exception ex)
		//    {
		//        dt = new DataTable();
		//    }

		//    return dt;
		//}





		[DebuggerNonUserCode]
		public static IEnumerable<Type> GetSuccesfullyLoadedTypes(this Assembly assembly)
		{
			try
			{
				return assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException e)
			{
				// If some types can't be loaded, this exception is thrown.
				// The [DebuggerNonUserCode] makes sure these exceptions are not thrown in the developers
				// face when they have "Just My Code" turned on in their debugging settings.
				return e.Types.Where(t => t != null);
			}
		}

		public static string toTrim(this string StringValue)
		{
			//StringValue = String.IsNullOrWhiteSpace(StringValue) ? StringValue : StringValue.Trim();
			StringValue = String.IsNullOrEmpty(StringValue) ? StringValue : StringValue.Trim();
			return StringValue;
		}

		public static bool IsValidEmail(this string email)
		{
			return Regex.IsMatch(email, @"^[\w!#$%&'*+\-/=?\^_`{|}~]+(\.[\w!#$%&'*+\-/=?\^_`{|}~]+)*@((([\-\w]+\.)+[a-zA-Z]{2,4})|(([0-9]{1,3}\.){3}[0-9]{1,3}))\z");
		}

		public static string getValidName(this object value)
		{
			string str = value.toString();
			return Regex.Replace(str, "[^a-zA-Z ]+", "", RegexOptions.Compiled);
		}


		public static string FormatMessage(this string message)
		{
			string msg = "";
			if (message.Contains(';'))
			{
				msg = message.Split(';')[1];
			}
			else
			{
				msg = message;
			}
			return msg;
		}


		public static string CompressString(this string text)
		{
			byte[] buffer = Encoding.UTF8.GetBytes(text);
			var memoryStream = new MemoryStream();
			using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, true))
			{
				gZipStream.Write(buffer, 0, buffer.Length);
			}

			memoryStream.Position = 0;

			var compressedData = new byte[memoryStream.Length];
			memoryStream.Read(compressedData, 0, compressedData.Length);

			var gZipBuffer = new byte[compressedData.Length + 4];
			Buffer.BlockCopy(compressedData, 0, gZipBuffer, 4, compressedData.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(buffer.Length), 0, gZipBuffer, 0, 4);
			return Convert.ToBase64String(gZipBuffer);
		}

		public static string DecompressString(this string compressedText)
		{
			byte[] gZipBuffer = Convert.FromBase64String(compressedText);
			using (var memoryStream = new MemoryStream())
			{
				int dataLength = BitConverter.ToInt32(gZipBuffer, 0);
				memoryStream.Write(gZipBuffer, 4, gZipBuffer.Length - 4);

				var buffer = new byte[dataLength];

				memoryStream.Position = 0;
				using (var gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
				{
					gZipStream.Read(buffer, 0, buffer.Length);
				}

				return Encoding.UTF8.GetString(buffer);
			}
		}


		public static void CopyPropertiesTo(this object fromObject, object toObject)
		{
			PropertyInfo[] toObjectProperties = toObject.GetType().GetProperties();
			foreach (PropertyInfo propTo in toObjectProperties)
			{
				PropertyInfo propFrom = fromObject.GetType().GetProperty(propTo.Name);
				if (propFrom != null && propFrom.CanWrite)
					propTo.SetValue(toObject, propFrom.GetValue(fromObject, null), null);
			}
		}

		public static object DeepClone(this object obj)
		{
			object objResult = null;

			using (var ms = new MemoryStream())
			{
				var bf = new BinaryFormatter();
				bf.Serialize(ms, obj);

				ms.Position = 0;
				objResult = bf.Deserialize(ms);
			}

			return objResult;
		}


		public static bool IsValidMobileNumber(string MobileNumber)
		{
			if (string.IsNullOrWhiteSpace(MobileNumber)) return true;
			string pattern = @"^(?:\+\d{1,3}[\s.-]?|\d{1,4}[\s.-]?)?\d{7,15}$";
			Regex regex = new Regex(pattern);
			return regex.IsMatch(MobileNumber);
		}
		public static bool isValidMobileNumber(this string MobileNumber)
		{
			return IsValidMobileNumber(MobileNumber);
		}

		//public static bool IsValidEmail(string email)
		//{
		//	if (string.IsNullOrWhiteSpace(email)) return true;
		//	string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
		//	Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
		//	return regex.IsMatch(email);
		//}

		//Added at 28-Sep-2024
		public static string toGetDefaultValue(this object value)
		{
			string rv = "";
			try
			{
				if (!value.isNullOrEmpty())
				{
					if (value.toUpper() == "SPACE")
					{
						rv = " ";
					}
					else
					{
						rv = value.toString();
					}
				}
			}
			catch (Exception ex)
			{
				rv = "";
			}

			return rv;
		}

		public static string getStringBetween(string strSource, string strStart, string strEnd)
		{
			if (strSource.Contains(strStart) && strSource.Contains(strEnd))
			{
				int Start, End;
				Start = strSource.IndexOf(strStart, 0) + strStart.Length;
				End = strSource.IndexOf(strEnd, Start);
				return strSource.Substring(Start, End - Start);
			}

			return "";
		}

		public static string getDmcCode(this string strSource)
		{
			string rv = "";
			try
			{
				string strStart = "{{";
				string strEnd = "}}";

				if (strSource.Contains(strStart) && strSource.Contains(strEnd))
				{
					int Start, End;
					Start = strSource.IndexOf(strStart, 0) + strStart.Length;
					End = strSource.IndexOf(strEnd, Start);
					rv = strSource.Substring(Start, End - Start);
				}
				else
				{
					rv = strSource;
				}
			}
			catch (Exception ex)
			{
				rv = strSource;
			}

			return rv;
		}

		public static string getFirstOccurrence(this string text, string stopAt)
		{
			string rv = "";
			try
			{
				if (!String.IsNullOrWhiteSpace(text))
				{
					int charLocation = text.IndexOf(stopAt, StringComparison.Ordinal);
					if (charLocation > 0)
					{
						rv = text.Substring(0, charLocation);
					}
				}
			}
			catch (Exception ex)
			{
				rv = "";
			}
			return rv;
		}





	}
}
